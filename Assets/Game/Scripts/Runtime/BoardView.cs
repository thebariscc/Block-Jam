using System.Collections.Generic;
using System.Linq;
using BlockJam.Core;
using UnityEngine;

namespace BlockJam
{
    /// <summary>Builds the board of a level out of cubes and keeps the camera framed on it.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const float WallThickness = 0.35f;
        private const float WallHeight = 0.45f;
        private const float FloorThickness = 0.2f;
        private const float TileInset = 0.03f;

        // Share of the screen the board may fill, measured from the centre. Leaves room for the HUD.
        private const float ViewportHalfWidth = 0.46f;
        private const float ViewportHalfHeight = 0.34f;

        private static readonly Color FloorColor = new Color(0.16f, 0.18f, 0.26f);
        private static readonly Color TileColor = new Color(0.24f, 0.27f, 0.37f);
        private static readonly Color WallColor = new Color(0.42f, 0.46f, 0.58f);

        [SerializeField] private Camera boardCamera;
        [SerializeField] private Mesh cubeMesh;
        [SerializeField] private Material baseMaterial;

        private readonly Dictionary<Color, Material> _materials = new Dictionary<Color, Material>();
        private readonly List<BlockView> _blocks = new List<BlockView>();
        private Transform _content;
        private LevelData _level;
        private Vector2Int _framedScreen;

        public void Build(LevelData level)
        {
            if (_content != null)
                Destroy(_content.gameObject);

            _level = level;
            _content = new GameObject("Content").transform;
            _content.SetParent(transform, false);
            _content.localPosition = new Vector3(-level.Width * 0.5f, 0f, -level.Height * 0.5f);

            BuildFloor();
            BuildEdges();
            BuildBlocks();
            FrameCamera();
        }

        public BlockView GetBlock(int id) => _blocks[id];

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

        private void LateUpdate()
        {
            if (_level != null && _framedScreen != new Vector2Int(Screen.width, Screen.height))
                FrameCamera();
        }

        private void OnDestroy()
        {
            foreach (var material in _materials.Values)
                Destroy(material);
        }

        private void BuildFloor()
        {
            var size = new Vector2(_level.Width, _level.Height);
            AddCube("Floor", size * 0.5f, size, -FloorThickness, FloorThickness - 0.02f, FloorColor);
            for (var x = 0; x < _level.Width; x++)
                for (var y = 0; y < _level.Height; y++)
                    AddCube("Tile", new Vector2(x + 0.5f, y + 0.5f), Vector2.one * (1f - 2f * TileInset), -FloorThickness, FloorThickness, TileColor);
        }

        private void BuildEdges()
        {
            foreach (BoardSide side in System.Enum.GetValues(typeof(BoardSide)))
            {
                var horizontal = side == BoardSide.Top || side == BoardSide.Bottom;
                var gates = _level.Gates.Where(g => g.Side == side).ToList();
                foreach (var gate in gates)
                    AddEdge("Gate", side, gate.Start, gate.Length, ToColor(gate.Color));

                var length = horizontal ? _level.Width : _level.Height;
                for (var i = 0; i < length; i++)
                    if (!gates.Any(g => g.Covers(i, 1)))
                        AddEdge("Wall", side, i, 1, WallColor);
            }

            const float half = WallThickness * 0.5f;
            foreach (var x in new[] { -half, _level.Width + half })
                foreach (var y in new[] { -half, _level.Height + half })
                    AddCube("Corner", new Vector2(x, y), Vector2.one * WallThickness, -FloorThickness, WallHeight + FloorThickness, WallColor);
        }

        private void AddEdge(string objectName, BoardSide side, int start, int length, Color color)
        {
            const float half = WallThickness * 0.5f;
            var middle = start + length * 0.5f;
            Vector2 center;
            switch (side)
            {
                case BoardSide.Top: center = new Vector2(middle, _level.Height + half); break;
                case BoardSide.Bottom: center = new Vector2(middle, -half); break;
                case BoardSide.Left: center = new Vector2(-half, middle); break;
                default: center = new Vector2(_level.Width + half, middle); break;
            }

            var horizontal = side == BoardSide.Top || side == BoardSide.Bottom;
            var size = horizontal ? new Vector2(length, WallThickness) : new Vector2(WallThickness, length);
            AddCube(objectName, center, size, -FloorThickness, WallHeight + FloorThickness, color);
        }

        private void BuildBlocks()
        {
            _blocks.Clear();
            foreach (var data in _level.Blocks)
            {
                var block = new GameObject($"Block {data.Color}").AddComponent<BlockView>();
                block.transform.SetParent(_content, false);
                block.Build(data.Shape, cubeMesh, GetMaterial(ToColor(data.Color)));
                block.SnapTo(data.Origin.X, data.Origin.Y);
                _blocks.Add(block);
            }
        }

        private void AddCube(string objectName, Vector2 center, Vector2 size, float bottom, float height, Color color)
        {
            var cube = new GameObject(objectName, typeof(MeshFilter), typeof(MeshRenderer));
            cube.transform.SetParent(_content, false);
            cube.transform.localPosition = new Vector3(center.x, bottom + height * 0.5f, center.y);
            cube.transform.localScale = new Vector3(size.x, height, size.y);
            cube.GetComponent<MeshFilter>().sharedMesh = cubeMesh;
            cube.GetComponent<MeshRenderer>().sharedMaterial = GetMaterial(color);
        }

        private Material GetMaterial(Color color)
        {
            if (!_materials.TryGetValue(color, out var material))
                _materials[color] = material = new Material(baseMaterial) { color = color };
            return material;
        }

        // Moves the camera back along its view direction until the whole board fits the screen.
        private void FrameCamera()
        {
            _framedScreen = new Vector2Int(Screen.width, Screen.height);

            var near = 1f;
            var far = 100f;
            for (var i = 0; i < 20; i++)
            {
                var distance = (near + far) * 0.5f;
                PlaceCamera(distance);
                if (IsBoardVisible())
                    far = distance;
                else
                    near = distance;
            }

            PlaceCamera(far);
        }

        private void PlaceCamera(float distance) =>
            boardCamera.transform.position = transform.position - boardCamera.transform.forward * distance;

        private bool IsBoardVisible()
        {
            foreach (var x in new[] { -WallThickness, _level.Width + WallThickness })
            {
                foreach (var y in new[] { -WallThickness, _level.Height + WallThickness })
                {
                    var point = boardCamera.WorldToViewportPoint(_content.TransformPoint(new Vector3(x, WallHeight, y)));
                    if (point.z <= 0f || Mathf.Abs(point.x - 0.5f) > ViewportHalfWidth || Mathf.Abs(point.y - 0.5f) > ViewportHalfHeight)
                        return false;
                }
            }

            return true;
        }

        private static Color ToColor(BlockColor color)
        {
            switch (color)
            {
                case BlockColor.Red: return new Color(0.90f, 0.22f, 0.24f);
                case BlockColor.Blue: return new Color(0.16f, 0.45f, 0.95f);
                case BlockColor.Green: return new Color(0.20f, 0.72f, 0.33f);
                case BlockColor.Yellow: return new Color(0.98f, 0.78f, 0.16f);
                case BlockColor.Purple: return new Color(0.60f, 0.32f, 0.86f);
                default: return new Color(0.97f, 0.52f, 0.14f);
            }
        }
    }
}
