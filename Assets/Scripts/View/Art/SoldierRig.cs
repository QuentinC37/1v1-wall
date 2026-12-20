// Pose of the soldier, bone by bone (plain C#, shared by AvatarView and the preview exporter).
// Lengths match Art.Torso / Thigh / Shin / UpperArm / Forearm. Head heights match Geo.Silhouette:
// head centre 1.50 m standing, 1.025 m crouched.
using UnityEngine;

namespace Wall1v1
{
    public enum Bone { Hips, ThighL, ShinL, ThighR, ShinR, Torso, ArmL, ForeL, ArmR, ForeR, Weapon, Head, Count }

    public static class SoldierRig
    {
        public static readonly Bone[] Parent =
        {
            Bone.Count, Bone.Hips, Bone.ThighL, Bone.Hips, Bone.ThighR, Bone.Count,
            Bone.Torso, Bone.ArmL, Bone.Torso, Bone.ArmR, Bone.Torso, Bone.Count,
        };

        public const float HeadStand = 1.50f, HeadCrouch = 1.025f;

        static float L(float a, float b, float t) => a + (b - a) * t;

        // c: 0 standing .. 1 crouched (one knee down). walk: phase of the walk cycle. Fills local positions/angles.
        public static void Pose(float c, float walk, float bob, Vector3[] pos, Vector3[] rot)
        {
            float sw = Mathf.Sin(walk) * 24 * (1 - c);
            float hipsY = L(.84f, .46f, c) - bob;
            pos[(int)Bone.Hips] = new Vector3(0, hipsY, 0); rot[(int)Bone.Hips] = Vector3.zero;

            // legs: left foot forward, right knee on the ground when crouched
            pos[(int)Bone.ThighL] = new Vector3(-.09f, 0, 0);
            rot[(int)Bone.ThighL] = new Vector3(L(0, -80, c) + sw, 0, L(0, -6, c));
            pos[(int)Bone.ShinL] = new Vector3(0, -.4f, 0);
            rot[(int)Bone.ShinL] = new Vector3(L(Mathf.Max(0, sw) * .9f, 105, c), 0, 0);
            pos[(int)Bone.ThighR] = new Vector3(.09f, 0, 0);
            rot[(int)Bone.ThighR] = new Vector3(L(0, -8, c) - sw, 0, L(0, 6, c));
            pos[(int)Bone.ShinR] = new Vector3(0, -.4f, 0);
            rot[(int)Bone.ShinR] = new Vector3(L(Mathf.Max(0, -sw) * .9f, 98, c), 0, 0);

            // torso leans forward when crouched, so that the head lands on the crouched head height
            float lean = L(0, 30, c);
            pos[(int)Bone.Torso] = new Vector3(0, hipsY + .05f, 0);
            rot[(int)Bone.Torso] = new Vector3(lean, 0, 0);

            // arms hold the weapon in front of the chest; the weapon stays level whatever the lean
            pos[(int)Bone.ArmR] = new Vector3(.215f, .41f, 0);
            rot[(int)Bone.ArmR] = new Vector3(-22, -12, 8);
            pos[(int)Bone.ForeR] = new Vector3(0, -.27f, 0);
            rot[(int)Bone.ForeR] = new Vector3(-72, 0, 0);
            pos[(int)Bone.ArmL] = new Vector3(-.215f, .41f, 0);
            rot[(int)Bone.ArmL] = new Vector3(-42, 28, -6);
            pos[(int)Bone.ForeL] = new Vector3(0, -.27f, 0);
            rot[(int)Bone.ForeL] = new Vector3(-58, 0, 0);
            pos[(int)Bone.Weapon] = new Vector3(.07f, .2f, .3f);
            rot[(int)Bone.Weapon] = new Vector3(-lean, 0, 0);

            float headY = L(HeadStand, HeadCrouch, c) - bob;
            pos[(int)Bone.Head] = new Vector3(0, headY, L(.0f, .27f, c));
            rot[(int)Bone.Head] = new Vector3(L(0, -8, c), 0, 0);
        }
    }
}
