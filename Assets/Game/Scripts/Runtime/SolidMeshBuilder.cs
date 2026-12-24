using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BlockJam
{
    /// <summary>Raises outlines into solid pieces with soft edges and collects them in one mesh.</summary>
    public sealed class SolidMeshBuilder
    {
        private const int BevelSteps = 4;

        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<int> _triangles = new List<int>();

        /// <summary>Adds a piece standing on "bottom". The bevel must be smaller than the corner radius.</summary>
        public void AddSolid(Outline outline, float bottom, float top, float bevel)
        {
            var ring = AddRing(outline, 0f, bottom, 0f);
            for (var i = 0; i <= BevelSteps; i++)
            {
                var angle = i * 0.5f * Mathf.PI / BevelSteps;
                var next = AddRing(outline, bevel * (1f - Mathf.Cos(angle)), top - bevel * (1f - Mathf.Sin(angle)), angle);
                Connect(ring, next, outline.Points.Count);
                ring = next;
            }

            AddFace(outline, bevel, top);
        }

        /// <summary>Adds only the flat top of an outline.</summary>
        public void AddFace(Outline outline, float shrink, float height)
        {
            var first = _vertices.Count;
            var points = outline.Points.Select(p => p.Shrink(shrink)).ToList();
            foreach (var point in points)
                AddVertex(point, height, Vector3.up);

            if (outline.IsConvex)
            {
                for (var i = 1; i < points.Count - 1; i++)
                    AddTriangle(first, first + i, first + i + 1);
            }
            else
            {
                ClipEars(points, first);
            }
        }

        /// <summary>Adds a flat ring along the inside of an outline.</summary>
        public void AddBand(Outline outline, float from, float to, float height)
        {
            const float up = 0.5f * Mathf.PI;
            Connect(AddRing(outline, from, height, up), AddRing(outline, to, height, up), outline.Points.Count);
        }

        /// <summary>Closes a convex piece from below, for pieces that can be seen from every side.</summary>
        public void AddUnderside(Outline outline, float height)
        {
            var first = _vertices.Count;
            foreach (var point in outline.Points)
                AddVertex(point.Position, height, Vector3.down);
            for (var i = 1; i < outline.Points.Count - 1; i++)
                AddTriangle(first, first + i + 1, first + i);
        }

        public void AddTriangleFace(Vector2 a, Vector2 b, Vector2 c, float height)
        {
            var first = _vertices.Count;
            AddVertex(a, height, Vector3.up);
            AddVertex(b, height, Vector3.up);
            AddVertex(c, height, Vector3.up);
            AddTriangle(first, first + 1, first + 2);
        }

        /// <param name="isReadable">Particles need a mesh that stays in memory, everything else does not.</param>
        public Mesh ToMesh(string name, bool isReadable = false)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(_vertices);
            mesh.SetNormals(_normals);
            mesh.SetTriangles(_triangles, 0);
            mesh.UploadMeshData(!isReadable);
            return mesh;
        }

        private int AddRing(Outline outline, float shrink, float height, float angle)
        {
            var first = _vertices.Count;
            foreach (var point in outline.Points)
            {
                var side = point.Normal * Mathf.Cos(angle);
                AddVertex(point.Shrink(shrink), height, new Vector3(side.x, Mathf.Sin(angle), side.y));
            }

            return first;
        }

        private void Connect(int lower, int upper, int count)
        {
            for (var i = 0; i < count; i++)
            {
                var next = (i + 1) % count;
                AddTriangle(lower + i, upper + next, upper + i);
                AddTriangle(lower + i, lower + next, upper + next);
            }
        }

        // Cuts corners off a hollow shape until only triangles are left.
        private void ClipEars(List<Vector2> points, int first)
        {
            var remaining = Enumerable.Range(0, points.Count).ToList();
            while (remaining.Count > 2)
            {
                var ear = 0;
                while (ear < remaining.Count && !IsEar(points, remaining, ear))
                    ear++;
                if (ear == remaining.Count)
                    return;
                AddTriangle(
                    first + remaining[(ear + remaining.Count - 1) % remaining.Count],
                    first + remaining[ear],
                    first + remaining[(ear + 1) % remaining.Count]);
                remaining.RemoveAt(ear);
            }
        }

        private static bool IsEar(List<Vector2> points, List<int> remaining, int i)
        {
            var before = remaining[(i + remaining.Count - 1) % remaining.Count];
            var after = remaining[(i + 1) % remaining.Count];
            var a = points[before];
            var b = points[remaining[i]];
            var c = points[after];
            if (Cross(a, b, c) <= 0f)
                return false;

            foreach (var other in remaining)
            {
                if (other == before || other == remaining[i] || other == after)
                    continue;
                var p = points[other];
                if (Cross(a, b, p) >= 0f && Cross(b, c, p) >= 0f && Cross(c, a, p) >= 0f)
                    return false;
            }

            return true;
        }

        private static float Cross(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

        private void AddVertex(Vector2 position, float height, Vector3 normal)
        {
            _vertices.Add(new Vector3(position.x, height, position.y));
            _normals.Add(normal);
        }

        // Takes corners counter-clockwise as seen from the front; Unity wants them clockwise.
        private void AddTriangle(int a, int b, int c)
        {
            _triangles.Add(a);
            _triangles.Add(c);
            _triangles.Add(b);
        }
    }
}
