using System.Collections.Generic;
using System.Linq;
using BlockJam.Core;
using UnityEngine;

namespace BlockJam
{
    /// <summary>
    /// A closed shape with rounded corners on the board plane, listed counter-clockwise. Every
    /// point knows its outward normal, so the shape can be shrunk evenly for bevelled edges.
    /// </summary>
    public sealed class Outline
    {
        public readonly struct Point
        {
            public readonly Vector2 Position;
            public readonly Vector2 Normal;

            public Point(Vector2 position, Vector2 normal)
            {
                Position = position;
                Normal = normal;
            }

            public Vector2 Shrink(float amount) => Position - Normal * amount;
        }

        private const int MinCornerSteps = 6;
        private const float CornerStepsPerRadius = 30f;
        private const int CircleSteps = 18;

        public IReadOnlyList<Point> Points { get; }
        public bool IsConvex { get; }

        private Outline(IReadOnlyList<Point> points, bool isConvex)
        {
            Points = points;
            IsConvex = isConvex;
        }

        public static Outline Circle(Vector2 center, float radius)
        {
            var points = new Point[CircleSteps];
            for (var i = 0; i < CircleSteps; i++)
            {
                var normal = Direction(i * 2f * Mathf.PI / CircleSteps);
                points[i] = new Point(center + normal * radius, normal);
            }

            return new Outline(points, true);
        }

        public static Outline Rectangle(Rect rect, float radius) => Rectangle(rect, radius, radius, radius, radius);

        public static Outline Rectangle(Rect rect, float bottomLeft, float bottomRight, float topRight, float topLeft)
        {
            var points = new List<Point>();
            AddCorner(points, new Vector2(rect.xMin, rect.yMin), Vector2.left, Vector2.down, bottomLeft);
            AddCorner(points, new Vector2(rect.xMax, rect.yMin), Vector2.down, Vector2.right, bottomRight);
            AddCorner(points, new Vector2(rect.xMax, rect.yMax), Vector2.right, Vector2.up, topRight);
            AddCorner(points, new Vector2(rect.xMin, rect.yMax), Vector2.up, Vector2.left, topLeft);
            return new Outline(points, true);
        }

        /// <summary>The outline around a group of connected cells without holes.</summary>
        public static Outline Cells(BlockShape shape, float inset, float outerRadius, float innerRadius)
        {
            var corners = TraceCorners(shape);
            var points = new List<Point>();
            var isConvex = true;
            for (var i = 0; i < corners.Count; i++)
            {
                var corner = corners[i];
                var normalIn = RightOf(corner - corners[(i + corners.Count - 1) % corners.Count]);
                var normalOut = RightOf(corners[(i + 1) % corners.Count] - corner);
                var isOuter = Cross(normalIn, normalOut) > 0f;
                isConvex &= isOuter;
                AddCorner(points, corner - (normalIn + normalOut) * inset, normalIn, normalOut, isOuter ? outerRadius : -innerRadius);
            }

            return new Outline(points, isConvex);
        }

        // A negative radius rounds an inner corner, where the arc bends the other way.
        private static void AddCorner(List<Point> points, Vector2 corner, Vector2 normalIn, Vector2 normalOut, float radius)
        {
            var center = corner - (normalIn + normalOut) * radius;
            var steps = Mathf.Max(MinCornerSteps, Mathf.CeilToInt(Mathf.Abs(radius) * CornerStepsPerRadius));
            for (var i = 0; i <= steps; i++)
            {
                var normal = ((Vector2)Vector3.Slerp(normalIn, normalOut, i / (float)steps)).normalized;
                points.Add(new Point(center + normal * radius, normal));
            }
        }

        // Walks along the cell edges that have the shape on their left and nothing on their right.
        private static List<Vector2> TraceCorners(BlockShape shape)
        {
            var next = new Dictionary<GridPos, GridPos>();
            foreach (var cell in shape.Cells)
            {
                var bottomLeft = cell;
                var bottomRight = cell + new GridPos(1, 0);
                var topRight = cell + new GridPos(1, 1);
                var topLeft = cell + new GridPos(0, 1);
                if (!shape.Contains(cell + new GridPos(0, -1))) next[bottomLeft] = bottomRight;
                if (!shape.Contains(cell + new GridPos(1, 0))) next[bottomRight] = topRight;
                if (!shape.Contains(cell + new GridPos(0, 1))) next[topRight] = topLeft;
                if (!shape.Contains(cell + new GridPos(-1, 0))) next[topLeft] = bottomLeft;
            }

            var loop = new List<Vector2>();
            var start = next.Keys.First();
            var position = start;
            do
            {
                loop.Add(new Vector2(position.X, position.Y));
                position = next[position];
            }
            while (!position.Equals(start));

            // Only the points where the direction changes are corners.
            return loop.Where((point, i) =>
            {
                var before = point - loop[(i + loop.Count - 1) % loop.Count];
                var after = loop[(i + 1) % loop.Count] - point;
                return Mathf.Abs(Cross(before, after)) > 0.5f;
            }).ToList();
        }

        private static Vector2 RightOf(Vector2 direction) => new Vector2(direction.y, -direction.x).normalized;
        private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
        private static Vector2 Direction(float angle) => new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }
}
