// The cartoon soldier (models in Art/Models.cs), animated by code. Its sizes match the hit silhouettes of the
// rules (Geo.Silhouette), so what you see through a hole is exactly what can be hit.
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    public class AvatarView : MonoBehaviour
    {
        public const float U = Arena.U;
        const float TorsoW = .36f, TorsoH = .77f, WeaponScale = 1.25f; // native size of the torso model (Art.Torso)
        Transform torso, chest, head, armL, armR, gun, legL, legR, hips;
        readonly List<Renderer> rends = new List<Renderer>();
        readonly List<Color[]> baseCols = new List<Color[]>();
        MaterialPropertyBlock mpb;
        float crouchK, hurtShown = -1;
        public string winAnim;
        float winT;
        Color gunCol; string weaponId;

        Transform Part(MeshKit model, string name, Transform parent, Vector3 pos)
        {
            var r = model.Spawn(parent, name, pos);
            rends.Add(r);
            var cols = new Color[model.parts.Count];
            for (int i = 0; i < cols.Length; i++) cols[i] = model.parts[i].glow ? Color.clear : model.parts[i].col;
            baseCols.Add(cols);
            return r.transform;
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

        void Build(SuitDef s, Color gc)
        {
            mpb = new MaterialPropertyBlock();
            gunCol = gc;
            hips = new GameObject("Hips").transform; hips.SetParent(transform, false);
            legL = Part(Art.Leg(s), "LegL", hips, new Vector3(-.065f, 0, 0));
            legR = Part(Art.Leg(s), "LegR", hips, new Vector3(.065f, 0, 0));

            torso = new GameObject("Torso").transform; torso.SetParent(transform, false);
            chest = Part(Art.Torso(s), "Chest", torso, Vector3.zero);
            armL = Part(Art.Arm(s), "ArmL", torso, Vector3.zero);
            armR = Part(Art.Arm(s), "ArmR", torso, Vector3.zero);
            SetWeapon("falcon");

            head = Part(Art.Head(s), "Head", transform, Vector3.zero);
            Pose(0, 0, 0);
        }

        // Shows the weapon the soldier is using (falcon, hail, ram, pistol, bow).
        public void SetWeapon(string id)
        {
            if (string.IsNullOrEmpty(id) || id == weaponId) return;
            weaponId = id;
            if (gun != null)
            {
                int i = rends.IndexOf(gun.GetComponent<Renderer>());
                if (i >= 0) { rends.RemoveAt(i); baseCols.RemoveAt(i); }
                Destroy(gun.GetComponent<MeshFilter>().sharedMesh);
                Destroy(gun.gameObject);
            }
            gun = Part(Art.Weapon(id, gunCol), "Weapon_" + id, torso, Vector3.zero);
            gun.localScale = Vector3.one * WeaponScale;
            hurtShown = -1;
        }

        void OnDestroy()
        {
            foreach (var r in rends) if (r != null) { var mf = r.GetComponent<MeshFilter>(); if (mf != null) Destroy(mf.sharedMesh); }
        }

        // c: 0 standing .. 1 crouched. walk: phase of the walk cycle.
        void Pose(float c, float walk, float bob)
        {
            float headY = Mathf.Lerp(3.0f, 1.95f, c) * U;
            float tTop = Mathf.Lerp(2.64f, 1.60f, c) * U, tBot = Mathf.Lerp(1.10f, .58f, c) * U;
            float tW = Mathf.Lerp(.72f, .84f, c) * U;
            head.localPosition = new Vector3(0, headY - bob, 0);
            torso.localPosition = new Vector3(0, (tTop + tBot) / 2 - bob, 0);
            chest.localScale = new Vector3(tW / TorsoW, (tTop - tBot) / TorsoH, 1);
            chest.localRotation = Quaternion.Euler(c * 14, 0, 0); // hunch forward when crouching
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

        // Red flash when hit (glowing parts keep their colour).
        void Tint(float hurt)
        {
            for (int i = 0; i < rends.Count; i++)
                for (int m = 0; m < baseCols[i].Length; m++)
                {
                    if (baseCols[i][m].a == 0) continue;
                    var c = Color.Lerp(baseCols[i][m], new Color(1, .16f, .12f), hurt * .6f);
                    mpb.Clear();
                    mpb.SetColor("_BaseColor", c); mpb.SetColor("_Color", c);
                    rends[i].SetPropertyBlock(mpb, m);
                }
        }

        public void SetAlpha(bool visible) { foreach (var r in rends) r.enabled = visible; }
    }
}
