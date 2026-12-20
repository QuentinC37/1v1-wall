// All the 3D models of 1V1 WALL, in the "Béton pop" style (see Docs/DIRECTION_ARTISTIQUE.md):
// stylised cartoon, rounded chunky shapes, smooth shading, saturated colours, a few strong colours per
// object, and the signature safety orange (Art.Accent) on every weapon and gadget.
// Units: metres. Front of a soldier or a weapon = +Z.
using UnityEngine;

namespace Wall1v1
{
    public static class Art
    {
        public static readonly Color Ink = MeshKit.Hex("#1d2027"), Ink2 = MeshKit.Hex("#2c313b"), Sole = MeshKit.Hex("#111216"),
            Accent = MeshKit.Hex("#ff8a1f"), Cream = MeshKit.Hex("#f3ecdf"), Steel = MeshKit.Hex("#8f98a6"),
            Wood = MeshKit.Hex("#b07a43"), WoodDark = MeshKit.Hex("#7d532b"), Concrete = MeshKit.Hex("#b9b3a8"), Hazard = MeshKit.Hex("#ffc21a");

        public static Color Shade(Color c, float k) => new Color(c.r * k, c.g * k, c.b * k, 1);
        public static Color Mix(Color a, Color b, float t) => new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, 1);
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // ---------------- Soldier ----------------
        // Cartoon proportions: big head, big hands and boots, rounded body. The head and body still match the
        // hit silhouette of the rules (head radius 0.16 m, body 0.36 m wide).

        // Torso, centred, standing size 0.36 x 0.77 x 0.22 (the rig scales it when crouching).
        public static MeshKit Torso(SuitDef s)
        {
            var k = new MeshKit();
            k.Cyl(s.suit, V(0, -.02f, 0), .155f, .18f, .62f, default, 16, false, true, true, .62f);
            k.Sphere(s.suit, V(0, .29f, 0), V(.18f, .085f, .112f));                          // rounded shoulders
            k.Box(s.dark, V(0, .07f, .085f), V(.3f, .42f, .07f), default, .03f);            // chest plate
            k.Box(s.dark, V(0, .09f, -.085f), V(.3f, .44f, .07f), default, .03f);           // back plate
            for (int i = -1; i <= 1; i++)                                                    // pouches
                k.Box(Shade(s.dark, .75f), V(i * .095f, -.11f, .128f), V(.082f, .09f, .05f), default, .02f);
            k.Box(Accent, V(.085f, .2f, .122f), V(.075f, .025f, .012f), default, .006f);    // name tag stripe
            k.Cyl(Ink, V(0, -.335f, 0), .172f, .172f, .08f, default, 16, false, true, true, .66f); // belt
            k.Box(Accent, V(0, -.335f, .115f), V(.07f, .05f, .02f), default, .012f);        // buckle
            k.Sphere(s.dark, V(-.165f, .29f, 0), V(.075f, .06f, .1f), V(0, 0, 25), 12, 8, true); // shoulder pads
            k.Sphere(s.dark, V(.165f, .29f, 0), V(.075f, .06f, .1f), V(0, 0, -25), 12, 8, true);
            k.Sphere(s.visor, V(-.2f, .25f, 0), V(.008f, .03f, .03f), default, 8, 6, false, s.glow); // team patch
            // backpack with a rolled mat and a short radio antenna
            k.Box(Shade(s.pants, 1.25f), V(0, .06f, -.165f), V(.26f, .32f, .11f), default, .05f);
            k.Box(Shade(s.pants, .95f), V(0, -.04f, -.225f), V(.19f, .11f, .04f), default, .015f);
            k.Cyl(s.helmet, V(0, .255f, -.16f), .055f, .055f, .25f, V(0, 0, 90));
            k.Box(Ink, V(.09f, .27f, -.2f), V(.014f, .16f, .014f));
            k.Sphere(Accent, V(.09f, .355f, -.2f), V(.018f, .018f, .018f), default, 8, 6);
            return k;
        }

        // Head + helmet, centred on the head (hit radius 0.16 m). A real cartoon face: eyes, brows, smile;
        // goggles pushed up on the helmet (they glow on neon outfits).
        public static MeshKit Head(SuitDef s)
        {
            var k = new MeshKit();
            k.Sphere(s.skin, V(0, -.012f, 0), V(.124f, .138f, .128f));
            k.Cyl(s.skin, V(0, -.155f, -.01f), .06f, .065f, .08f);
            k.Sphere(s.skin, V(-.124f, -.02f, 0), V(.022f, .036f, .028f), default, 8, 6);  // ears
            k.Sphere(s.skin, V(.124f, -.02f, 0), V(.022f, .036f, .028f), default, 8, 6);
            k.Sphere(Shade(s.skin, .95f), V(0, -.04f, .126f), V(.024f, .022f, .02f), default, 8, 6); // nose
            foreach (int e in new[] { -1, 1 })
            {
                k.Sphere(Color.white, V(e * .046f, .0f, .108f), V(.03f, .036f, .022f), default, 10, 8);
                k.Sphere(Ink, V(e * .044f, -.002f, .126f), V(.016f, .02f, .008f), default, 8, 6);
                k.Sphere(Color.white, V(e * .044f + .006f, .008f, .133f), V(.005f, .005f, .003f), default, 6, 4, false, true);
                k.Box(Shade(s.helmet, .55f), V(e * .05f, .046f, .118f), V(.05f, .013f, .02f), V(0, 0, e * -14), .005f); // brows
            }
            k.Box(Shade(s.skin, .55f), V(0, -.083f, .113f), V(.045f, .011f, .02f), V(0, 0, 4), .004f);        // mouth
            k.Sphere(s.helmet, V(0, .035f, -.006f), V(.152f, .14f, .16f), default, 16, 10, true);
            k.Cyl(Shade(s.helmet, .82f), V(0, .038f, .004f), .162f, .158f, .03f, default, 18, false, true, true, 1.04f); // brim
            k.Cyl(Ink, V(0, .098f, -.004f), .142f, .135f, .03f, default, 18, false, false);  // goggle strap
            foreach (int e in new[] { -1, 1 })
            {
                k.Sphere(Ink, V(e * .05f, .11f, .128f), V(.046f, .036f, .022f), V(-20, 0, 0), 12, 8);
                k.Sphere(s.visor, V(e * .05f, .112f, .138f), V(.037f, .028f, .018f), V(-20, 0, 0), 12, 8, false, s.glow);
            }
            k.Box(s.suit, V(0, .168f, -.02f), V(.045f, .022f, .2f), V(-10, 0, 0), .009f);   // crest stripe
            return k;
        }

        // Arm hanging from the shoulder pivot, with a big cartoon glove.
        public static MeshKit Arm(SuitDef s)
        {
            var k = new MeshKit();
            k.Cyl(s.suit, V(0, -.08f, .04f), .044f, .05f, .16f);
            k.Sphere(s.dark, V(0, -.155f, .055f), V(.048f, .04f, .048f), default, 10, 6);   // elbow pad
            k.Cyl(Shade(s.suit, .9f), V(0, -.2f, .075f), .042f, .046f, .1f);
            k.Sphere(Ink, V(0, -.262f, .1f), V(.052f, .05f, .056f), default, 12, 8);        // glove
            k.Sphere(Ink, V(.04f, -.245f, .13f), V(.02f, .028f, .02f), default, 8, 6);      // thumb
            k.Cyl(Ink2, V(0, -.232f, .093f), .05f, .05f, .03f);                              // cuff
            return k;
        }

        // Leg hanging from the hip pivot (0.58 m), with a chunky boot.
        public static MeshKit Leg(SuitDef s)
        {
            var k = new MeshKit();
            k.Cyl(s.pants, V(0, -.15f, 0), .056f, .068f, .3f, default, 12, false, true, true, .95f);
            k.Cyl(s.pants, V(0, -.39f, 0), .05f, .057f, .2f);
            k.Sphere(Shade(s.dark, .9f), V(0, -.29f, .05f), V(.052f, .055f, .035f), default, 10, 6); // knee pad
            k.Box(Shade(s.pants, .8f), V(.066f, -.16f, .005f), V(.03f, .085f, .075f), default, .012f); // thigh pocket
            k.Box(Ink, V(0, -.525f, .03f), V(.14f, .1f, .22f), default, .04f);              // boot
            k.Sphere(Ink, V(0, -.535f, .13f), V(.07f, .055f, .06f), default, 10, 6);        // round toe
            k.Box(Sole, V(0, -.572f, .045f), V(.15f, .025f, .27f), default, .01f);
            k.Box(Accent, V(0, -.49f, -.083f), V(.06f, .03f, .01f), default, .004f);         // heel tab
            return k;
        }

        // ---------------- Weapons (origin at the grip, barrel towards +Z) ----------------
        // Each weapon has its own signature colour, used unless the player equipped a gun skin.
        public static Color WeaponColor(string id)
        {
            switch (id)
            {
                case "hail": return MeshKit.Hex("#e2493f");
                case "ram": return MeshKit.Hex("#6fa23b");
                case "pistol": return MeshKit.Hex("#8b5cf6");
                case "bow": return MeshKit.Hex("#e6a925");
                default: return MeshKit.Hex("#25a7c9");
            }
        }

        public static MeshKit Weapon(string id, Color body)
        {
            var k = new MeshKit();
            if (body.r * .3f + body.g * .59f + body.b * .11f < .22f) body = WeaponColor(id); // default dark gun: use the signature colour
            var dark = Ink2; var mid = Mix(body, Ink, .45f);
            switch (id)
            {
                case "hail": // pump shotgun, double barrel
                    k.Box(body, V(0, .02f, .06f), V(.065f, .075f, .22f), default, .015f);
                    k.Cyl(dark, V(-.016f, .05f, .32f), .017f, .017f, .32f, V(90, 0, 0), 8);
                    k.Cyl(dark, V(.016f, .05f, .32f), .017f, .017f, .32f, V(90, 0, 0), 8);
                    k.Box(Accent, V(0, .02f, .3f), V(.075f, .055f, .13f), default, .014f);    // pump
                    for (int i = 0; i < 4; i++) k.Box(Shade(Accent, .75f), V(0, -.008f, .25f + i * .033f), V(.078f, .006f, .012f));
                    k.Box(mid, V(0, -.03f, -.13f), V(.055f, .09f, .2f), V(-8, 0, 0), .02f);     // stock
                    k.Box(dark, V(0, -.06f, -.235f), V(.06f, .11f, .025f), V(-8, 0, 0), .008f);
                    k.Box(dark, V(0, -.06f, .01f), V(.035f, .09f, .05f), V(-15, 0, 0), .01f);   // grip
                    break;
                case "ram": // shoulder rocket tube (sits higher, on the shoulder)
                    k.Cyl(body, V(.05f, .17f, .1f), .062f, .062f, .62f, V(90, 0, 0), 12);
                    k.Cyl(dark, V(.05f, .17f, -.23f), .075f, .066f, .06f, V(90, 0, 0), 12);
                    k.Cyl(Accent, V(.05f, .17f, .42f), .07f, .07f, .05f, V(90, 0, 0), 12);
                    k.Cyl(MeshKit.Hex("#e8483d"), V(.05f, .17f, .47f), .052f, 0, .07f, V(90, 0, 0), 10); // warhead tip
                    k.Box(Hazard, V(.05f, .17f, .2f), V(.128f, .03f, .03f));
                    k.Box(dark, V(.05f, .25f, .08f), V(.04f, .05f, .09f), default, .01f);     // sight
                    k.Box(dark, V(.05f, .08f, .02f), V(.035f, .1f, .045f), V(-10, 0, 0), .01f); // grip
                    break;
                case "pistol":
                    k.Box(body, V(0, .05f, .07f), V(.034f, .038f, .16f), default, .008f);
                    k.Box(dark, V(0, .025f, .07f), V(.03f, .02f, .13f), default, .005f);
                    k.Box(mid, V(0, -.01f, 0), V(.03f, .085f, .042f), V(-14, 0, 0), .01f);
                    k.Box(Accent, V(0, .072f, .14f), V(.008f, .008f, .015f));
                    break;
                case "bow": // crossbow firing sonar bolts
                    k.Box(body, V(0, .02f, .08f), V(.05f, .05f, .4f), default, .012f);
                    k.Box(mid, V(0, -.03f, -.1f), V(.045f, .08f, .14f), V(-8, 0, 0), .015f);
                    k.Box(dark, V(-.11f, .03f, .26f), V(.23f, .025f, .03f), V(0, 28, 0), .008f); // limbs
                    k.Box(dark, V(.11f, .03f, .26f), V(.23f, .025f, .03f), V(0, -28, 0), .008f);
                    k.Bar(Cream, V(-.21f, .03f, .2f), V(0, .03f, .06f), .005f);
                    k.Bar(Cream, V(.21f, .03f, .2f), V(0, .03f, .06f), .005f);
                    k.Cyl(Steel, V(0, .055f, .2f), .007f, .007f, .3f, V(90, 0, 0), 6);        // bolt
                    k.Cyl(MeshKit.Hex("#5ef3ff"), V(0, .055f, .37f), .016f, 0, .04f, V(90, 0, 0), 6, true);
                    k.Box(Accent, V(0, .05f, .02f), V(.052f, .018f, .05f), default, .006f);
                    k.Box(dark, V(0, -.04f, .06f), V(.03f, .07f, .04f), V(-15, 0, 0), .008f);
                    break;
                default: // "falcon": precision rifle with a scope
                    k.Box(body, V(0, .02f, .05f), V(.055f, .07f, .26f), default, .014f);
                    k.Cyl(dark, V(0, .035f, .34f), .013f, .013f, .34f, V(90, 0, 0), 8);
                    k.Cyl(dark, V(0, .035f, .52f), .021f, .021f, .05f, V(90, 0, 0), 8);       // muzzle brake
                    k.Cyl(Ink2, V(0, .09f, .06f), .022f, .022f, .17f, V(90, 0, 0), 10);       // scope
                    k.Cyl(Accent, V(0, .09f, .155f), .028f, .026f, .03f, V(90, 0, 0), 10);
                    k.Cyl(Accent, V(0, .09f, -.035f), .026f, .024f, .026f, V(90, 0, 0), 10);
                    k.Cyl(MeshKit.Hex("#6fd3ff"), V(0, .09f, .171f), .02f, .02f, .004f, V(90, 0, 0), 10, true);
                    k.Box(dark, V(0, .065f, .06f), V(.02f, .03f, .05f));
                    k.Box(dark, V(0, -.04f, .1f), V(.035f, .08f, .05f), V(12, 0, 0), .01f);    // magazine
                    k.Box(mid, V(0, -.01f, -.15f), V(.05f, .08f, .2f), V(-6, 0, 0), .02f);    // stock
                    k.Box(dark, V(0, -.03f, -.255f), V(.054f, .1f, .025f), V(-6, 0, 0), .008f);
                    k.Box(dark, V(0, -.05f, -.01f), V(.032f, .08f, .045f), V(-15, 0, 0), .01f);
                    k.Box(Shade(body, .8f), V(0, -.005f, .23f), V(.045f, .03f, .1f), default, .01f); // handguard
                    break;
            }
            return k;
        }

        // ---------------- Pickups (sitting on the ground at the origin) ----------------
        public static MeshKit Pickup(string kind)
        {
            var k = new MeshKit();
            switch (kind)
            {
                case "cash":
                    for (int i = 0; i < 3; i++) k.Box(MeshKit.Hex("#4fbf78"), V(i * .012f - .012f, .018f + i * .03f, 0), V(.19f, .028f, .1f), V(0, i * 9 - 9, 0), .006f);
                    k.Box(Cream, V(0, .05f, 0), V(.05f, .1f, .106f), default, .004f);
                    k.Box(MeshKit.Hex("#2f7a4b"), V(0, .099f, 0), V(.03f, .003f, .05f));
                    break;
                case "crate": // ammo crate
                    k.Box(Wood, V(0, .09f, 0), V(.24f, .18f, .18f), default, .012f);
                    k.Box(WoodDark, V(0, .182f, 0), V(.25f, .018f, .19f), default, .006f);
                    k.Box(WoodDark, V(-.1f, .09f, 0), V(.028f, .185f, .186f), default, .004f);
                    k.Box(WoodDark, V(.1f, .09f, 0), V(.028f, .185f, .186f), default, .004f);
                    k.Box(Hazard, V(0, .1f, .092f), V(.12f, .05f, .006f));
                    k.Box(Ink, V(0, .1f, .095f), V(.07f, .014f, .004f));
                    break;
                case "capsule": // half-life capsule
                    k.Sphere(MeshKit.Hex("#ff5f93"), V(-.06f, .065f, 0), V(.05f, .05f, .05f), V(0, 0, 90), 10, 6, true);
                    k.Cyl(MeshKit.Hex("#ff5f93"), V(-.03f, .065f, 0), .05f, .05f, .06f, V(0, 0, 90), 10, false, false);
                    k.Cyl(Cream, V(.03f, .065f, 0), .05f, .05f, .06f, V(0, 0, 90), 10, false, false);
                    k.Sphere(Cream, V(.06f, .065f, 0), V(.05f, .05f, .05f), V(0, 0, -90), 10, 6, true);
                    k.Cyl(Accent, V(0, .065f, 0), .053f, .053f, .012f, V(0, 0, 90), 10);
                    break;
                case "kit": // med kit case
                    k.Box(Cream, V(0, .075f, 0), V(.22f, .15f, .1f), default, .018f);
                    k.Box(MeshKit.Hex("#ef4351"), V(0, .075f, .052f), V(.04f, .11f, .008f));
                    k.Box(MeshKit.Hex("#ef4351"), V(0, .075f, .052f), V(.11f, .04f, .008f));
                    k.Box(Ink, V(-.045f, .165f, 0), V(.014f, .035f, .016f));
                    k.Box(Ink, V(.045f, .165f, 0), V(.014f, .035f, .016f));
                    k.Box(Ink, V(0, .18f, 0), V(.104f, .014f, .018f));
                    break;
                case "barrel": // explosive barrel (0.16 m wide)
                    var red = MeshKit.Hex("#d23c22");
                    k.Cyl(red, V(0, .14f, 0), .08f, .08f, .28f, default, 14);
                    k.Cyl(Shade(red, .72f), V(0, .07f, 0), .084f, .084f, .016f, default, 14);
                    k.Cyl(Shade(red, .72f), V(0, .21f, 0), .084f, .084f, .016f, default, 14);
                    k.Cyl(Hazard, V(0, .14f, 0), .082f, .082f, .05f, default, 14, false, false);
                    k.Cyl(Shade(red, .8f), V(0, .282f, 0), .07f, .07f, .006f, default, 14);
                    k.Cyl(Ink, V(.035f, .29f, .02f), .012f, .012f, .014f, default, 8);
                    break;
            }
            return k;
        }

        // ---------------- Walls ----------------
        public static Color WallTrim(string style)
        {
            switch (style)
            {
                case "metal": return MeshKit.Hex("#3e4c5a");
                case "neon": return MeshKit.Hex("#2a1f3d");
                case "ice": return MeshKit.Hex("#bfe2f7");
                case "wood": return MeshKit.Hex("#6b4a2c");
                default: return MeshKit.Hex("#8c857a");
            }
        }

        // Posts, coping and footing around a wall of the given size; the wall faces sit at z = 0 and z = depth.
        public static MeshKit WallFrame(float width, float height, float depth, string style, bool hazard)
        {
            var k = new MeshKit(); var c = WallTrim(style); var d = Shade(c, .8f);
            float zc = depth / 2;
            foreach (int s in new[] { -1, 1 })
            {
                k.Box(c, V(s * (width / 2 + .07f), (height + .1f) / 2, zc), V(.14f, height + .1f, depth + .12f), default, .025f);
                k.Box(d, V(s * (width / 2 + .07f), height + .12f, zc), V(.18f, .04f, depth + .16f), default, .012f);
                k.Box(d, V(s * (width / 2 + .07f), .05f, zc), V(.2f, .1f, depth + .2f), default, .015f);
                if (hazard)
                    for (int i = 0; i < 3; i++)
                        k.Box(i % 2 == 0 ? Hazard : Ink, V(s * (width / 2 + .07f), height * .55f + i * .07f, zc - depth / 2 - .062f), V(.142f, .07f, .006f));
            }
            k.Box(c, V(0, height + .025f, zc), V(width + .02f, .05f, depth + .06f), default, .015f);
            k.Box(d, V(0, .02f, zc), V(width + .1f, .04f, depth + .14f), default, .01f);
            return k;
        }

        // ---------------- Decor ----------------
        // Low barriers along both sides of the yard.
        public static void Barriers(MeshKit k, float zFrom, float zTo, Color body, Color stripe)
        {
            foreach (int s in new[] { -1, 1 })
                for (float z = zFrom; z < zTo; z += 1.25f)
                {
                    k.At(V(s * 3.25f, 0, z + .6f), 0);
                    k.Box(body, V(0, .1f, 0), V(.42f, .2f, 1.15f), default, .03f);           // jersey-like profile
                    k.Box(body, V(0, .34f, 0), V(.2f, .32f, 1.15f), default, .03f);
                    k.Box(stripe, V(0, .42f, 0), V(.205f, .07f, 1.05f), default, .01f);
                }
            k.Reset();
        }

        public static void Cone(MeshKit k, Vector3 at)
        {
            k.At(at, 0);
            k.Box(Accent, V(0, .015f, 0), V(.3f, .03f, .3f), default, .01f);
            k.Cyl(Accent, V(0, .22f, 0), .12f, .025f, .4f, default, 8);
            k.Cyl(Cream, V(0, .25f, 0), .095f, .07f, .07f, default, 8, false, false);
            k.Reset();
        }

        public static void Crane(MeshKit k, Vector3 at, float h, float jib, Color steel)
        {
            k.At(at, 0);
            float w = .9f;
            for (int i = 0; i < 4; i++) { float x = (i % 2 - .5f) * w, z = (i / 2 - .5f) * w; k.Box(steel, V(x, h / 2, z), V(.1f, h, .1f)); }
            for (float y = 0; y < h - .5f; y += 1.2f)
                foreach (int s in new[] { -1, 1 })
                {
                    k.Bar(steel, V(-w / 2, y, s * w / 2), V(w / 2, y + 1.2f, s * w / 2), .05f);
                    k.Bar(steel, V(s * w / 2, y, -w / 2), V(s * w / 2, y + 1.2f, w / 2), .05f);
                }
            k.Box(steel, V(jib / 2 - 2, h + .3f, 0), V(jib, .45f, .45f), default, .02f);    // jib
            k.Box(Shade(steel, .8f), V(-3.2f, h - .1f, 0), V(1.2f, .9f, .9f), default, .05f); // counterweight
            k.Box(Hazard, V(.2f, h - .45f, .55f), V(.9f, .8f, .5f), default, .05f);          // cab
            k.Box(MeshKit.Hex("#8fd3ff"), V(.2f, h - .4f, .81f), V(.7f, .4f, .02f), default, 0, true);
            k.Bar(Ink, V(0, h + .5f, 0), V(0, h + 2.2f, 0), .08f);                           // mast
            k.Bar(Ink, V(0, h + 2.2f, 0), V(jib - 2.2f, h + .5f, 0), .03f);
            k.Bar(Ink, V(0, h + 2.2f, 0), V(-3.2f, h + .5f, 0), .03f);
            float hx = jib * .7f - 2;
            k.Bar(Ink, V(hx, h + .1f, 0), V(hx, h - 3.5f, 0), .025f);                        // hook cable
            k.Box(Hazard, V(hx, h - 3.7f, 0), V(.3f, .35f, .2f), default, .04f);
            k.Box(Wood, V(hx, h - 4.4f, 0), V(1.6f, .25f, .25f), default, .02f);             // hanging beam
            k.Reset();
        }

        // Building under construction: slabs and columns, a few walls, safety nets.
        public static void Frame(MeshKit k, Vector3 at, float yaw, int floors, Color concrete)
        {
            k.At(at, yaw);
            float fw = 6, fd = 4, fh = 2.4f;
            for (int f = 0; f <= floors; f++)
            {
                k.Box(concrete, V(0, f * fh + .1f, 0), V(fw, .2f, fd), default, .03f);
                if (f == floors) break;
                for (int i = 0; i < 3; i++) for (int j = 0; j < 2; j++)
                        k.Box(Shade(concrete, .9f), V(-fw / 2 + .3f + i * (fw - .6f) / 2, f * fh + fh / 2 + .1f, -fd / 2 + .3f + j * (fd - .6f)), V(.3f, fh, .3f));
                if (f < floors - 1) k.Box(MeshKit.Hex("#c9b49a"), V(-fw / 4, f * fh + fh / 2, -fd / 2 + .15f), V(fw / 2 - .4f, fh - .2f, .2f));
            }
            k.Box(Accent, V(fw / 2 + .05f, (floors - 1) * fh + 1.2f, 0), V(.04f, 1.6f, fd), default, 0); // orange net
            k.Reset();
        }

        public static void Container(MeshKit k, Vector3 at, float yaw, Color c)
        {
            k.At(at, yaw);
            float L = 3.9f, H = 1.25f, D = 1.6f;
            k.Box(c, V(0, H / 2, 0), V(L, H, D), default, .04f);
            for (float x = -L / 2 + .2f; x < L / 2 - .1f; x += .25f)
            {
                k.Box(Shade(c, .82f), V(x, H / 2, D / 2 + .01f), V(.08f, H - .14f, .03f));
                k.Box(Shade(c, .82f), V(x, H / 2, -D / 2 - .01f), V(.08f, H - .14f, .03f));
            }
            k.Box(Shade(c, .7f), V(L / 2 + .01f, H / 2, 0), V(.03f, H - .1f, D - .1f));
            k.Box(Steel, V(L / 2 + .03f, H / 2, -.2f), V(.03f, H - .2f, .04f));
            k.Box(Steel, V(L / 2 + .03f, H / 2, .2f), V(.03f, H - .2f, .04f));
            k.Reset();
        }

        public static void Gantry(MeshKit k, Vector3 at, float h, float span, Color c)
        {
            k.At(at, 0);
            foreach (int s in new[] { -1, 1 })
            {
                k.Bar(c, V(s * span / 2, 0, -1.2f), V(s * span / 2, h, 0), .35f);
                k.Bar(c, V(s * span / 2, 0, 1.2f), V(s * span / 2, h, 0), .35f);
                k.Box(Hazard, V(s * span / 2, .3f, 0), V(.5f, .6f, 2.8f), default, .05f);
            }
            k.Box(c, V(0, h + .3f, 0), V(span + 1.5f, .6f, .8f), default, .05f);
            k.Box(Hazard, V(span * .15f, h - .25f, 0), V(1, .5f, 1), default, .05f);
            k.Reset();
        }

        public static void Tower(MeshKit k, Vector3 at, float w, float h, Color body, Color[] neon, System.Random r)
        {
            k.At(at, 0);
            k.Box(body, V(0, h / 2, 0), V(w, h, 3), default, .05f);
            k.Box(Shade(body, 1.4f), V(0, h + .1f, 0), V(w + .1f, .2f, 3.1f), default, .02f);
            for (float y = 1.2f; y < h - .6f; y += 1.1f)
                for (float x = -w / 2 + .5f; x < w / 2 - .3f; x += .8f)
                    if (r.NextDouble() < .55) k.Box(neon[r.Next(neon.Length)], V(x, y, -1.52f), V(.4f, .5f, .02f), default, 0, true);
            if (r.NextDouble() < .6)
            {
                k.Cyl(Shade(body, 1.6f), V(w * .2f, h + .7f, 0), .45f, .45f, 1, default, 8);
                k.Cyl(Shade(body, 1.3f), V(w * .2f, h + 1.3f, 0), .5f, 0, .3f, default, 8);
            }
            else k.Bar(Ink2, V(-w * .2f, h, 0), V(-w * .2f, h + 2.5f, 0), .06f);
            k.Box(neon[r.Next(neon.Length)], V(0, h * .7f, -1.6f), V(Mathf.Min(w - .6f, 2.2f), .45f, .06f), default, 0, true); // sign
            k.Reset();
        }

        public static void Mountain(MeshKit k, Vector3 at, float rad, float h, Color rock, System.Random r)
        {
            k.At(at, (float)r.NextDouble() * 360);
            k.Cyl(rock, V(0, h / 2, 0), rad, rad * .08f, h, default, 6);
            k.Cyl(Color.white, V(0, h * .82f, 0), rad * .3f, 0, h * .36f, default, 6);
            k.Cyl(Shade(rock, .85f), V(rad * .5f, h * .3f, rad * .2f), rad * .6f, rad * .05f, h * .6f, V(0, 30, 0), 5);
            k.Reset();
        }

        public static void Pine(MeshKit k, Vector3 at, float h)
        {
            k.At(at, 0);
            var g = MeshKit.Hex("#2f6f5e");
            k.Cyl(WoodDark, V(0, h * .1f, 0), h * .05f, h * .04f, h * .2f, default, 6);
            for (int i = 0; i < 3; i++) k.Cyl(i == 2 ? Mix(g, Color.white, .5f) : g, V(0, h * (.35f + i * .22f), 0), h * (.32f - i * .08f), 0, h * .4f, default, 7);
            k.Reset();
        }

        public static void Pipe(MeshKit k, Vector3 at, float yaw)
        {
            k.At(at, yaw);
            k.Cyl(Concrete, V(0, .45f, 0), .45f, .45f, 1.4f, V(0, 0, 90), 12);
            k.Cyl(Ink, V(.705f, .45f, 0), .3f, .3f, .02f, V(0, 0, 90), 12);
            k.Cyl(Ink, V(-.705f, .45f, 0), .3f, .3f, .02f, V(0, 0, 90), 12);
            k.Reset();
        }

        public static void Pallet(MeshKit k, Vector3 at, float yaw, int bags)
        {
            k.At(at, yaw);
            k.Box(Wood, V(0, .07f, 0), V(1.2f, .14f, 1), default, .01f);
            for (int i = 0; i < bags; i++) k.Box(i % 2 == 0 ? Cream : MeshKit.Hex("#d8cdb8"), V(0, .22f + i * .16f, 0), V(1.1f, .15f, .9f), V(0, i * 7, 0), .05f);
            k.Reset();
        }
    }
}
