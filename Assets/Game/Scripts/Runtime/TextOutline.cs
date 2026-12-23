using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlockJam
{
    /// <summary>
    /// A smooth outline of any thickness around a text. Unity's own Outline only draws four
    /// copies, which shows gaps on thick letters. Several can be stacked, the last one is outermost.
    /// </summary>
    public sealed class TextOutline : BaseMeshEffect
    {
        private const int Directions = 16;

        private static readonly List<UIVertex> Source = new List<UIVertex>();
        private static readonly List<UIVertex> Result = new List<UIVertex>();

        [SerializeField] private Color color = Color.black;
        [SerializeField] private float width = 4f;
        [Tooltip("Moves the outline down so the letters look raised.")]
        [SerializeField] private float drop = 2f;

        public override void ModifyMesh(VertexHelper helper)
        {
            if (!IsActive() || helper.currentVertCount == 0)
                return;

            Source.Clear();
            Result.Clear();
            helper.GetUIVertexStream(Source);
            for (var i = 0; i < Directions; i++)
            {
                var angle = i * 2f * Mathf.PI / Directions;
                AddCopy(new Vector3(Mathf.Cos(angle) * width, Mathf.Sin(angle) * width - drop));
            }

            Result.AddRange(Source);
            helper.Clear();
            helper.AddUIVertexTriangleStream(Result);
        }

        private void AddCopy(Vector3 offset)
        {
            foreach (var original in Source)
            {
                var vertex = original;
                vertex.position += offset;
                Color32 tint = color;
                tint.a = (byte)(tint.a * original.color.a / 255);
                vertex.color = tint;
                Result.Add(vertex);
            }
        }
    }
}
