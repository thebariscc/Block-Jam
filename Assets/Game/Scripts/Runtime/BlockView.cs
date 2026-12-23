using System.Collections;
using BlockJam.Core;
using UnityEngine;

namespace BlockJam
{
    /// <summary>Draws one block. Its local X/Z axes are the board's X/Y axes, one unit per cell.</summary>
    public sealed class BlockView : MonoBehaviour
    {
        public const float Height = 0.6f;

        private const float Inset = 0.05f;
        private const float LiftHeight = 0.2f;
        private const float FollowSpeed = 30f;
        private const float ExitDuration = 0.25f;

        private BlockShape _shape;
        private Vector3 _target;
        private bool _isExiting;

        public void Build(BlockShape shape, Mesh cube, Material material)
        {
            _shape = shape;

            // One cube per cell, plus fillers between neighbours so the block reads as a single piece.
            const float size = 1f - 2f * Inset;
            foreach (var cell in shape.Cells)
            {
                var right = shape.Contains(cell + new GridPos(1, 0));
                var up = shape.Contains(cell + new GridPos(0, 1));
                var center = new Vector2(cell.X + 0.5f, cell.Y + 0.5f);

                AddCube(cube, material, center, new Vector2(size, size));
                if (right)
                    AddCube(cube, material, center + new Vector2(0.5f, 0f), new Vector2(2f * Inset, size));
                if (up)
                    AddCube(cube, material, center + new Vector2(0f, 0.5f), new Vector2(size, 2f * Inset));
                if (right && up && shape.Contains(cell + new GridPos(1, 1)))
                    AddCube(cube, material, center + new Vector2(0.5f, 0.5f), new Vector2(2f * Inset, 2f * Inset));
            }
        }

        public void SnapTo(float x, float y)
        {
            MoveTo(x, y, false);
            transform.localPosition = _target;
        }

        public void MoveTo(float x, float y, bool lifted) => _target = new Vector3(x, lifted ? LiftHeight : 0f, y);

        /// <summary>Squeezes the block into the gate it leaves through, then destroys it.</summary>
        public void Exit(GridPos origin, Gate gate)
        {
            _isExiting = true;
            StartCoroutine(ExitRoutine(origin, gate));
        }

        private void Update()
        {
            if (_isExiting)
                return;
            var t = 1f - Mathf.Exp(-FollowSpeed * Time.deltaTime);
            transform.localPosition = Vector3.Lerp(transform.localPosition, _target, t);
        }

        private IEnumerator ExitRoutine(GridPos origin, Gate gate)
        {
            var start = transform.localPosition;
            var end = new Vector3(origin.X, 0f, origin.Y);
            if (gate.Side == BoardSide.Top)
                end.z += _shape.Height;
            else if (gate.Side == BoardSide.Right)
                end.x += _shape.Width;
            var endScale = gate.IsHorizontal ? new Vector3(1f, 1f, 0f) : new Vector3(0f, 1f, 1f);

            for (var time = 0f; time < ExitDuration; time += Time.deltaTime)
            {
                var t = time / ExitDuration;
                transform.localPosition = Vector3.Lerp(start, end, t);
                transform.localScale = Vector3.Lerp(Vector3.one, endScale, t);
                yield return null;
            }

            Destroy(gameObject);
        }

        private void AddCube(Mesh cube, Material material, Vector2 center, Vector2 size)
        {
            var part = new GameObject("Cube", typeof(MeshFilter), typeof(MeshRenderer));
            part.transform.SetParent(transform, false);
            part.transform.localPosition = new Vector3(center.x, Height * 0.5f, center.y);
            part.transform.localScale = new Vector3(size.x, Height, size.y);
            part.GetComponent<MeshFilter>().sharedMesh = cube;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
        }
    }
}
