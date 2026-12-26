using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlockJam
{
    /// <summary>The ice around a block or on a gate, with the number of blocks that still have to leave.</summary>
    public sealed class IceView : MonoBehaviour
    {
        // The number is drawn with this many pixels and then shrunk to its size on the board.
        private const int FontSize = 110;
        private const float NumberOutline = 9f;

        // Numbers with two digits are smaller, so that they stay on the block or gate.
        private const float TwoDigitScale = 0.8f;

        private Material _material;
        private IReadOnlyList<Vector3> _cells;
        private Text _number;
        private MeshRenderer _body;
        private Material _bodyMaterial;
        private MeshRenderer _detail;

        /// <param name="material">What the ice and its shards look like.</param>
        /// <param name="font">The font of the number.</param>
        /// <param name="cells">Where the ice breaks.</param>
        /// <param name="numberPosition">Middle of the number, which lies flat above the ice.</param>
        /// <param name="numberSize">Height of the number in cells.</param>
        public void Build(Material material, Font font, IReadOnlyList<Vector3> cells, Vector3 numberPosition, float numberSize)
        {
            _material = material;
            _cells = cells;
            _number = CreateNumber(font, numberPosition, numberSize);
        }

        /// <summary>Hides the colour of something until the ice breaks.</summary>
        /// <param name="body">Turns to ice.</param>
        /// <param name="detail">Disappears, when there is something on the body that would give the colour away.</param>
        public void Freeze(MeshRenderer body, MeshRenderer detail = null)
        {
            _body = body;
            _bodyMaterial = body.sharedMaterial;
            body.sharedMaterial = _material;
            _detail = detail;
            if (detail != null)
                detail.enabled = false;
        }

        public void ShowNumber(int number)
        {
            _number.text = number.ToString();
            _number.fontSize = Mathf.RoundToInt(number < 10 ? FontSize : FontSize * TwoDigitScale);
        }

        /// <summary>Breaks the ice and shows what was inside.</summary>
        public void Break(ShardEmitter shards)
        {
            foreach (var cell in _cells)
                shards.Scatter(shards.transform.InverseTransformPoint(transform.TransformPoint(cell)), _material);
            if (_body != null)
                _body.sharedMaterial = _bodyMaterial;
            if (_detail != null)
                _detail.enabled = true;
            Destroy(gameObject);
        }

        private Text CreateNumber(Font font, Vector3 position, float size)
        {
            var canvas = new GameObject("Number").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.transform.SetParent(transform, false);
            canvas.transform.localPosition = position;
            canvas.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            canvas.transform.localScale = Vector3.one * (size / FontSize);

            var number = canvas.gameObject.AddComponent<Text>();
            number.font = font;
            number.alignment = TextAnchor.MiddleCenter;
            number.horizontalOverflow = HorizontalWrapMode.Overflow;
            number.verticalOverflow = VerticalWrapMode.Overflow;
            number.color = Palette.IceNumber;
            number.raycastTarget = false;
            number.gameObject.AddComponent<TextOutline>().SetOutline(Palette.IceNumberOutline, NumberOutline);
            return number;
        }
    }
}
