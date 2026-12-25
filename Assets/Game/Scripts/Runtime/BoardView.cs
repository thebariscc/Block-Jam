using System;
using System.Collections.Generic;
using System.Linq;
using BlockJam.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace BlockJam
{
    /// <summary>Builds the board of a level and keeps the camera framed on it.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        // A wide lens close to the board, almost straight above it. Far walls lean away and near ones
        // stand up, which gives the board its depth.
        private const float FieldOfView = 57f;
        private const float Tilt = 75f;

        private const float WallThickness = 0.5f;
        private const float WallHeight = 0.6f;
        private const float WallGap = 0.012f;
        private const float WallRadius = 0.1f;
        private const float WallCornerRadius = 0.42f;
        private const float WallBevel = 0.07f;
        private const int LongestWall = 4;

        private const float GroundDepth = 0.12f;
        private const float TileInset = 0.018f;
        private const float TileRadius = 0.13f;
        private const float ArrowSize = 0.15f;

        private const float IceThickness = 0.014f;
        private const float IceNumberGap = 0.03f;
        private const float BlockNumberSize = 0.78f;
        private const float GateNumberSize = 0.6f;
        private const float FrozenColorInset = 0.1f;

        [SerializeField] private Camera boardCamera;
        [SerializeField] private Material baseMaterial;
        [Tooltip("The part of the screen the board may fill.")]
        [SerializeField] private RectTransform boardArea;

        private readonly Dictionary<Color, Material> _materials = new Dictionary<Color, Material>();
        private readonly List<BlockView> _blocks = new List<BlockView>();
        private readonly Dictionary<int, IceView> _blockIce = new Dictionary<int, IceView>();
        private readonly Dictionary<Gate, IceView> _gateIce = new Dictionary<Gate, IceView>();
        private readonly List<Mesh> _meshes = new List<Mesh>();
        private readonly Vector3[] _areaCorners = new Vector3[4];
        private Material _outlineMaterial;
        private Material _maskMaterial;
        private Material _iceMaterial;
        private Font _iceFont;
        private Transform _content;
        private ShardEmitter _shards;
        private TargetMarks _targets;
        private LevelData _level;
        private Rect _framedArea;

        private void Awake()
        {
            // Drawn after everything else on the board: first the mask marks where the held block is,
            // seen or not, then the outline covers all but the marked part.
            _maskMaterial = CreateOverlay(1);
            _maskMaterial.SetFloat("_ColorMask", 0f);
            _maskMaterial.SetFloat("_StencilWrite", (float)StencilOp.Replace);
            _outlineMaterial = CreateOverlay(2);
            _outlineMaterial.color = Palette.HeldOutline;
            _outlineMaterial.SetFloat("_Flat", 1f);
            _outlineMaterial.SetFloat("_StencilTest", (float)CompareFunction.NotEqual);

            _iceMaterial = new Material(baseMaterial) { color = Palette.Ice };
            _iceMaterial.SetFloat("_Ice", 1f);
            _iceFont = RoundedFont.Create();

            boardCamera.fieldOfView = FieldOfView;
            boardCamera.transform.rotation = Quaternion.Euler(Tilt, 0f, 0f);
        }

        public void Build(LevelData level)
        {
            Clear();
            _level = level;
            _content = new GameObject("Content").transform;
            _content.SetParent(transform, false);
            _content.localPosition = new Vector3(-level.Width * 0.5f, 0f, -level.Height * 0.5f);

            _shards = AddChild<ShardEmitter>("Shards");
            BuildFloor();
            BuildWallCore();
            foreach (BoardSide side in Enum.GetValues(typeof(BoardSide)))
                BuildEdge(side);
            BuildCorners();
            foreach (var block in level.Blocks)
                AddBlock(block.Color, block.Shape, block.Origin, block.Ice);

            Canvas.ForceUpdateCanvases();
            FrameCamera(GetScreenArea());
        }

        public BlockView GetBlock(int id) => _blocks[id];

        /// <summary>Adds the block with the next id.</summary>
        /// <param name="ice">The number on the ice around the block, 0 when there is none.</param>
        public void AddBlock(BlockColor color, BlockShape shape, GridPos origin, int ice)
        {
            var block = AddChild<BlockView>($"Block {color}");
            block.Build(shape, GetMaterial(Palette.Of(color)), _maskMaterial, _outlineMaterial);
            block.SnapTo(origin.X, origin.Y);
            if (ice > 0)
                _blockIce[_blocks.Count] = AddIce(block, shape, ice);
            _blocks.Add(block);
        }

        /// <summary>Counts all ice down to what is left of it, and breaks it where that is nothing.</summary>
        /// <returns>Whether any ice broke.</returns>
        public bool UpdateIce(BoardState board)
        {
            var isBroken = false;
            foreach (var gate in _gateIce.Keys.ToList())
                isBroken |= UpdateIce(_gateIce, gate, board.GetIce(gate));
            foreach (var id in _blockIce.Keys.ToList())
                isBroken |= UpdateIce(_blockIce, id, board.IsOnBoard(id) ? board.GetIce(id) : 0);
            return isBroken;
        }

        /// <summary>Pushes a block into its gate, where it breaks.</summary>
        public void ExitBlock(int id, GridPos origin, Gate gate) => _blocks[id].Exit(origin, gate, _shards);

        /// <summary>Breaks one cell of a block and takes the block away. What is left of it has to be added again.</summary>
        public void BreakBlock(int id, BlockColor color, GridPos cell)
        {
            var material = _blockIce.Remove(id) ? _iceMaterial : GetMaterial(Palette.Of(color));
            Destroy(_blocks[id].gameObject);
            _shards.Scatter(new Vector3(cell.X + 0.5f, BlockView.Height, cell.Y + 0.5f), material);
        }

        /// <summary>Puts a crosshair on every given cell.</summary>
        public void ShowTargets(IEnumerable<GridPos> cells)
        {
            HideTargets();
            _targets = AddChild<TargetMarks>("Targets");
            // Above the numbers on the ice.
            const float height = BlockView.Height + BlockView.StudHeight + 2f * IceNumberGap;
            _targets.Show(cells, height, GetMaterial(Color.white), GetMaterial(Palette.WallGap));
        }

        public void HideTargets()
        {
            if (_targets != null)
                Destroy(_targets.gameObject);
        }

        /// <summary>Converts a screen position to fractional board coordinates at the top of the blocks.</summary>
        public bool TryScreenToBoard(Vector2 screenPosition, out Vector2 boardPosition)
        {
            var ray = boardCamera.ScreenPointToRay(screenPosition);
            var plane = new Plane(Vector3.up, transform.position + Vector3.up * BlockView.Height);
            if (!plane.Raycast(ray, out var distance))
            {
                boardPosition = default;
                return false;
            }

            var local = _content.InverseTransformPoint(ray.GetPoint(distance));
            boardPosition = new Vector2(local.x, local.z);
            return true;
        }

        /// <summary>The opposite of <see cref="TryScreenToBoard"/>.</summary>
        public Vector2 BoardToScreen(Vector2 boardPosition) =>
            boardCamera.WorldToScreenPoint(_content.TransformPoint(new Vector3(boardPosition.x, BlockView.Height, boardPosition.y)));

        private void LateUpdate()
        {
            if (_level == null)
                return;
            var area = GetScreenArea();
            if (area != _framedArea)
                FrameCamera(area);
        }

        private void OnDestroy()
        {
            Clear();
            foreach (var material in _materials.Values)
                Destroy(material);
            Destroy(_maskMaterial);
            Destroy(_outlineMaterial);
            Destroy(_iceMaterial);
        }

        private void Clear()
        {
            if (_content != null)
                Destroy(_content.gameObject);
            foreach (var mesh in _meshes)
                Destroy(mesh);
            _meshes.Clear();
            _blocks.Clear();
            _blockIce.Clear();
            _gateIce.Clear();
        }

        private void BuildFloor()
        {
            // Reaches under the walls so that there is no gap along them.
            const float margin = WallThickness * 0.6f;
            var ground = new SolidMeshBuilder();
            var size = new Rect(-margin, -margin, _level.Width + 2f * margin, _level.Height + 2f * margin);
            ground.AddFace(Outline.Rectangle(size, 0.01f), 0f, -0.01f);
            AddPart("Ground", ground, Palette.Ground);

            var tiles = new SolidMeshBuilder();
            for (var x = 0; x < _level.Width; x++)
                for (var y = 0; y < _level.Height; y++)
                    tiles.AddFace(Outline.Rectangle(new Rect(x, y, 1f, 1f), TileRadius), TileInset, 0f);
            AddPart("Tiles", tiles, Palette.Tile);
        }

        // A dark bar inside every wall. Without it the background shines through where two pieces meet.
        private void BuildWallCore()
        {
            const float inset = 0.06f;
            const float reach = 0.15f;
            const float depth = WallThickness - 2f * inset;
            var core = new SolidMeshBuilder();
            AddBar(new Rect(-reach, _level.Height + inset, _level.Width + 2f * reach, depth));
            AddBar(new Rect(-reach, inset - WallThickness, _level.Width + 2f * reach, depth));
            AddBar(new Rect(inset - WallThickness, -reach, depth, _level.Height + 2f * reach));
            AddBar(new Rect(_level.Width + inset, -reach, depth, _level.Height + 2f * reach));
            AddPart("Wall Core", core, Palette.WallGap);

            void AddBar(Rect rect) => core.AddSolid(Outline.Rectangle(rect, inset), -GroundDepth, WallHeight - inset, 0f);
        }

        // Gates and the walls between them.
        private void BuildEdge(BoardSide side)
        {
            var gates = _level.Gates.Where(g => g.Side == side).OrderBy(g => g.Start).ToList();
            var length = side == BoardSide.Top || side == BoardSide.Bottom ? _level.Width : _level.Height;

            var position = 0;
            foreach (var gate in gates)
            {
                BuildWall(side, position, gate.Start);
                BuildGate(gate);
                position = gate.Start + gate.Length;
            }

            BuildWall(side, position, length);
        }

        private void BuildWall(BoardSide side, int from, int to)
        {
            if (from >= to)
                return;
            if (to - from > LongestWall)
            {
                var middle = (from + to) / 2;
                BuildWall(side, from, middle);
                BuildWall(side, middle, to);
                return;
            }

            var wall = new SolidMeshBuilder();
            wall.AddSolid(Outline.Rectangle(GetEdgeRect(side, from, to - from), WallRadius), -GroundDepth, WallHeight, WallBevel);
            AddPart("Wall", wall, Palette.Wall);
        }

        private void BuildGate(Gate gate)
        {
            var rect = GetEdgeRect(gate.Side, gate.Start, gate.Length);
            var color = Palette.Of(gate.Color);
            var body = new SolidMeshBuilder();
            body.AddSolid(Outline.Rectangle(rect, WallRadius), -GroundDepth, WallHeight, WallBevel);
            AddPart($"Gate {gate.Color}", body, color);

            var outward = new Vector2(gate.Outward.X, gate.Outward.Y);
            var left = new Vector2(-outward.y, outward.x);
            var arrow = new SolidMeshBuilder();
            arrow.AddTriangleFace(
                rect.center + outward * ArrowSize,
                rect.center - outward * (ArrowSize * 0.8f) + left * ArrowSize,
                rect.center - outward * (ArrowSize * 0.8f) - left * ArrowSize,
                WallHeight + 0.01f);
            AddPart("Arrow", arrow, Palette.Lighter(color));
            if (gate.Ice > 0)
                _gateIce[gate] = AddIce(gate, rect, color);
        }

        // Covers the gate, with its colour shining through so that the player can plan ahead.
        private IceView AddIce(Gate gate, Rect rect, Color color)
        {
            const float top = WallHeight + IceThickness;
            var size = Vector2.one * IceThickness;
            var body = new SolidMeshBuilder();
            body.AddSolid(Outline.Rectangle(new Rect(rect.min - size, rect.size + 2f * size), WallRadius), -GroundDepth, top, WallBevel);

            var step = gate.IsHorizontal ? Vector3.right : Vector3.forward;
            var center = new Vector3(rect.center.x, top, rect.center.y);
            var cells = Enumerable.Range(0, gate.Length).Select(i => center + step * (i - (gate.Length - 1) * 0.5f)).ToList();

            var ice = AddChild<IceView>("Ice");
            ice.Build(_iceMaterial, _iceFont, cells, center + Vector3.up * IceNumberGap, GateNumberSize);
            ice.ShowNumber(gate.Ice);
            AddPart("Body", body, _iceMaterial).transform.SetParent(ice.transform, false);

            var core = new SolidMeshBuilder();
            core.AddFace(Outline.Rectangle(rect, WallRadius + FrozenColorInset), FrozenColorInset, top + 0.005f);
            AddPart("Color", core, Color.Lerp(color, Palette.Ice, 0.2f)).transform.SetParent(ice.transform, false);
            return ice;
        }

        private IceView AddIce(BlockView block, BlockShape shape, int number)
        {
            var cells = shape.Cells.Select(cell => new Vector3(cell.X + 0.5f, BlockView.Height, cell.Y + 0.5f)).ToList();
            var center = cells.Aggregate(Vector3.zero, (sum, cell) => sum + cell) / cells.Count;
            center.y = BlockView.Height + BlockView.StudHeight + IceNumberGap;

            var ice = AddChild<IceView>("Ice");
            ice.transform.SetParent(block.transform, false);
            ice.Build(_iceMaterial, _iceFont, cells, center, BlockNumberSize);
            ice.ShowNumber(number);
            ice.Freeze(block.GetComponent<MeshRenderer>());
            return ice;
        }

        private bool UpdateIce<T>(Dictionary<T, IceView> ice, T key, int number)
        {
            if (number > 0)
            {
                ice[key].ShowNumber(number);
                return false;
            }

            ice[key].Break(_shards);
            ice.Remove(key);
            return true;
        }

        private void BuildCorners()
        {
            const float round = WallCornerRadius;
            const float small = WallRadius;
            var size = Vector2.one * (WallThickness - WallGap);
            var right = _level.Width + WallGap;
            var top = _level.Height + WallGap;
            var corners = new SolidMeshBuilder();
            AddCorner(Outline.Rectangle(new Rect(new Vector2(-WallThickness, -WallThickness), size), round, small, small, small));
            AddCorner(Outline.Rectangle(new Rect(new Vector2(right, -WallThickness), size), small, round, small, small));
            AddCorner(Outline.Rectangle(new Rect(new Vector2(right, top), size), small, small, round, small));
            AddCorner(Outline.Rectangle(new Rect(new Vector2(-WallThickness, top), size), small, small, small, round));
            AddPart("Corners", corners, Palette.Wall);

            void AddCorner(Outline outline) => corners.AddSolid(outline, -GroundDepth, WallHeight, WallBevel);
        }

        private Rect GetEdgeRect(BoardSide side, int start, int length)
        {
            const float depth = WallThickness - WallGap;
            var from = start + WallGap;
            var size = length - 2f * WallGap;
            switch (side)
            {
                case BoardSide.Top: return new Rect(from, _level.Height + WallGap, size, depth);
                case BoardSide.Bottom: return new Rect(from, -WallThickness, size, depth);
                case BoardSide.Left: return new Rect(-WallThickness, from, depth, size);
                default: return new Rect(_level.Width + WallGap, from, depth, size);
            }
        }

        private T AddChild<T>(string childName) where T : Component
        {
            var child = new GameObject(childName).AddComponent<T>();
            child.transform.SetParent(_content, false);
            return child;
        }

        private GameObject AddPart(string partName, SolidMeshBuilder builder, Color color) =>
            AddPart(partName, builder, GetMaterial(color));

        private GameObject AddPart(string partName, SolidMeshBuilder builder, Material material)
        {
            var part = new GameObject(partName, typeof(MeshFilter), typeof(MeshRenderer));
            part.transform.SetParent(_content, false);
            var mesh = builder.ToMesh(partName);
            _meshes.Add(mesh);
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            return part;
        }

        // A material that ignores what is in front of it and leaves no trace for the rest.
        private Material CreateOverlay(int order)
        {
            var material = new Material(baseMaterial) { renderQueue = (int)RenderQueue.Geometry + order };
            material.SetFloat("_ZTest", (float)CompareFunction.Always);
            material.SetFloat("_ZWrite", 0f);
            return material;
        }

        private Material GetMaterial(Color color)
        {
            if (!_materials.TryGetValue(color, out var material))
                _materials[color] = material = new Material(baseMaterial) { color = color };
            return material;
        }

        private Rect GetScreenArea()
        {
            // The HUD canvas is an overlay, so its world corners are screen pixels.
            boardArea.GetWorldCorners(_areaCorners);
            return Rect.MinMaxRect(_areaCorners[0].x, _areaCorners[0].y, _areaCorners[2].x, _areaCorners[2].y);
        }

        // Finds the closest camera position that keeps the whole board inside the area.
        private void FrameCamera(Rect area)
        {
            _framedArea = area;
            var near = 1f;
            var far = 100f;
            for (var i = 0; i < 20; i++)
            {
                var distance = (near + far) * 0.5f;
                var bounds = PlaceCamera(distance, area.center);
                if (bounds.width <= area.width && bounds.height <= area.height)
                    far = distance;
                else
                    near = distance;
            }

            PlaceCamera(far, area.center);
        }

        // Centres the board on a screen point and returns the pixels it covers there.
        private Rect PlaceCamera(float distance, Vector2 screenCenter)
        {
            var view = boardCamera.transform;
            view.position = transform.position - view.forward * distance;
            var pixelSize = 2f * distance * Mathf.Tan(boardCamera.fieldOfView * 0.5f * Mathf.Deg2Rad) / boardCamera.pixelHeight;
            var bounds = GetScreenBounds();
            for (var i = 0; i < 4; i++)
            {
                var offset = (bounds.center - screenCenter) * pixelSize;
                view.position += view.right * offset.x + view.up * offset.y;
                bounds = GetScreenBounds();
            }

            return bounds;
        }

        private Rect GetScreenBounds()
        {
            var min = Vector2.positiveInfinity;
            var max = Vector2.negativeInfinity;
            foreach (var x in new[] { -WallThickness, _level.Width + WallThickness })
            {
                foreach (var y in new[] { -WallThickness, _level.Height + WallThickness })
                {
                    foreach (var height in new[] { -GroundDepth, WallHeight })
                    {
                        var point = boardCamera.WorldToScreenPoint(_content.TransformPoint(new Vector3(x, height, y)));
                        if (point.z <= 0f)
                            return new Rect(0f, 0f, float.MaxValue, float.MaxValue);
                        min = Vector2.Min(min, point);
                        max = Vector2.Max(max, point);
                    }
                }
            }

            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
    }
}
