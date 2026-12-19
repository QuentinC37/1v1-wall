// Synthesised sounds (no audio files), like the prototype. Replace with real sounds later.
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    public class Sfx : MonoBehaviour
    {
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        AudioSource src;

        void Awake()
        {
            src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            Make("shot", .28f, 2600, .9f, false);
            Make("pellet", .22f, 1700, .8f, false);
            Make("boom", .9f, 450, 1.2f, false);
            Make("hit", .25f, 300, .9f, false);
            Make("tick", .03f, 3000, .25f, true);
            Make("impact", .06f, 1500, .25f, true);
            MakeTone("heal", .6f, 1300, 500, .18f);
            MakeTone("pickup", .12f, 900, 1500, .2f);
            MakeTone("sonar", .6f, 1300, 500, .18f);
        }

        // Filtered noise burst with an exponential decay.
        void Make(string id, float dur, float cutoff, float vol, bool highpass)
        {
            int rate = 44100, n = Mathf.CeilToInt(dur * rate);
            var d = new float[n];
            var rng = new System.Random(id.GetHashCode());
            float rc = 1f / (2 * Mathf.PI * cutoff), dt = 1f / rate, alpha = dt / (rc + dt);
            float low = 0, lowVol = vol * (highpass ? 1 : 1.2f);
            for (int i = 0; i < n; i++)
            {
                float w = (float)(rng.NextDouble() * 2 - 1);
                low += alpha * (w - low);
                float s = highpass ? w - low : low;
                float env = Mathf.Exp(-5f * i / n);
                d[i] = Mathf.Clamp(s * env * lowVol, -1, 1);
            }
            var c = AudioClip.Create(id, n, 1, rate, false); c.SetData(d, 0); clips[id] = c;
        }

        void MakeTone(string id, float dur, float f0, float f1, float vol)
        {
            int rate = 44100, n = Mathf.CeilToInt(dur * rate);
            var d = new float[n]; float ph = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n, f = f0 * Mathf.Pow(f1 / f0, t);
                ph += 2 * Mathf.PI * f / rate;
                d[i] = Mathf.Sin(ph) * vol * Mathf.Exp(-4 * t);
            }
            var c = AudioClip.Create(id, n, 1, rate, false); c.SetData(d, 0); clips[id] = c;
        }

        public void Play(string id, float vol = 1)
        {
            if (clips.TryGetValue(id, out var c)) src.PlayOneShot(c, vol);
        }
    }
}
