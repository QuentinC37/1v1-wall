// A low-poly soldier built from primitives. Its sizes match the hit silhouettes of the rules (Geo.Silhouette),
// so what you see through a hole is exactly what can be hit.
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    public class AvatarView : MonoBehaviour
    {
        public const float U = Arena.U;
        Transform torso, chest, head, helmet, visor, armL, armR, gun, legL, legR, hips;
        readonly List<Renderer> rends = new List<Renderer>();
        readonly List<Color> baseCols = new List<Color>();
        MaterialPropertyBlock mpb;
        float crouchK, hurtShown = -1;
        public string winAnim;
        float winT;

        static Transform Part(PrimitiveType t, Transform parent, Color c, Vector3 pos, Vector3 scale, AvatarView owner)
        {
            var go = GameObject.CreatePrimitive(t);
            var col = go.GetComponent<Collider>(); if (col != null) Destroy(col);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos; go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>(); r.sharedMaterial = Mats.Lit(c);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            owner.rends.Add(r); owner.baseCols.Add(c);
            return go.transform;
        }

        public static AvatarView Create(Transform parent, SuitDef s, Color gunCol, bool facingCamera)
        {
            var root = new GameObject("Avatar").transform;
            root.SetParent(parent, false);
            var av = root.gameObject.AddComponent<AvatarView>();
            av.Build(s, gunCol);
            av.FacingY = facingCamera ? 180 : 0;
            root.localRotation = Quaternion.Euler(0, av.FacingY, 0);
            return av;
        }

        void Build(SuitDef s, Color gunCol)
        {
            mpb = new MaterialPropertyBlock();
            hips = new GameObject("Hips").transform; hips.SetParent(transform, false);
            legL = new GameObject("LegL").transform; legL.SetParent(hips, false); legL.localPosition = new Vector3(-.065f, 0, 0);
            legR = new GameObject("LegR").transform; legR.SetParent(hips, false); legR.localPosition = new Vector3(.065f, 0, 0);
            Part(PrimitiveType.Cube, legL, s.pants, new Vector3(0, -.29f, 0), new Vector3(.11f, .58f, .13f), this);
            Part(PrimitiveType.Cube, legL, Pal.C("#16181f"), new Vector3(0, -.57f, .03f), new Vector3(.13f, .07f, .2f), this);
            Part(PrimitiveType.Cube, legR, s.pants, new Vector3(0, -.29f, 0), new Vector3(.11f, .58f, .13f), this);
            Part(PrimitiveType.Cube, legR, Pal.C("#16181f"), new Vector3(0, -.57f, .03f), new Vector3(.13f, .07f, .2f), this);

            torso = new GameObject("Torso").transform; torso.SetParent(transform, false);
            chest = Part(PrimitiveType.Cube, torso, s.suit, Vector3.zero, Vector3.one, this);
            // vest plate on the back (seen from the camera) and chest plate on the front
            Part(PrimitiveType.Cube, chest, s.dark, new Vector3(0, .1f, .52f), new Vector3(.8f, .45f, .08f), this);
            Part(PrimitiveType.Cube, chest, s.dark, new Vector3(0, .05f, -.52f), new Vector3(.75f, .7f, .08f), this);
            Part(PrimitiveType.Cube, chest, Pal.C("#20232c"), new Vector3(0, -.46f, 0), new Vector3(1.02f, .1f, 1.02f), this);

            armL = new GameObject("ArmL").transform; armL.SetParent(torso, false);
            armR = new GameObject("ArmR").transform; armR.SetParent(torso, false);
            Part(PrimitiveType.Cube, armL, s.suit, new Vector3(0, -.12f, .06f), new Vector3(.085f, .26f, .09f), this);
            Part(PrimitiveType.Sphere, armL, s.skin, new Vector3(0, -.25f, .12f), Vector3.one * .07f, this);
            Part(PrimitiveType.Cube, armR, s.suit, new Vector3(0, -.12f, .06f), new Vector3(.085f, .26f, .09f), this);
            Part(PrimitiveType.Sphere, armR, s.skin, new Vector3(0, -.25f, .12f), Vector3.one * .07f, this);
            gun = Part(PrimitiveType.Cube, torso, gunCol, new Vector3(.05f, -.1f, .2f), new Vector3(.05f, .06f, .5f), this);

            head = new GameObject("Head").transform; head.SetParent(transform, false);
            Part(PrimitiveType.Sphere, head, s.skin, Vector3.zero, Vector3.one * (.32f * U * 2 * .92f), this);
            helmet = Part(PrimitiveType.Sphere, head, s.helmet, new Vector3(0, .035f, -.005f), new Vector3(.32f, .26f, .33f), this);
            visor = Part(PrimitiveType.Cube, head, s.visor, new Vector3(0, .005f, .135f), new Vector3(.22f, .06f, .06f), this);
            if (s.glow) visor.GetComponent<Renderer>().sharedMaterial = Mats.Unlit(s.visor);
            Pose(0, 0, 0);
        }

        // c: 0 standing .. 1 crouched. walk: phase of the walk cycle.
        void Pose(float c, float walk, float bob)
        {
            float headY = Mathf.Lerp(3.0f, 1.95f, c) * U;
            float tTop = Mathf.Lerp(2.64f, 1.60f, c) * U, tBot = Mathf.Lerp(1.10f, .58f, c) * U;
            float tW = Mathf.Lerp(.72f, .84f, c) * U;
            head.localPosition = new Vector3(0, headY - bob, 0);
            torso.localPosition = new Vector3(0, (tTop + tBot) / 2 - bob, 0);
            chest.localScale = new Vector3(tW, tTop - tBot, .22f);
            float armY = (tTop - tBot) / 2 - .02f;
            armL.localPosition = new Vector3(-tW / 2 - .04f, armY, 0); armR.localPosition = new Vector3(tW / 2 + .04f, armY, 0);
            armL.localRotation = Quaternion.Euler(-55, 0, 0); armR.localRotation = Quaternion.Euler(-40, 0, 0);
            gun.localPosition = new Vector3(.04f, armY - .2f, .22f);
            hips.localPosition = new Vector3(0, Mathf.Lerp(.58f, .3f, c) - bob, 0);
            float sw = Mathf.Sin(walk) * 25 * (1 - c);
            legL.localRotation = Quaternion.Euler(sw - 70 * c, 0, 0);
            legR.localRotation = Quaternion.Euler(-sw - 20 * c, 0, 0);
            legL.localScale = legR.localScale = new Vector3(1, Mathf.Lerp(1, .6f, c), 1);
        }

        public void Sync(float x, float z, bool crouch, float walk, float hurt, float dt)
        {
            crouchK = Mathf.MoveTowards(crouchK, crouch ? 1 : 0, dt * 7);
            float bob = Mathf.Abs(Mathf.Cos(walk)) * .015f * (1 - crouchK);
            float wy = 0, ry = 0, rz = 0;
            if (!string.IsNullOrEmpty(winAnim))
            {
                winT += dt;
                if (winAnim == "win_jump") wy = Mathf.Abs(Mathf.Sin(winT * 5)) * .35f;
                else if (winAnim == "win_dance") { rz = Mathf.Sin(winT * 8) * 12; ry = Mathf.Sin(winT * 4) * 35; }
                else if (winAnim == "win_spin") ry = winT * 540;
            }
            else winT = 0;
            transform.localPosition = Arena.Wall(x, GameData.WH, z) + new Vector3(0, wy, 0);
            transform.localRotation = Quaternion.Euler(0, FacingY + ry, rz);
            Pose(crouchK, walk, bob);
            if (Mathf.Abs(hurt - hurtShown) > .02f) { hurtShown = hurt; Tint(hurt); }
        }

        public float FacingY;

        void Tint(float hurt)
        {
            for (int i = 0; i < rends.Count; i++)
            {
                var c = Color.Lerp(baseCols[i], new Color(1, .16f, .12f), hurt * .6f);
                rends[i].GetPropertyBlock(mpb);
                mpb.SetColor("_BaseColor", c); mpb.SetColor("_Color", c);
                rends[i].SetPropertyBlock(mpb);
            }
        }

        public void SetAlpha(bool visible) { foreach (var r in rends) r.enabled = visible; }
    }
}
