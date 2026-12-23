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

        private void Awake()
        {
            var font = Font.CreateDynamicFontFromOSFont(Names, 64);
            if (font == null)
                return;
            foreach (var text in GetComponentsInChildren<Text>(true))
                text.font = font;
        }
    }
}
