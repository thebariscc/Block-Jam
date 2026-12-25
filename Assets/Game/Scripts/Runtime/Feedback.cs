using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlockJam
{
    /// <summary>The moments a player hears and feels. Each one has a sound of the same name.</summary>
    public enum FeedbackType
    {
        Button,
        Pick,
        Place,
        Exit,
        Ice,
        SelectBooster,
        Freeze,
        Rocket,
        Hammer,
        Vacuum,
        Buy,
        Unlock,
        Win,
        Lose
    }

    /// <summary>Answers what happens in the game with a sound and a tap under the finger.</summary>
    public sealed class Feedback : MonoBehaviour
    {
        // Inside a Resources folder.
        private const string SoundFolder = "Sounds/";

        private readonly Dictionary<FeedbackType, AudioClip> _sounds = new Dictionary<FeedbackType, AudioClip>();
        private AudioSource _source;

        public void Play(FeedbackType type)
        {
            _source.PlayOneShot(_sounds[type]);
            var haptic = GetHaptic(type);
            if (haptic.HasValue)
                Haptics.Play(haptic.Value);
        }

        private void Awake()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;

            // Loaded in advance, because a sound that comes late feels wrong.
            foreach (FeedbackType type in Enum.GetValues(typeof(FeedbackType)))
                _sounds[type] = Resources.Load<AudioClip>(SoundFolder + type);
        }

        private static HapticType? GetHaptic(FeedbackType type)
        {
            switch (type)
            {
                case FeedbackType.Pick:
                case FeedbackType.SelectBooster: return HapticType.Light;
                case FeedbackType.Place: return HapticType.Medium;
                case FeedbackType.Exit:
                case FeedbackType.Rocket: return HapticType.Shatter;
                case FeedbackType.Freeze: return HapticType.Freeze;
                case FeedbackType.Hammer: return HapticType.Hammer;
                case FeedbackType.Vacuum: return HapticType.Vacuum;
                default: return null;
            }
        }
    }
}
