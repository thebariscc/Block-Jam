using System.Collections.Generic;
using BlockJam.Core;
using UnityEngine;

namespace BlockJam
{
    /// <summary>Crosshairs above the cells that the rocket can hit.</summary>
    public sealed class TargetMarks : MonoBehaviour
    {
        private const float Radius = 0.3f;
        private const float RingWidth = 0.075f;
        private const float DotRadius = 0.065f;
        private const float LineLength = 0.2f;
        private const float Border = 0.035f;

        private const float PulseSize = 0.08f;
        private const float PulseSpeed = 7f;

        private readonly List<Transform> _marks = new List<Transform>();
        private Mesh _borderMesh;
        private Mesh _mesh;

        public void Show(IEnumerable<GridPos> cells, float height, Material material, Material borderMaterial)
        {
            _borderMesh = CreateMesh(Border, 0f);
            _mesh = CreateMesh(0f, 0.01f);
            foreach (var cell in cells)
            {
                var mark = new GameObject("Target").transform;
                mark.SetParent(transform, false);
                mark.localPosition = new Vector3(cell.X + 0.5f, height, cell.Y + 0.5f);
                AddPart(mark, _borderMesh, borderMaterial);
                AddPart(mark, _mesh, material);
                _marks.Add(mark);
            }
        }

        private void Update()
        {
            var scale = 1f + PulseSize * Mathf.Sin(Time.time * PulseSpeed);
            foreach (var mark in _marks)
                mark.localScale = Vector3.one * scale;
        }

        private void OnDestroy()
        {
            Destroy(_borderMesh);
            Destroy(_mesh);
        }

        private static void AddPart(Transform mark, Mesh mesh, Material material)
        {
            var part = new GameObject(mesh.name, typeof(MeshFilter), typeof(MeshRenderer));
            part.transform.SetParent(mark, false);
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        // A dot in a ring with four lines across it. "Grow" makes every part thicker, for the border.
        private static Mesh CreateMesh(float grow, float height)
        {
            var builder = new SolidMeshBuilder();
            builder.AddBand(Outline.Circle(Vector2.zero, Radius + grow), 0f, RingWidth + 2f * grow, height);
            builder.AddFace(Outline.Circle(Vector2.zero, DotRadius + grow), 0f, height);
            foreach (var direction in new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right })
            {
                var size = new Vector2(Mathf.Abs(direction.x), Mathf.Abs(direction.y)) * (LineLength - RingWidth) + Vector2.one * (RingWidth + 2f * grow);
                var center = direction * (Radius - RingWidth * 0.5f);
                builder.AddFace(Outline.Rectangle(new Rect(center - size * 0.5f, size), 0.02f), 0f, height);
            }

            return builder.ToMesh(grow > 0f ? "Border" : "Mark");
        }
    }
}
