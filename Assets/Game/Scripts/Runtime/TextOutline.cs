using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlockJam
{
    /// <summary>
    /// Smooth outlines of any thickness around a text. Unity's own Outline only draws four copies,
    /// which shows gaps on thick letters.
    /// </summary>
    public sealed class TextOutline : BaseMeshEffect
    {
        [Serializable]
        private struct Layer
        {
            public Color color;
            [Tooltip("How far it reaches beyond the letters.")]
            public float width;
            [Tooltip("Moves it down so the letters look raised.")]
            public float drop;
        }

        // Thick outlines need more copies, otherwise they look bumpy around the ends of the letters.
        private const int MinDirections = 16;
        private const float DirectionsPerWidth = 1.4f;

        // A wide ring of copies leaves a hole around small parts, like the dot of a question mark.
        // More rings inside it fill the hole.
        private const float RingDistance = 16f;

        private static readonly List<UIVertex> Source = new List<UIVertex>();
        private static readonly List<UIVertex> Result = new List<UIVertex>();

        [Tooltip("From the innermost to the outermost.")]
        [SerializeField] private Layer[] layers;

        /// <summary>Replaces the layers by a single one, for texts that are not part of the scene.</summary>
        public void SetOutline(Color color, float width)
        {
            layers = new[] { new Layer { color = color, width = width } };
            graphic.SetVerticesDirty();
        }

        public override void ModifyMesh(VertexHelper helper)
        {
            if (!IsActive() || helper.currentVertCount == 0)
                return;

            Source.Clear();
            Result.Clear();
            helper.GetUIVertexStream(Source);
            for (var i = layers.Length - 1; i >= 0; i--)
                AddLayer(layers[i]);
            Result.AddRange(Source);
            helper.Clear();
            helper.AddUIVertexTriangleStream(Result);
        }

        private void AddLayer(Layer layer)
        {
            for (var width = layer.width; width > 0f; width -= RingDistance)
                AddRing(layer, width);
        }

        private void AddRing(Layer layer, float width)
        {
            var directions = Mathf.Max(MinDirections, Mathf.CeilToInt(width * DirectionsPerWidth));
            for (var i = 0; i < directions; i++)
            {
                var angle = i * 2f * Mathf.PI / directions;
                var offset = new Vector3(Mathf.Cos(angle) * width, Mathf.Sin(angle) * width - layer.drop);
                foreach (var original in Source)
                {
                    var vertex = original;
                    vertex.position += offset;
                    vertex.color = layer.color;
                    Result.Add(vertex);
                }
            }
        }
    }
}
