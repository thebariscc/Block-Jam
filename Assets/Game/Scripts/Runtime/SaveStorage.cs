using BlockJam.Core;
using UnityEngine;

namespace BlockJam
{
    /// <summary>Keeps the save on the device. PlayerPrefs are the app's UserDefaults on iOS.</summary>
    public static class SaveStorage
    {
        private const string Key = "Save";

        /// <summary>Returns the last save, or a new game when there is none.</summary>
        public static SaveData Load() =>
            PlayerPrefs.HasKey(Key) ? JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(Key)) : new SaveData();

        public static void Write(SaveData save)
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(save));

            // Written at once, because iOS may end the app without asking it to save first.
            PlayerPrefs.Save();
        }
    }
}
