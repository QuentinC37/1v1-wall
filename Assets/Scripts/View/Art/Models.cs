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
        // Heroic cartoon proportions: about 7 heads tall, small head, broad shoulders, narrow waist, long legs,
        // big gloves and boots. Head and body match the hit silhouette of the rules (Geo.Silhouette).
        // Each part is modelled around its joint; SoldierRig.cs poses them.

        // Torso from the waist (origin) up to the shoulders (0.50 m).
        public static MeshKit Torso(SuitDef s)
        {
            var k = new MeshKit();
            var shirt = Mix(s.suit, Color.white, .12f);
            k.Cyl(shirt, V(0, .12f, 0), .135f, .175f, .24f, default, 16, false, true, true, .7f);       // belly
            k.Cyl(shirt, V(0, .32f, 0), .175f, .2f, .18f, default, 16, false, true, true, .64f);        // chest
            k.Sphere(shirt, V(0, .41f, 0), V(.2f, .09f, .13f));                                         // traps
            k.Sphere(s.suit, V(-.205f, .4f, 0), V(.07f, .07f, .078f));                                // deltoids (sleeves)
            k.Sphere(s.suit, V(.205f, .4f, 0), V(.07f, .07f, .078f));
            k.Cyl(s.skin, V(0, .5f, .0f), .055f, .05f, .08f);                                           // neck
            // sleeveless tactical vest
            k.Cyl(s.suit, V(0, .27f, 0), .165f, .2f, .3f, default, 16, false, false, true, .68f);
            k.Box(s.dark, V(0, .28f, .13f), V(.27f, .15f, .06f), default, .022f);                       // chest rig
            for (int i = -1; i <= 1; i++) k.Box(Shade(s.dark, .75f), V(i * .085f, .26f, .165f), V(.07f, .09f, .035f), default, .012f);
            k.Box(Accent, V(.09f, .325f, .165f), V(.06f, .015f, .01f));
            foreach (int e in new[] { -1, 1 })                                                          // shoulder straps
            {
                k.Box(s.dark, V(e * .1f, .4f, .085f), V(.05f, .14f, .03f), V(-25, 0, 0), .008f);
                k.Box(s.dark, V(e * .1f, .4f, -.085f), V(.05f, .14f, .03f), V(25, 0, 0), .008f);
                k.Box(Ink, V(e * .1f, .455f, 0), V(.055f, .02f, .17f), default, .006f);
            }
            k.Box(s.visor, V(-.25f, .4f, 0), V(.012f, .04f, .05f), V(0, 0, 18), 0, s.glow);           // team patch
            k.Box(Shade(s.dark, .9f), V(0, .25f, -.125f), V(.26f, .26f, .05f), default, .02f);          // back plate
            k.Box(Shade(s.pants, 1.2f), V(0, .22f, -.17f), V(.2f, .22f, .08f), default, .03f);          // small pack
            k.Box(Ink, V(.07f, .35f, -.19f), V(.012f, .14f, .012f));                                    // radio antenna
            k.Sphere(Accent, V(.07f, .425f, -.19f), V(.016f, .016f, .016f), default, 8, 6);
            k.Cyl(Ink, V(0, .015f, 0), .145f, .145f, .06f, default, 16, false, true, true, .72f);      // belt
            k.Box(Accent, V(0, .015f, .1f), V(.06f, .045f, .02f), default, .01f);                       // buckle
            k.Box(Shade(s.dark, .8f), V(.13f, .0f, .04f), V(.05f, .07f, .06f), V(0, -25, 0), .012f);    // belt pouch
            return k;
        }

        // Pelvis around the hip joints.
        public static MeshKit Pelvis(SuitDef s)
        {
            var k = new MeshKit();
            k.Cyl(s.pants, V(0, .02f, 0), .14f, .14f, .14f, default, 14, false, true, true, .72f);
            k.Sphere(s.pants, V(0, -.05f, 0), V(.14f, .06f, .1f));
            return k;
        }

        // Head, centred on the head (hit radius 0.12 m): a real cartoon face, helmet with goggles up.
        public static MeshKit Head(SuitDef s)
        {
            var k = new MeshKit();
            k.Sphere(s.skin, V(0, -.01f, 0), V(.098f, .118f, .108f));
            k.Sphere(s.skin, V(0, -.07f, .03f), V(.08f, .055f, .08f));                       // strong jaw
            k.Sphere(s.skin, V(-.097f, -.015f, 0), V(.018f, .03f, .022f), default, 8, 6);    // ears
            k.Sphere(s.skin, V(.097f, -.015f, 0), V(.018f, .03f, .022f), default, 8, 6);
            k.Sphere(Shade(s.skin, .95f), V(0, -.025f, .105f), V(.018f, .026f, .02f), default, 8, 6); // nose
            foreach (int e in new[] { -1, 1 })
            {
                k.Sphere(Color.white, V(e * .036f, .012f, .088f), V(.022f, .016f, .014f), default, 10, 8);
                k.Sphere(MeshKit.Hex("#3a2a1f"), V(e * .034f, .011f, .1f), V(.011f, .012f, .006f), default, 8, 6);
                k.Box(Shade(s.helmet, .5f), V(e * .038f, .036f, .097f), V(.04f, .011f, .016f), V(0, 0, e * -10), .004f); // brows
            }
            k.Box(Shade(s.skin, .6f), V(.008f, -.068f, .1f), V(.04f, .008f, .014f), V(0, 0, 6), .003f); // half smile
            k.Sphere(s.helmet, V(0, .025f, -.006f), V(.122f, .115f, .13f), default, 16, 10, true);
            k.Cyl(Shade(s.helmet, .82f), V(0, .03f, .004f), .13f, .126f, .024f, default, 18, false, true, true, 1.05f); // brim
            k.Cyl(Ink, V(0, .08f, -.004f), .113f, .106f, .024f, default, 18, false, false);   // goggle strap
            foreach (int e in new[] { -1, 1 })
            {
                k.Sphere(Ink, V(e * .04f, .098f, .098f), V(.036f, .028f, .018f), V(-25, 0, 0), 12, 8);
                k.Sphere(s.visor, V(e * .04f, .1f, .106f), V(.029f, .022f, .014f), V(-25, 0, 0), 12, 8, false, s.glow);
            }
            k.Box(s.suit, V(0, .137f, -.02f), V(.035f, .018f, .16f), V(-10, 0, 0), .007f);   // crest stripe
            return k;
        }

        // Upper arm from the shoulder (0.27 m): sleeve then bare, muscular arm with an armband.
        public static MeshKit UpperArm(SuitDef s)
        {
            var k = new MeshKit();
            k.Cyl(s.suit, V(0, -.04f, 0), .058f, .066f, .09f);
            k.Cyl(s.skin, V(0, -.16f, 0), .044f, .056f, .2f);
            k.Sphere(s.skin, V(0, -.14f, .015f), V(.05f, .07f, .05f));                         // biceps
            k.Cyl(Accent, V(0, -.11f, 0), .058f, .058f, .03f);                                 // armband
            k.Sphere(s.skin, V(0, -.265f, 0), V(.043f, .043f, .043f), default, 10, 6);         // elbow
            return k;
        }

        // Forearm from the elbow (0.25 m) with a wristband and a big glove.
        public static MeshKit Forearm(SuitDef s)
        {
            var k = new MeshKit();
            k.Cyl(s.skin, V(0, -.1f, 0), .034f, .046f, .2f);
            k.Cyl(s.dark, V(0, -.19f, 0), .042f, .04f, .05f);                                  // wristband
            k.Box(Ink, V(0, -.25f, .008f), V(.065f, .085f, .05f), default, .022f);             // glove
            k.Sphere(Ink, V(.032f, -.235f, .03f), V(.018f, .03f, .018f), V(0, 0, -20), 8, 6); // thumb
            return k;
        }

        // Thigh from the hip joint (0.40 m).
        public static MeshKit Thigh(SuitDef s)
        {
            var k = new MeshKit();
            k.Cyl(s.pants, V(0, -.19f, 0), .07f, .095f, .4f, default, 14, false, true, true, .95f);
            k.Box(Shade(s.pants, .8f), V(.09f, -.2f, .01f), V(.035f, .1f, .085f), default, .014f);   // cargo pocket
            k.Box(Accent, V(.108f, -.18f, .01f), V(.004f, .012f, .04f));
            k.Cyl(s.dark, V(0, -.31f, 0), .08f, .08f, .025f);                                       // leg strap
            return k;
        }

        // Shin and boot from the knee (0.44 m to the ground).
        public static MeshKit Shin(SuitDef s)
        {
            var k = new MeshKit();
            k.Cyl(s.pants, V(0, -.15f, 0), .06f, .072f, .3f);
            k.Sphere(Shade(s.dark, .95f), V(0, -.02f, .05f), V(.055f, .06f, .035f), default, 10, 6); // knee pad
            k.Cyl(Ink, V(0, -.3f, 0), .066f, .062f, .07f);                                           // boot shaft
            k.Box(Ink, V(0, -.385f, .035f), V(.12f, .1f, .21f), default, .04f);                       // boot
            k.Sphere(Ink, V(0, -.39f, .13f), V(.062f, .05f, .055f), default, 10, 6);                  // round toe
            k.Box(Sole, V(0, -.43f, .045f), V(.13f, .022f, .25f), default, .008f);
            k.Box(Accent, V(0, -.34f, -.072f), V(.05f, .03f, .01f), default, .004f);                  // heel tab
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
