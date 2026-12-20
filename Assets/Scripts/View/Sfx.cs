// Game sounds. Each sound is synthesised at startup (layered transients, bodies, tails and a small reverb, in the
// punchy cartoon style of the art direction), so the game needs no audio file.
// To use a recorded sound instead, drop a clip named after its id in Assets/Resources/Audio/ (for example
// Audio/shot_falcon.wav): it replaces the synthesised one. See Docs/DIRECTION_ARTISTIQUE.md.
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    public class Sfx : MonoBehaviour
    {
        const int Rate = 44100;
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        AudioSource src;
        System.Random rng;

        static readonly Dictionary<string, string> Alias = new Dictionary<string, string>
        {
            ["shot"] = "shot_falcon", ["pellet"] = "shot_hail",
        };

        void Awake()
        {
            src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            rng = new System.Random(1337);
            // Weapons: crack (transient), body (filtered noise), thump (falling sine), tail (dark noise + reverb).
            Add("shot_falcon", Gun(.9f, 5200, 1400, .09f, 110, .5f, .55f));
            Add("shot_pistol", Gun(.6f, 6000, 2200, .05f, 160, .25f, .3f));
            Add("shot_hail", Gun(1f, 3800, 900, .16f, 75, .8f, .7f));
            Add("shot_ram", Rocket());
            Add("shot_bow", Bow());
            Add("boom", Boom());
            Add("hit", Hit());
            Add("impact", Impact());
            Add("tick", Tick());
            Add("pickup", Coin());
            Add("heal", Heal());
            Add("sonar", Sonar());
        }

        void Add(string id, float[] d)
        {
            var custom = Resources.Load<AudioClip>("Audio/" + id);
            if (custom != null) { clips[id] = custom; return; }
            Normalize(d, .9f);
            var c = AudioClip.Create(id, d.Length, 1, Rate, false);
            c.SetData(d, 0);
            clips[id] = c;
        }

        public void Play(string id, float vol = 1)
        {
            if (Alias.TryGetValue(id, out var a)) id = a;
            if (clips.TryGetValue(id, out var c)) src.PlayOneShot(c, vol);
        }

        // ---------------- Building blocks ----------------
        float Noise() => (float)(rng.NextDouble() * 2 - 1);
        static float[] Buf(float seconds) => new float[Mathf.CeilToInt(seconds * Rate)];
        static float Coef(float cutoff) { float rc = 1f / (2 * Mathf.PI * cutoff), dt = 1f / Rate; return dt / (rc + dt); }

        // Noise through a band (low-pass minus a lower low-pass), with an exponential decay.
        void NoiseBand(float[] d, float start, float dur, float lo, float hi, float vol, float decay, float hiEnd = -1)
        {
            int s0 = (int)(start * Rate), n = (int)(dur * Rate);
            float a = 0, b = 0;
            for (int i = 0; i < n && s0 + i < d.Length; i++)
            {
                float t = i / (float)n;
                float h = hiEnd > 0 ? Mathf.Lerp(hi, hiEnd, t) : hi;
                float w = Noise();
                a += Coef(h) * (w - a); b += Coef(lo) * (w - b);
                d[s0 + i] += (a - b) * vol * Mathf.Exp(-decay * t);
            }
        }

        // Sine sweeping from f0 to f1 (exponential), with an attack and an exponential decay.
        static void Tone(float[] d, float start, float dur, float f0, float f1, float vol, float decay, float attack = .002f, float square = 0)
        {
            int s0 = (int)(start * Rate), n = (int)(dur * Rate);
            float ph = 0;
            for (int i = 0; i < n && s0 + i < d.Length; i++)
            {
                float t = i / (float)n, f = f0 * Mathf.Pow(f1 / f0, t);
                ph += 2 * Mathf.PI * f / Rate;
                float s = Mathf.Sin(ph);
                if (square > 0) s = Mathf.Lerp(s, Mathf.Sign(s) * .7f, square);
                float env = Mathf.Min(1, i / (attack * Rate + 1)) * Mathf.Exp(-decay * t);
                d[s0 + i] += s * vol * env;
            }
        }

        // Small Schroeder reverb (4 combs + 2 all-pass), mixed in.
        static void Reverb(float[] d, float mix, float size = 1)
        {
            int[] combs = { (int)(1116 * size), (int)(1188 * size), (int)(1277 * size), (int)(1356 * size) };
            var wet = new float[d.Length];
            foreach (int len in combs)
            {
                var buf = new float[len]; int p = 0; float lp = 0;
                for (int i = 0; i < d.Length; i++)
                {
                    float y = buf[p];
                    lp = y * .7f + lp * .3f;
                    buf[p] = d[i] + lp * .78f;
                    p = (p + 1) % len;
                    wet[i] += y * .25f;
                }
            }
            foreach (int len in new[] { 556, 441 })
            {
                var buf = new float[len]; int p = 0;
                for (int i = 0; i < d.Length; i++)
                {
                    float bo = buf[p], x = wet[i];
                    float y = -x + bo; buf[p] = x + bo * .5f; p = (p + 1) % len;
                    wet[i] = y;
                }
            }
            for (int i = 0; i < d.Length; i++) d[i] += wet[i] * mix;
        }

        static void Normalize(float[] d, float peak)
        {
            float m = 1e-6f; foreach (var x in d) m = Mathf.Max(m, Mathf.Abs(x));
            float k = peak / m;
            int fade = Mathf.Min(d.Length, Rate / 50);
            for (int i = 0; i < d.Length; i++)
            {
                float f = i > d.Length - fade ? (d.Length - i) / (float)fade : 1;
                d[i] = (float)System.Math.Tanh(d[i] * k * 1.2f) * f; // soft clip: punchy, never harsh
            }
        }

        // ---------------- Sounds ----------------
        float[] Gun(float len, float crackHi, float bodyHi, float bodyDur, float thumpHz, float tail, float verb)
        {
            var d = Buf(len);
            NoiseBand(d, 0, .006f, 2500, 12000, 1.4f, 2);                       // crack
            NoiseBand(d, 0, bodyDur, 300, crackHi, 1f, 6, bodyHi);                 // body
            Tone(d, 0, .18f, thumpHz * 1.8f, thumpHz * .5f, .9f, 7, .001f);        // thump
            NoiseBand(d, .01f, len * .8f, 80, 900, tail * .35f, 5);                // tail
            Reverb(d, verb, 1.1f);
            return d;
        }

        float[] Rocket()
        {
            var d = Buf(1.1f);
            Tone(d, 0, .25f, 140, 45, 1f, 6, .001f);                               // launch thump
            NoiseBand(d, 0, .012f, 2000, 9000, 1f, 2);
            NoiseBand(d, .02f, .9f, 400, 1200, .9f, 3, 5000);                       // rising whoosh
            Reverb(d, .4f, 1.2f);
            return d;
        }

        float[] Bow()
        {
            var d = Buf(.6f);
            // plucked string (Karplus-Strong) + air
            int p = Rate / 190; var ring = new float[p];
            for (int i = 0; i < p; i++) ring[i] = Noise();
            int n = (int)(.35f * Rate);
            for (int i = 0; i < n; i++)
            {
                int k = i % p, k2 = (i + 1) % p;
                float y = ring[k];
                ring[k] = (ring[k] + ring[k2]) * .5f * .995f;
                d[i] += y * .7f * Mathf.Exp(-6f * i / n);
            }
            NoiseBand(d, .01f, .3f, 1200, 6000, .5f, 5, 2500);
            Tone(d, 0, .05f, 400, 120, .5f, 8);
            Reverb(d, .25f);
            return d;
        }

        float[] Boom()
        {
            var d = Buf(1.8f);
            NoiseBand(d, 0, .02f, 500, 8000, 1.2f, 3);                             // blast front
            Tone(d, 0, .9f, 70, 32, 1.2f, 4, .003f);                               // sub
            NoiseBand(d, 0, 1.5f, 30, 600, 1.4f, 4, 120);                          // rumble
            for (int i = 0; i < 14; i++)                                           // debris crackle
                NoiseBand(d, .08f + (float)rng.NextDouble() * .6f, .03f, 1500, 6000, .35f, 8);
            Reverb(d, .5f, 1.3f);
            return d;
        }

        float[] Hit()
        {
            var d = Buf(.45f);
            Tone(d, 0, .16f, 260, 90, 1f, 6, .001f);                               // cartoon thwack
            NoiseBand(d, 0, .05f, 200, 3000, .8f, 6);
            Tone(d, .005f, .35f, 1450, 1400, .18f, 7, .001f, .3f);                 // armour ping
            Reverb(d, .2f);
            return d;
        }

        float[] Impact()
        {
            var d = Buf(.3f);
            NoiseBand(d, 0, .08f, 800, 7000, 1f, 9);                               // chip
            Tone(d, 0, .06f, 300, 150, .4f, 9);
            for (int i = 0; i < 5; i++) NoiseBand(d, .03f + i * .025f, .015f, 2000, 8000, .25f, 6); // pebbles
            return d;
        }

        float[] Tick()
        {
            var d = Buf(.08f);
            Tone(d, 0, .07f, 1900, 1800, .7f, 12, .0005f);
            Tone(d, 0, .05f, 2850, 2800, .35f, 14, .0005f);
            return d;
        }

        float[] Coin()
        {
            var d = Buf(.45f);
            Tone(d, 0, .08f, 988, 988, .5f, 2, .001f, .5f);
            Tone(d, .07f, .35f, 1319, 1319, .5f, 5, .001f, .5f);
            Reverb(d, .2f, .8f);
            return d;
        }

        float[] Heal()
        {
            var d = Buf(.9f);
            float[] notes = { 523, 659, 784, 1047 };
            for (int i = 0; i < notes.Length; i++) Tone(d, i * .07f, .5f, notes[i], notes[i] * 1.01f, .35f, 5, .004f, .15f);
            NoiseBand(d, 0, .6f, 4000, 11000, .12f, 3);                            // sparkle
            Reverb(d, .35f, .9f);
            return d;
        }

        float[] Sonar()
        {
            var d = Buf(1.3f);
            for (int i = 0; i < 4; i++) Tone(d, i * .22f, .4f, 1250, 1180, .6f * Mathf.Pow(.45f, i), 6, .003f);
            Reverb(d, .3f, 1.2f);
            return d;
        }
    }
}
