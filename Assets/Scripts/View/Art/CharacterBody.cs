// Animated soldier from the Quaternius "Ultimate Animated Character Pack" (CC0), in Assets/Resources/Characters.
// The FBX files are imported as Legacy animation (Editor/CharacterImport.cs), so clips play without any
// Animator Controller. Everything that depends on how Unity imported the file (scale, facing) is measured here
// at runtime, so it works whatever the import settings.
//
// Size: 1 model unit = 0.5 m, i.e. 1 wall unit. Hit zones in Geo.Silhouette are measured on these models.
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    public class CharacterBody
    {
        public const float HeadBoneHeight = 2.118f * Arena.U; // Head bone height in the Idle pose, in metres

        public Transform root, pivot;
        Animation anim;
        Transform fistR;
        public readonly List<Renderer> rends = new List<Renderer>();
        public readonly List<Color[]> baseCols = new List<Color[]>();
        readonly Dictionary<string, AnimationState> clips = new Dictionary<string, AnimationState>();
        string baseClip, oneShot; float oneShotEnd; bool dead;

        public static CharacterBody Create(Transform parent, string model, SuitDef s)
        {
            var prefab = Resources.Load<GameObject>("Characters/" + model);
            if (prefab == null) return null;
            var b = new CharacterBody();
            b.pivot = new GameObject("Model").transform; b.pivot.SetParent(parent, false);
            b.root = Object.Instantiate(prefab, b.pivot, false).transform;
            b.anim = b.root.GetComponentInChildren<Animation>();
            if (b.anim == null) { Object.Destroy(b.pivot.gameObject); return null; }
            foreach (AnimationState st in b.anim)
            {
                string n = st.name; int i = n.LastIndexOf('|'); if (i >= 0) n = n.Substring(i + 1);
                b.clips[n] = st;
                bool loop = n == "Idle" || n == "Run" || n == "Walk" || n == "Victory";
                st.wrapMode = loop ? WrapMode.Loop : WrapMode.ClampForever;
            }
            b.fistR = Find(b.root, "Fist.R") ?? Find(b.root, "FistR");
            b.Normalize();
            b.Paint(s);
            b.Base("Idle");
            return b;
        }

        static Transform Find(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform c in t) { var r = Find(c, name); if (r != null) return r; }
            return null;
        }

        // Scale so the head bone sits at the right height, and turn the model to face +Z (its shooting hand forward).
        void Normalize()
        {
            var head = Find(root, "Head");
            if (clips.TryGetValue("Idle", out var idle)) SampleAt(idle, 0);
            if (head != null)
            {
                float h = pivot.InverseTransformPoint(head.position).y;
                if (h > .001f) root.localScale *= HeadBoneHeight / h;
            }
            if (fistR != null && clips.TryGetValue("Shoot_OneHanded", out var shoot))
            {
                SampleAt(shoot, shoot.length * .4f);
                if (pivot.InverseTransformPoint(fistR.position).z < 0) root.localRotation = Quaternion.Euler(0, 180, 0) * root.localRotation;
            }
            anim.Stop();
        }

        void SampleAt(AnimationState st, float t)
        {
            st.enabled = true; st.weight = 1; st.time = t;
            anim.Sample();
            st.enabled = false;
        }

        // Recolour the pack's materials with the outfit colours (by material name).
        void Paint(SuitDef s)
        {
            foreach (var r in root.GetComponentsInChildren<Renderer>())
            {
                var mats = r.sharedMaterials; var cols = new Color[mats.Length];
                for (int i = 0; i < mats.Length; i++)
                {
                    string n = mats[i] != null ? mats[i].name : "";
                    Color c; bool glow = false;
                    if (n.StartsWith("Skin")) c = s.skin;
                    else if (n.StartsWith("Main")) c = s.suit;
                    else if (n.StartsWith("Helmet") || n.StartsWith("Hair")) c = s.helmet;
                    else if (n.StartsWith("Face")) { c = s.glow ? s.visor : Art.Cream; glow = s.glow; }
                    else if (n.StartsWith("Black")) c = Art.Ink;
                    else c = s.dark; // Grey, DarkGreen and the rest
                    mats[i] = glow ? Mats.Unlit(c) : Mats.Lit(c);
                    cols[i] = glow ? Color.clear : c;
                }
                r.sharedMaterials = mats;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                if (r is SkinnedMeshRenderer sk) sk.updateWhenOffscreen = true;
                rends.Add(r); baseCols.Add(cols);
            }
        }

        void Base(string clip)
        {
            if (baseClip == clip || !clips.ContainsKey(clip)) return;
            baseClip = clip;
            if (oneShot == null) anim.CrossFade(Clip(clip), .18f);
        }

        string Clip(string n) => clips[n].name;

        public void PlayOnce(string n)
        {
            if (dead || !clips.TryGetValue(n, out var st)) return;
            oneShot = n; oneShotEnd = Time.time + st.length * .9f;
            st.speed = 1; st.time = 0;
            anim.CrossFade(st.name, .06f);
        }

        public void SetDead(bool d)
        {
            if (d == dead) return;
            dead = d;
            if (d && clips.TryGetValue("Death", out var st)) { oneShot = null; anim.CrossFade(st.name, .1f); }
            else if (!d) { baseClip = null; }
        }

        // Called every frame after the rules moved the soldier.
        // crouchK: 0 standing .. 1 crouched.
        public void Update(float crouchK, bool moving, bool victory)
        {
            // Bent down, the head goes far forward: step back so it stays behind the wall.
            pivot.localPosition = new Vector3(0, 0, -.45f * crouchK);
            if (dead) return;
            bool crouch = crouchK > .5f;
            if (oneShot != null && Time.time >= oneShotEnd) { oneShot = null; var b = baseClip; baseClip = null; Base(b ?? "Idle"); }
            string want = victory ? "Victory" : crouch ? "PickUp" : moving ? "Run" : "Idle";
            Base(want);
            // Crouch = the pick-up move held at its lowest point (head centre 0.92 m instead of 1.31 m).
            if (baseClip == "PickUp" && clips.TryGetValue("PickUp", out var p)) { p.speed = 0; p.time = p.length * .5f; }
        }

        // Where the weapon goes: the right fist, in the avatar's space.
        public Vector3 HandPos(Transform avatar) => fistR != null ? avatar.InverseTransformPoint(fistR.position) : new Vector3(.2f, .9f, .2f);

        public void Destroy() { if (pivot != null) Object.Destroy(pivot.gameObject); }
    }
}
