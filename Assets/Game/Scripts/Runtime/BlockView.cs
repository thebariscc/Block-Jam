using System.Collections;
using System.Linq;
using BlockJam.Core;
using UnityEngine;

namespace BlockJam
{
    /// <summary>Draws one block. Its local X/Z axes are the board's X/Y axes, one unit per cell.</summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class BlockView : MonoBehaviour
    {
        public const float Height = 0.5f;
        public const float StudHeight = 0.13f;

        private const float Inset = 0.02f;
        private const float OuterRadius = 0.24f;
        private const float InnerRadius = 0.16f;
        private const float Bevel = 0.09f;
        private const float StudOffset = 0.25f;
        private const float StudRadius = 0.168f;
        private const float StudBevel = 0.075f;
        private const float OutlineWidth = 0.055f;

        private const float LiftHeight = 0.07f;
        private const float FollowSpeed = 30f;
        private const float ExitSpeed = 7f;
        private const float DropSpeed = 4f;
        private const float PopDuration = 0.22f;

        private static readonly int ClipPlane = Shader.PropertyToID("_ClipPlane");

        private Mesh _mesh;
        private Mesh _outlineMesh;
        private MeshRenderer _outline;
        private Material _material;
        private Material _maskMaterial;
        private Material _exitMaterial;
        private BlockShape _shape;
        private Vector3 _target;
        private bool _isLeaving;

        public void Build(BlockShape shape, Material material, Material maskMaterial, Material outlineMaterial)
        {
            _shape = shape;
            _material = material;
            _maskMaterial = maskMaterial;

            var builder = new SolidMeshBuilder();
            builder.AddSolid(Outline.Cells(shape, Inset, OuterRadius, InnerRadius), 0f, Height, Bevel);
            foreach (var cell in shape.Cells)
            {
                foreach (var x in new[] { -StudOffset, StudOffset })
                {
                    foreach (var y in new[] { -StudOffset, StudOffset })
                    {
                        var center = new Vector2(cell.X + 0.5f + x, cell.Y + 0.5f + y);
                        builder.AddSolid(Outline.Circle(center, StudRadius), Height, Height + StudHeight, StudBevel);
                    }
                }
            }

            _mesh = builder.ToMesh("Block");
            GetComponent<MeshFilter>().sharedMesh = _mesh;
            GetComponent<MeshRenderer>().sharedMaterial = material;
            BuildOutline(outlineMaterial);
        }

        public void SnapTo(float x, float y)
        {
            MoveTo(x, y, false);
            transform.localPosition = _target;
        }

        /// <param name="held">Whether a finger is on the block. It is lifted and outlined meanwhile.</param>
        public void MoveTo(float x, float y, bool held)
        {
            _target = new Vector3(x, held ? LiftHeight : 0f, y);
            ShowOutline(held);
        }

        /// <summary>Pushes the block into a gate, where it breaks into shards, then destroys it.</summary>
        public void Exit(GridPos origin, Gate gate, ShardEmitter shards)
        {
            _isLeaving = true;
            ShowOutline(false);
            var outward = new Vector3(gate.Outward.X, 0f, gate.Outward.Y);
            var size = gate.IsHorizontal ? _shape.Height : _shape.Width;
            var start = new Vector3(origin.X, 0f, origin.Y);

            // The far side of the block stands on the edge of the board when it starts to leave.
            var edge = start;
            if (gate.Side == BoardSide.Top)
                edge.z += _shape.Height;
            else if (gate.Side == BoardSide.Right)
                edge.x += _shape.Width;
            var normal = transform.parent.TransformDirection(outward);
            var limit = Vector3.Dot(transform.parent.TransformPoint(edge), normal);

            // A copy, because the plane must not cut the shards or the other blocks of this colour.
            _exitMaterial = GetComponent<MeshRenderer>().material;
            _exitMaterial.SetVector(ClipPlane, new Vector4(normal.x, normal.y, normal.z, limit));
            StartCoroutine(ExitRoutine(start + outward * size, edge, outward, shards));
        }

        /// <summary>Removes the block on the spot, for boosters.</summary>
        public void Pop()
        {
            _isLeaving = true;
            StartCoroutine(PopRoutine());
        }

        // The same block, a little bigger on every side.
        private void BuildOutline(Material material)
        {
            var builder = new SolidMeshBuilder();
            var edge = Outline.Cells(_shape, Inset - OutlineWidth, OuterRadius + OutlineWidth, InnerRadius - OutlineWidth);
            builder.AddSolid(edge, 0f, Height + OutlineWidth, Bevel + OutlineWidth);
            _outlineMesh = builder.ToMesh("Outline");

            var child = new GameObject("Outline", typeof(MeshFilter), typeof(MeshRenderer));
            child.transform.SetParent(transform, false);
            child.GetComponent<MeshFilter>().sharedMesh = _outlineMesh;
            _outline = child.GetComponent<MeshRenderer>();
            _outline.sharedMaterial = material;
            _outline.enabled = false;
        }

        // The outline goes all the way around the block, also where a wall or another block hides it.
        private void ShowOutline(bool isVisible)
        {
            if (_outline.enabled == isVisible)
                return;
            _outline.enabled = isVisible;

            // With a second material the block is drawn once more, into the mask.
            GetComponent<MeshRenderer>().sharedMaterials = isVisible ? new[] { _material, _maskMaterial } : new[] { _material };
        }

        private void Update()
        {
            if (_isLeaving)
                return;
            var t = 1f - Mathf.Exp(-FollowSpeed * Time.deltaTime);
            transform.localPosition = Vector3.Lerp(transform.localPosition, _target, t);
        }

        private void OnDestroy()
        {
            Destroy(_mesh);
            Destroy(_outlineMesh);
            if (_exitMaterial != null)
                Destroy(_exitMaterial);
        }

        private IEnumerator ExitRoutine(Vector3 end, Vector3 edge, Vector3 outward, ShardEmitter shards)
        {
            var cells = _shape.Cells.Select(cell => new Vector3(cell.X + 0.5f, Height, cell.Y + 0.5f)).ToList();
            while (transform.localPosition != end)
            {
                // Lands at once so that it fits under the top of the gate.
                var position = transform.localPosition;
                var height = Mathf.MoveTowards(position.y, end.y, DropSpeed * Time.deltaTime);
                position.y = end.y;
                position = Vector3.MoveTowards(position, end, ExitSpeed * Time.deltaTime);
                position.y = height;
                transform.localPosition = position;

                // A cell breaks when its middle reaches the gate.
                for (var i = cells.Count - 1; i >= 0; i--)
                {
                    var center = new Vector3(position.x, 0f, position.z) + cells[i];
                    if (Vector3.Dot(center - edge, outward) < 0f)
                        continue;
                    shards.ThrowTowards(center, outward, _material);
                    cells.RemoveAt(i);
                }

                yield return null;
            }

            Destroy(gameObject);
        }

        private IEnumerator PopRoutine()
        {
            var start = transform.localPosition;
            var center = new Vector3(_shape.Width * 0.5f, 0f, _shape.Height * 0.5f);
            for (var time = 0f; time < PopDuration; time += Time.deltaTime)
            {
                // Swells a little before it shrinks away.
                var t = time / PopDuration;
                var scale = 1f + 0.9f * t - 1.9f * t * t;
                transform.localScale = Vector3.one * scale;
                transform.localPosition = start + center * (1f - scale);
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
