using UnityEngine;

namespace BlockJam
{
    /// <summary>Plays the background music in an endless loop, quietly enough to leave room for the sounds.</summary>
    public sealed class Music : MonoBehaviour
    {
        // Inside a Resources folder.
        private const string ClipPath = "Music/Background";

        private const float Volume = 0.4f;
        private const float FadeInDuration = 3f;

        private AudioSource _source;

        private void Awake()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.clip = Resources.Load<AudioClip>(ClipPath);
            _source.loop = true;
            _source.volume = 0f;
            _source.Play();
        }

        private void Update()
        {
            _source.volume = Mathf.MoveTowards(_source.volume, Volume, Volume / FadeInDuration * Time.unscaledDeltaTime);
            enabled = _source.volume < Volume;
        }
    }
}
