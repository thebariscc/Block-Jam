#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace BlockJam
{
    /// <summary>The kinds of taps, in the order that Haptics.swift expects.</summary>
    public enum HapticType
    {
        Light,
        Medium,
        Shatter,
        Freeze,
        Hammer,
        Vacuum
    }

    /// <summary>Taps and crackles under the finger, made by the iPhone's Taptic Engine. Silent in the Editor.</summary>
    public static class Haptics
    {
        public static void Play(HapticType type) => BlockJamPlayHaptic((int)type);

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void BlockJamPlayHaptic(int type);
#else
        private static void BlockJamPlayHaptic(int type)
        {
        }
#endif
    }
}
