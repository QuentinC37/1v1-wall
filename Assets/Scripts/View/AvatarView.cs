// The soldier: the animated Quaternius character (Art/CharacterBody.cs) when its files are in the project,
// otherwise the code-made cartoon soldier (models in Art/Models.cs, pose in Art/SoldierRig.cs). Its sizes match the hit silhouettes of the
// rules (Geo.Silhouette), so what you see through a hole is exactly what can be hit.
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    public class AvatarView : MonoBehaviour
    {
        public const float U = Arena.U;
        const float WeaponScale = 1.25f;
        readonly Transform[] bones = new Transform[(int)Bone.Count];
        readonly Vector3[] bonePos = new Vector3[(int)Bone.Count], boneRot = new Vector3[(int)Bone.Count];
        Transform gun;
        readonly List<Renderer> rends = new List<Renderer>();
        readonly List<Color[]> baseCols = new List<Color[]>();
        MaterialPropertyBlock mpb;
        float crouchK, hurtShown = -1;
        public string winAnim;
        float winT;
        Color gunCol; string weaponId;
        CharacterBody body; Transform weaponHolder; // animated model (Quaternius), when its files are in the project
        float lastWalk, lastHurt; bool moving;

        Transform Part(MeshKit model, string name, Bone bone)
        {
            var r = model.Spawn(bones[(int)bone], name);
            rends.Add(r);
            var cols = new Color[model.parts.Count];
            for (int i = 0; i < cols.Length; i++) cols[i] = model.parts[i].glow ? Color.clear : model.parts[i].col;
            baseCols.Add(cols);
            return r.transform;
        }

        // model: name of an animated character in Resources/Characters (falls back to the code-made soldier).
        public static AvatarView Create(Transform parent, SuitDef s, Color gunCol, bool facingCamera, string model = null)
        {
            var root = new GameObject("Avatar").transform;
            root.SetParent(parent, false);
            var av = root.gameObject.AddComponent<AvatarView>();
            av.Build(s, gunCol, model);
            av.FacingY = facingCamera ? 180 : 0;
            root.localRotation = Quaternion.Euler(0, av.FacingY, 0);
            return av;
        }

        void Build(SuitDef s, Color gc, string model)
        {
            mpb = new MaterialPropertyBlock();
            gunCol = gc;
            if (model != null) body = CharacterBody.Create(transform, model, s);
            if (body != null)
            {
                rends.AddRange(body.rends); baseCols.AddRange(body.baseCols);
                weaponHolder = new GameObject("WeaponHolder").transform; weaponHolder.SetParent(transform, false);
                SetWeapon("falcon");
                return;
            }
            for (int i = 0; i < bones.Length; i++) bones[i] = new GameObject(((Bone)i).ToString()).transform;
            for (int i = 0; i < bones.Length; i++)
            {
                var par = SoldierRig.Parent[i];
                bones[i].SetParent(par == Bone.Count ? transform : bones[(int)par], false);
            }
            Part(Art.Pelvis(s), "Pelvis", Bone.Hips);
            Part(Art.Thigh(s), "ThighL", Bone.ThighL); Part(Art.Shin(s), "ShinL", Bone.ShinL);
            Part(Art.Thigh(s), "ThighR", Bone.ThighR); Part(Art.Shin(s), "ShinR", Bone.ShinR);
            Part(Art.Torso(s), "Torso", Bone.Torso);
            Part(Art.UpperArm(s), "ArmL", Bone.ArmL); Part(Art.Forearm(s), "ForeL", Bone.ForeL);
            Part(Art.UpperArm(s), "ArmR", Bone.ArmR); Part(Art.Forearm(s), "ForeR", Bone.ForeR);
            Part(Art.Head(s), "Head", Bone.Head);
            SetWeapon("falcon");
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
            if (body != null)
            {
                var r = Art.Weapon(id, gunCol).Spawn(weaponHolder, "Weapon_" + id);
                rends.Add(r); var cols = new Color[r.sharedMaterials.Length];
                var k = Art.Weapon(id, gunCol);
                for (int i = 0; i < cols.Length; i++) cols[i] = k.parts[i].glow ? Color.clear : k.parts[i].col;
                baseCols.Add(cols);
                gun = r.transform;
            }
            else gun = Part(Art.Weapon(id, gunCol), "Weapon_" + id, Bone.Weapon);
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
            if (body != null)
            {
                body.Update(c, moving, !string.IsNullOrEmpty(winAnim));
                weaponHolder.localPosition = body.HandPos(transform);
                return;
            }
            SoldierRig.Pose(c, walk, bob, bonePos, boneRot);
            for (int i = 0; i < bones.Length; i++)
            {
                bones[i].localPosition = bonePos[i];
                bones[i].localRotation = Quaternion.Euler(boneRot[i]);
            }
        }

        // Animated model only: shooting move, death.
        public void PlayShoot() => body?.PlayOnce("Shoot_OneHanded");
        public void SetDead(bool dead) => body?.SetDead(dead);

        public void Sync(float x, float z, bool crouch, float walk, float hurt, float dt)
        {
            moving = Mathf.Abs(walk - lastWalk) > 1e-4f; lastWalk = walk;
            if (hurt > lastHurt + .3f) body?.PlayOnce("RecieveHit");
            lastHurt = hurt;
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
