using System.Collections.Generic;
using UnityEngine;

namespace BoxPusher
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class DemoAudio : MonoBehaviour
    {
        private static DemoAudio current;
        private readonly Dictionary<string, AudioClip> effects = new();
        private AudioSource output;

        private void Awake()
        {
            current = this;
            output = GetComponent<AudioSource>();
            output.playOnAwake = false;
            output.loop = true;
            output.volume = 0.34f;
            output.clip = Resources.Load<AudioClip>("Audio/FoundryLoop");
            if (output.clip)
                output.Play();
        }

        private void OnDestroy()
        {
            if (current == this)
                current = null;
        }

        public static void Play(string name)
        {
            if (!current)
                return;

            if (!current.effects.TryGetValue(name, out AudioClip clip))
            {
                clip = Resources.Load<AudioClip>("Audio/" + name);
                current.effects[name] = clip;
            }

            if (clip)
                current.output.PlayOneShot(clip, 0.9f);
        }
    }
}
