using UnityEngine;
using UnityEngine.UI;

namespace BlockJam
{
    /// <summary>
    /// Shows every text below this object in the rounded font that comes with iOS and macOS.
    /// The font is not part of the project because its licence does not allow sharing it.
    /// </summary>
    public sealed class RoundedFont : MonoBehaviour
    {
        private static readonly string[] Names = { "Arial Rounded MT Bold", "ArialRoundedMTBold" };

        /// <summary>The rounded font, or Unity's own where it is missing. For texts that are not part of the scene.</summary>
        public static Font Create()
        {
            var font = Font.CreateDynamicFontFromOSFont(Names, 64);
            return font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private void Awake()
        {
            var font = Create();
            foreach (var text in GetComponentsInChildren<Text>(true))
                text.font = font;
        }
    }
}
