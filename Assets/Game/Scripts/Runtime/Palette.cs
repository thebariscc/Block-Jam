using BlockJam.Core;
using UnityEngine;

namespace BlockJam
{
    /// <summary>The colours of everything on the board.</summary>
    public static class Palette
    {
        public static readonly Color Ground = new Color32(134, 156, 214, 255);
        public static readonly Color Tile = new Color32(112, 129, 168, 255);
        public static readonly Color Wall = new Color32(62, 72, 116, 255);
        public static readonly Color WallGap = new Color32(34, 40, 72, 255);
        public static readonly Color HeldOutline = new Color32(255, 249, 219, 255);
        public static readonly Color Ice = new Color32(122, 200, 250, 255);
        public static readonly Color IceNumber = new Color32(196, 246, 255, 255);
        public static readonly Color IceNumberOutline = new Color32(24, 58, 122, 255);

        public static Color Of(BlockColor color)
        {
            switch (color)
            {
                case BlockColor.Red: return new Color32(240, 34, 58, 255);
                case BlockColor.Blue: return new Color32(18, 126, 255, 255);
                case BlockColor.Green: return new Color32(56, 196, 38, 255);
                case BlockColor.Yellow: return new Color32(255, 200, 16, 255);
                case BlockColor.Purple: return new Color32(168, 62, 240, 255);
                default: return new Color32(255, 122, 14, 255);
            }
        }

        public static Color Lighter(Color color) => Color.Lerp(color, Color.white, 0.75f);
    }
}
