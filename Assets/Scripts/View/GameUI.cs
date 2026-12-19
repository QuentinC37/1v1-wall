// The whole interface, built from code: menus (home, equipment, shop, locker), the duel HUD and the end screen.
// It also implements IDuelView, so it receives every event of the rules and forwards effects to the 3D arena.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Wall1v1
{
    public class GameUI : MonoBehaviour, IDuelView
    {
        Duel duel; Arena arena; Sfx sfx;
        Canvas canvas; RectTransform safe;
        Rect lastSafe;

        // screens
        RectTransform home, equip, shop, locker, end, hud;
        // hud parts
        Text meHp, botHp, meFx, botFx, botNameTxt, timerTxt, phaseTxt, bannerTxt, flashTxt, statusTxt, hintTxt;
        RectTransform meBar, botBar; Image timerRing, bannerBg;
        RectTransform rowA, rowB, emotePanel;
        Button mainBtn; Joystick joy;
        RectTransform cross, spread;
        float bannerT, flashT;
        readonly List<(Text t, Vector3 w, float life, float max)> floats = new List<(Text, Vector3, float, float)>();
        readonly List<(Text t, bool me, float life)> bubbles = new List<(Text, bool, float)>();
        RectTransform floatLayer;
        string eqTab = "head", cosTab = "suit";
        RectTransform homeList, equipList, shopList, lockerList, equipTabs, lockerTabs;
        Text walletHome, walletEquip, walletShop, walletLocker;
        Text endTitle, endRewards, endStats;

        Profile P => Profile.P;

        public void Init(Duel d, Arena a, Sfx s)
        {
            duel = d; arena = a; sfx = s; d.view = this;
            BuildCanvas();
            BuildHud(); BuildHome(); BuildEquip(); BuildShop(); BuildLocker(); BuildEnd();
            ShowHome();
        }

        // ---------------- Canvas ----------------
        void BuildCanvas()
        {
            var go = new GameObject("UI", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            canvas = go.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920); scaler.matchWidthOrHeight = 0f;
            go.AddComponent<GraphicRaycaster>();
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem"); es.transform.SetParent(transform, false);
                es.AddComponent<EventSystem>(); es.AddComponent<StandaloneInputModule>();
            }
            safe = UIKit.Rect("Safe", go.transform).Stretch();
            floatLayer = UIKit.Rect("Floats", safe).Stretch();
            ApplySafeArea();
        }

        void ApplySafeArea()
        {
            var sa = Screen.safeArea;
            if (sa == lastSafe) return;
            lastSafe = sa;
            safe.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
            safe.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
            safe.offsetMin = safe.offsetMax = Vector2.zero;
        }

        RectTransform Screen_(string name, bool opaque)
        {
            var rt = UIKit.Rect(name, safe).Stretch();
            if (opaque) { var img = rt.gameObject.AddComponent<Image>(); img.color = Pal.Bg; }
            rt.gameObject.SetActive(false);
            return rt;
        }

        void Only(RectTransform s)
        {
            foreach (var x in new[] { home, equip, shop, locker, end, hud }) if (x != null) x.gameObject.SetActive(x == s);
            floatLayer.SetAsLastSibling();
        }

        string Wallet() => $"<color=#6fe39a>{P.dollars} $</color>    <color=#7fd8ff>{P.diamonds} diamants</color>    <color=#ffc83d>{P.trophies} trophées · {GameData.Leagues[GameData.LeagueIdx(P.trophies)].name}</color>";

        RectTransform Header(RectTransform parent, string title, out Text wallet, bool back)
        {
            var top = UIKit.Rect("Header", parent).At(.5f, 1, Vector2.zero, new Vector2(0, 190));
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.sizeDelta = new Vector2(0, 190);
            var t = UIKit.Label(top, title, 64, Pal.Text, TextAnchor.MiddleCenter, true);
            t.rectTransform.Stretch(0, 70, 0, 0);
            wallet = UIKit.Label(top, "", 34, Pal.Muted);
            wallet.rectTransform.Stretch(20, 0, 20, 120);
            if (back)
            {
                var b = UIKit.Button(top, "< Retour", Pal.Panel2, ShowHome, 34);
                b.GetComponent<RectTransform>().At(0, 1, new Vector2(24, -24), new Vector2(230, 90));
            }
            return top;
        }

        RectTransform Body(RectTransform parent, float top, float bottom)
        {
            var rt = UIKit.Rect("Body", parent).Stretch(0, bottom, 0, top);
            return UIKit.ScrollList(rt);
        }

        // ---------------- Home ----------------
        void BuildHome()
        {
            home = Screen_("Home", false);
            var shade = UIKit.Box(home, new Color(.06f, .07f, .1f, .55f), "TopShade", false);
            shade.rectTransform.anchorMin = new Vector2(0, 1); shade.rectTransform.anchorMax = new Vector2(1, 1);
            shade.rectTransform.pivot = new Vector2(.5f, 1); shade.rectTransform.sizeDelta = new Vector2(0, 260); shade.rectTransform.anchoredPosition = Vector2.zero;
            var title = UIKit.Label(home, "1V1 <color=#ffc83d>WALL</color>", 110, Pal.Text, TextAnchor.MiddleCenter, true);
            title.rectTransform.At(.5f, 1, new Vector2(0, -30), new Vector2(1000, 140));
            walletHome = UIKit.Label(home, "", 34, Pal.Text);
            walletHome.rectTransform.At(.5f, 1, new Vector2(0, -175), new Vector2(1040, 60));

            var sheet = UIKit.Box(home, Pal.Panel, "Sheet");
            sheet.rectTransform.anchorMin = new Vector2(0, 0); sheet.rectTransform.anchorMax = new Vector2(1, .56f);
            sheet.rectTransform.offsetMin = new Vector2(0, 0); sheet.rectTransform.offsetMax = new Vector2(0, 0);
            var listHolder = UIKit.Rect("List", sheet.transform).Stretch(0, 170, 0, 0);
            homeList = UIKit.ScrollList(listHolder, 22, 34);
            var nav = UIKit.HRow(sheet.transform, 18, 130);
            var navRt = (RectTransform)nav.transform; navRt.anchorMin = new Vector2(0, 0); navRt.anchorMax = new Vector2(1, 0);
            navRt.pivot = new Vector2(.5f, 0); navRt.sizeDelta = new Vector2(-60, 130); navRt.anchoredPosition = new Vector2(0, 24);
            UIKit.Button(nav.transform, "Équipement", Pal.Panel2, () => { RenderEquip(); Only(equip); }, 36);
            UIKit.Button(nav.transform, "Boutique", Pal.Panel2, () => { RenderShop(); Only(shop); }, 36);
            UIKit.Button(nav.transform, "Vestiaire", Pal.Panel2, () => { RenderLocker(); Only(locker); }, 36);
        }

        void ShowHome()
        {
            duel.Quit();
            arena.rig = Arena.Rig.Home;
            arena.SetWinAnim(null);
            arena.BuildLevel(GameData.LevelOf(P.level));
            var cosGun = GameData.CosOf(P.cosGun);
            arena.ShowHero(GameData.Suits.TryGetValue(P.cosSuit, out var s) ? s : GameData.Suits["azur"], cosGun != null ? cosGun.col : Color.black);
            RenderHome(); Only(home);
        }

        void RenderHome()
        {
            walletHome.text = Wallet();
            UIKit.Clear(homeList);
            var play = UIKit.Button(homeList, "JOUER", Pal.Me, () => StartMatch(), 64);
            play.Size(170);
            Section(homeList, "Difficulté du bot");
            var dr = UIKit.HRow(homeList, 16, 100);
            foreach (var id in GameData.DiffOrder)
            {
                string k = id;
                UIKit.Button(dr.transform, GameData.DiffNames[k], P.diff == k ? Pal.Gold : Pal.Panel2, () => { P.diff = k; P.Save(); RenderHome(); }, 36, P.diff == k ? Pal.Bg : Pal.Text);
            }
            Section(homeList, "Arène");
            for (int i = 0; i < GameData.Levels.Count; i += 2)
            {
                var row = UIKit.HRow(homeList, 16, 150);
                for (int j = i; j < i + 2 && j < GameData.Levels.Count; j++)
                {
                    var l = GameData.Levels[j];
                    bool on = P.level == l.id;
                    var b = UIKit.Button(row.transform, $"{l.name}\n<size=24><color=#97a0b3>{l.note}</color></size>", on ? Pal.Line : Pal.Panel2, () =>
                    {
                        P.level = l.id; P.Save(); arena.BuildLevel(l); RenderHome();
                    }, 38);
                    var sw = UIKit.Box(b.transform, l.skyTop, "Sky");
                    sw.rectTransform.At(0, .5f, new Vector2(14, 0), new Vector2(18, 110));
                    if (on) b.GetComponent<Image>().color = Color.Lerp(Pal.Panel2, Pal.Gold, .35f);
                }
            }
            Section(homeList, "Missions du jour");
            foreach (var m in GameData.Missions)
            {
                int v = Mathf.Min(m.goal, P.MissionValue(m.id)); bool done = v >= m.goal, claimed = P.claimed.Contains(m.id);
                var row = Row(homeList, $"{m.text} · <color=#ffc83d>{m.reward} $</color>", $"{v}/{m.goal}");
                var mm = m;
                var b = UIKit.Button(row, claimed ? "Reçu" : done ? "Prendre" : v + "/" + m.goal, done && !claimed ? Pal.Ok : Pal.Panel2, () =>
                {
                    P.dollars += mm.reward; P.claimed.Add(mm.id); P.Save(); RenderHome();
                }, 34);
                b.interactable = done && !claimed;
                PlaceRowButton(b);
            }
            Section(homeList, "Comment jouer");
            var help = UIKit.Label(homeList, "Chaque tour a deux phases, l'une après l'autre. <b>1. Le défenseur se cache</b> derrière son mur (joystick, bas pour s'accroupir), ramasse des objets, se soigne. <b>2. L'attaquant tire</b> à travers le mur adverse : glisse le doigt sur le mur pour viser. Chaque tir laisse un trou, et par les trous on voit… dans les deux sens.", 32, Pal.Muted, TextAnchor.UpperLeft);
            help.Size(260);
        }

        void Section(Transform parent, string title)
        {
            var t = UIKit.Label(parent, title.ToUpperInvariant(), 30, Pal.Muted, TextAnchor.LowerLeft, true);
            t.Size(60);
        }

        // A list row with a title and a subtitle; returns the row so a button can be added on the right.
        RectTransform Row(Transform parent, string title, string sub, Color? swatch = null)
        {
            var bg = UIKit.Box(parent, Pal.Panel2, "Row");
            bg.Size(150);
            float left = 28;
            if (swatch.HasValue)
            {
                var sw = UIKit.Box(bg.transform, swatch.Value, "Swatch");
                sw.rectTransform.At(0, .5f, new Vector2(22, 0), new Vector2(90, 90)); left = 130;
            }
            var t = UIKit.Label(bg.transform, $"<b>{title}</b>\n<size=28><color=#97a0b3>{sub}</color></size>", 36, Pal.Text, TextAnchor.MiddleLeft);
            t.rectTransform.Stretch(left, 8, 300, 8);
            return bg.rectTransform;
        }

        static void PlaceRowButton(Button b) => b.GetComponent<RectTransform>().At(1, .5f, new Vector2(-20, 0), new Vector2(260, 100));

        // ---------------- Equipment (dollars only) ----------------
        void BuildEquip()
        {
            equip = Screen_("Equip", true);
            Header(equip, "Équipement", out walletEquip, true);
            equipTabs = UIKit.Rect("Tabs", equip).At(.5f, 1, new Vector2(0, -200), new Vector2(1040, 100));
            var h = equipTabs.gameObject.AddComponent<HorizontalLayoutGroup>(); h.spacing = 10; h.childControlWidth = h.childControlHeight = true; h.childForceExpandWidth = true;
            equipList = Body(equip, 320, 0);
        }

        void RenderEquip()
        {
            walletEquip.text = Wallet();
            UIKit.Clear(equipTabs);
            foreach (var s in GameData.Equip)
            {
                var id = s.id;
                UIKit.Button(equipTabs, s.label, eqTab == id ? Pal.Gold : Pal.Panel2, () => { eqTab = id; RenderEquip(); }, 32, eqTab == id ? Pal.Bg : Pal.Text);
            }
            UIKit.Clear(equipList);
            foreach (var it in GameData.Slot(eqTab).items)
            {
                string key = eqTab + ":" + it.id; bool owned = P.ownedEq.Contains(key), on = P.Eq(eqTab) == it.id;
                var row = Row(equipList, it.name, it.desc);
                var item = it; var slot = eqTab;
                var b = UIKit.Button(row, on ? "Équipé" : owned ? "Équiper" : it.price + " $", on ? Pal.Ok : owned ? Pal.Line : Pal.Gold, () =>
                {
                    if (!P.ownedEq.Contains(key)) { if (P.dollars < item.price) { Banner("Pas assez de dollars", "bad", 1.2f); return; } P.dollars -= item.price; P.ownedEq.Add(key); }
                    P.SetEq(slot, item.id); P.Save(); RenderEquip(); if (slot == "wall") arena.RebuildWalls();
                }, 34, !owned && !on ? Pal.Bg : Pal.Text);
                PlaceRowButton(b);
            }
        }

        // ---------------- Shop ----------------
        void BuildShop()
        {
            shop = Screen_("Shop", true);
            Header(shop, "Boutique", out walletShop, true);
            shopList = Body(shop, 210, 0);
        }

        void RenderShop()
        {
            walletShop.text = Wallet();
            UIKit.Clear(shopList);
            foreach (var it in GameData.Shop)
            {
                int have = it.cons != null ? P.Cons(it.cons) : P.Stock(it.ammo);
                var row = Row(shopList, it.name, $"{it.desc} · tu en as {have}");
                var item = it;
                PlaceRowButton(UIKit.Button(row, it.price + " $", Pal.Gold, () =>
                {
                    if (P.dollars < item.price) { Banner("Pas assez de dollars", "bad", 1.2f); return; }
                    P.dollars -= item.price;
                    if (item.cons != null) P.SetCons(item.cons, P.Cons(item.cons) + item.n); else P.SetStock(item.ammo, P.Stock(item.ammo) + item.n);
                    P.Save(); RenderShop();
                }, 34, Pal.Bg));
            }
            var inj = Row(shopList, "Injection d'urgence", $"+100 PV sous 20 PV · récompense de ligue · tu en as {P.Cons("injection")}");
            var bi = UIKit.Button(inj, "Ligues", Pal.Panel, null, 34); bi.interactable = false; PlaceRowButton(bi);
            var conv = Row(shopList, "Convertir 10 diamants", "en 120 $");
            PlaceRowButton(UIKit.Button(conv, "10 diamants", Pal.Gem, () =>
            {
                if (P.diamonds < 10) { Banner("Pas assez de diamants", "bad", 1.2f); return; }
                P.diamonds -= 10; P.dollars += 120; P.Save(); RenderShop();
            }, 32, Pal.Bg));
            var ad = Row(shopList, "Pub récompensée", "+40 $ (simulée pour l'instant)");
            PlaceRowButton(UIKit.Button(ad, "Voir", Pal.Gold, () => { P.dollars += 40; P.Save(); RenderShop(); }, 34, Pal.Bg));
        }

        // ---------------- Locker (cosmetics) ----------------
        void BuildLocker()
        {
            locker = Screen_("Locker", false);
            var bg = UIKit.Box(locker, Pal.Bg, "Bg", false);
            bg.rectTransform.anchorMin = Vector2.zero; bg.rectTransform.anchorMax = new Vector2(1, .62f); bg.rectTransform.offsetMin = bg.rectTransform.offsetMax = Vector2.zero;
            var topShade = UIKit.Box(locker, new Color(.06f, .07f, .1f, .8f), "TopBg", false);
            topShade.rectTransform.anchorMin = new Vector2(0, 1); topShade.rectTransform.anchorMax = new Vector2(1, 1); topShade.rectTransform.pivot = new Vector2(.5f, 1);
            topShade.rectTransform.sizeDelta = new Vector2(0, 190); topShade.rectTransform.anchoredPosition = Vector2.zero;
            Header(locker, "Vestiaire", out walletLocker, true);
            lockerTabs = UIKit.Rect("Tabs", locker);
            lockerTabs.anchorMin = new Vector2(0, .62f); lockerTabs.anchorMax = new Vector2(1, .62f); lockerTabs.pivot = new Vector2(.5f, 1);
            lockerTabs.sizeDelta = new Vector2(-40, 190); lockerTabs.anchoredPosition = new Vector2(0, -10);
            var g = lockerTabs.gameObject.AddComponent<GridLayoutGroup>(); g.cellSize = new Vector2(250, 84); g.spacing = new Vector2(10, 10);
            g.childAlignment = TextAnchor.UpperCenter;
            var holder = UIKit.Rect("List", locker);
            holder.anchorMin = Vector2.zero; holder.anchorMax = new Vector2(1, .62f); holder.offsetMin = Vector2.zero; holder.offsetMax = new Vector2(0, -205);
            lockerList = UIKit.ScrollList(holder);
        }

        void RenderLocker()
        {
            walletLocker.text = Wallet();
            UIKit.Clear(lockerTabs);
            foreach (var tab in GameData.CosTabs)
            {
                var id = tab[0];
                UIKit.Button(lockerTabs, tab[1], cosTab == id ? Pal.Gold : Pal.Panel2, () => { cosTab = id; RenderLocker(); }, 30, cosTab == id ? Pal.Bg : Pal.Text);
            }
            UIKit.Clear(lockerList);
            foreach (var it in GameData.Cos.FindAll(c => c.cat == cosTab))
            {
                bool owned = P.owned.Contains(it.id);
                bool on = it.cat == "emote" ? owned : P.Cos(it.cat) == it.id;
                string price = it.gems ? it.price + " diamants" : it.price + " $";
                string label = it.cat == "emote" ? (owned ? "Débloquée" : price) : on ? "Équipé" : owned ? "Équiper" : price;
                Color? sw = null;
                if (it.cat == "suit" && GameData.Suits.TryGetValue(it.id, out var su)) sw = su.suit;
                else if (it.cat == "gun" || it.cat == "trail") sw = it.col;
                else if (it.cat == "hole") sw = it.cols[0];
                var row = Row(lockerList, it.name, it.cat == "emote" ? "Phrase envoyée pendant le duel" : it.price == 0 ? "Gratuit" : (it.gems ? "Payant en diamants" : "Payant en dollars"), sw);
                var item = it;
                var b = UIKit.Button(row, label, on ? Pal.Ok : owned ? Pal.Line : (it.gems ? Pal.Gem : Pal.Gold), () =>
                {
                    if (!P.owned.Contains(item.id))
                    {
                        if (item.gems) { if (P.diamonds < item.price) { Banner("Pas assez de diamants", "bad", 1.2f); return; } P.diamonds -= item.price; }
                        else { if (P.dollars < item.price) { Banner("Pas assez de dollars", "bad", 1.2f); return; } P.dollars -= item.price; }
                        P.owned.Add(item.id);
                    }
                    if (item.cat != "emote") P.SetCos(item.cat, item.id);
                    P.Save(); RenderLocker();
                    if (item.cat == "suit" || item.cat == "gun")
                    {
                        var g = GameData.CosOf(P.cosGun);
                        arena.ShowHero(GameData.Suits.TryGetValue(P.cosSuit, out var s2) ? s2 : GameData.Suits["azur"], g != null ? g.col : Color.black);
                    }
                    if (item.cat == "decor") arena.RebuildWalls();
                    if (item.cat == "win") arena.SetWinAnim(item.id);
                }, 32, !owned && !on ? Pal.Bg : Pal.Text);
                PlaceRowButton(b);
            }
        }

        // ---------------- End screen ----------------
        void BuildEnd()
        {
            end = Screen_("End", false);
            var card = UIKit.Box(end, new Color(.1f, .11f, .15f, .94f), "Card");
            card.rectTransform.anchorMin = new Vector2(0, 0); card.rectTransform.anchorMax = new Vector2(1, .55f);
            card.rectTransform.offsetMin = new Vector2(20, 20); card.rectTransform.offsetMax = new Vector2(-20, 0);
            endTitle = UIKit.Label(card.transform, "", 96, Pal.Ok, TextAnchor.MiddleCenter, true);
            endTitle.rectTransform.At(.5f, 1, new Vector2(0, -20), new Vector2(1000, 130));
            endRewards = UIKit.Label(card.transform, "", 40, Pal.Text);
            endRewards.rectTransform.At(.5f, 1, new Vector2(0, -150), new Vector2(1000, 60));
            endStats = UIKit.Label(card.transform, "", 34, Pal.Muted, TextAnchor.UpperLeft);
            endStats.rectTransform.Stretch(60, 220, 60, 230);
            var row = UIKit.HRow(card.transform, 20, 150);
            var rrt = (RectTransform)row.transform; rrt.anchorMin = new Vector2(0, 0); rrt.anchorMax = new Vector2(1, 0); rrt.pivot = new Vector2(.5f, 0);
            rrt.sizeDelta = new Vector2(-60, 150); rrt.anchoredPosition = new Vector2(0, 40);
            UIKit.Button(row.transform, "Menu", Pal.Panel2, ShowHome, 44);
            UIKit.Button(row.transform, "Rejouer", Pal.Me, () => StartMatch(), 48);
        }

        public void MatchEnded(EndResult r)
        {
            arena.rig = Arena.Rig.Home;
            endTitle.text = r.win ? "Victoire !" : "Défaite";
            endTitle.color = r.win ? Pal.Ok : Pal.Bot;
            endRewards.text = $"<color=#ffc83d>{(r.trophies > 0 ? "+" : "")}{r.trophies} trophées</color>    <color=#6fe39a>+{r.dollars} $</color>" + (r.leagueUp != "" ? "    <color=#7fd8ff>+20 diamants</color>" : "");
            int acc = r.myShots > 0 ? Mathf.RoundToInt(100f * r.myHits / r.myShots) : 0;
            var lines = new List<string>();
            if (r.leagueUp != "") lines.Add($"<b><color=#f1f3f8>{r.leagueUp}</color></b>");
            lines.Add($"Arène : <color=#f1f3f8>{r.arena}</color>");
            lines.Add($"Tes tirs : <color=#f1f3f8>{r.myShots} · {r.myHits} touchés ({acc} %)</color>");
            lines.Add($"Tirs à la tête : <color=#f1f3f8>{r.myHead}</color>");
            lines.Add($"Tirs du bot : <color=#f1f3f8>{r.botShots} · {r.botHits} touchés</color>");
            lines.Add($"Objets ramassés : <color=#f1f3f8>{r.picked}</color>   Dollars ramassés : <color=#f1f3f8>{r.cash} $</color>");
            lines.Add($"PV soignés : <color=#f1f3f8>{r.healed}</color>");
            endStats.text = string.Join("\n", lines);
            arena.SetWinAnim(r.win ? P.cosWin : null);
            Only(end);
        }

        // ---------------- HUD ----------------
        void BuildHud()
        {
            hud = Screen_("Hud", false);
            // top bar
            var top = UIKit.Box(hud, new Color(.06f, .07f, .1f, .82f), "Top", false);
            top.rectTransform.anchorMin = new Vector2(0, 1); top.rectTransform.anchorMax = new Vector2(1, 1); top.rectTransform.pivot = new Vector2(.5f, 1);
            top.rectTransform.sizeDelta = new Vector2(0, 230); top.rectTransform.anchoredPosition = Vector2.zero;
            SideBlock(top.transform, true, out meHp, out meBar, out meFx, out _);
            SideBlock(top.transform, false, out botHp, out botBar, out botFx, out botNameTxt);
            var timer = UIKit.Rect("Timer", top.transform).At(.5f, 1, new Vector2(0, -18), new Vector2(140, 140));
            timerRing = timer.gameObject.AddComponent<Image>(); timerRing.sprite = UIKit.Circle; timerRing.color = Pal.Line;
            var inner = UIKit.Rect("Inner", timer).Stretch(10, 10, 10, 10).gameObject.AddComponent<Image>();
            inner.sprite = UIKit.Circle; inner.color = Pal.Panel;
            timerTxt = UIKit.Label(timer, "–", 60, Pal.Text, TextAnchor.MiddleCenter, true); timerTxt.rectTransform.Stretch();
            phaseTxt = UIKit.Label(top.transform, "", 32, Pal.Muted); phaseTxt.rectTransform.At(.5f, 0, new Vector2(0, 8), new Vector2(1040, 60));

            // banner + flash
            bannerBg = UIKit.Box(hud, new Color(.03f, .04f, .06f, .88f), "Banner");
            bannerBg.rectTransform.At(.5f, 1, new Vector2(0, -250), new Vector2(980, 90));
            bannerTxt = UIKit.Label(bannerBg.transform, "", 38, Pal.Gold, TextAnchor.MiddleCenter, true); bannerTxt.rectTransform.Stretch(20, 0, 20, 0);
            bannerBg.gameObject.SetActive(false);
            flashTxt = UIKit.Label(hud, "", 130, Color.white, TextAnchor.MiddleCenter, true);
            flashTxt.rectTransform.At(.5f, .5f, new Vector2(0, 260), new Vector2(1080, 200));
            var sh = flashTxt.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, .45f); sh.effectDistance = new Vector2(0, -8);

            // crosshair
            cross = UIKit.Rect("Cross", hud).At(.5f, .5f, Vector2.zero, new Vector2(90, 90));
            cross.anchorMin = cross.anchorMax = Vector2.zero;
            var ring = cross.gameObject.AddComponent<Image>(); ring.sprite = MakeRing(); ring.color = Color.white; ring.raycastTarget = false;
            var dot = UIKit.Rect("Dot", cross).At(.5f, .5f, Vector2.zero, new Vector2(14, 14)).gameObject.AddComponent<Image>();
            dot.sprite = UIKit.Circle; dot.color = new Color(1, .2f, .2f); dot.raycastTarget = false;
            foreach (var (pos, size) in new[] { (new Vector2(0, 62), new Vector2(6, 34)), (new Vector2(0, -62), new Vector2(6, 34)), (new Vector2(62, 0), new Vector2(34, 6)), (new Vector2(-62, 0), new Vector2(34, 6)) })
            {
                var tick = UIKit.Rect("Tick", cross).At(.5f, .5f, pos, size).gameObject.AddComponent<Image>(); tick.color = Color.white; tick.raycastTarget = false;
                tick.rectTransform.pivot = new Vector2(.5f, .5f); tick.rectTransform.anchoredPosition = pos;
            }
            spread = UIKit.Rect("Spread", cross).At(.5f, .5f, Vector2.zero, new Vector2(200, 200));
            var sp = spread.gameObject.AddComponent<Image>(); sp.sprite = MakeRing(); sp.color = new Color(1, 1, 1, .45f); sp.raycastTarget = false;
            cross.gameObject.SetActive(false);

            // emotes
            var emoteBtn = UIKit.Button(hud, "Phrases", new Color(.04f, .05f, .07f, .75f), ToggleEmotes, 28);
            emoteBtn.GetComponent<RectTransform>().At(1, 1, new Vector2(-20, -360), new Vector2(170, 80));
            emotePanel = UIKit.Box(hud, new Color(.04f, .05f, .07f, .95f), "Emotes").rectTransform;
            emotePanel.At(1, 1, new Vector2(-20, -450), new Vector2(420, 0));
            var ev = UIKit.VCol(emotePanel, 10, 14); ev.childForceExpandHeight = false;
            var fit = emotePanel.gameObject.AddComponent<ContentSizeFitter>(); fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            emotePanel.gameObject.SetActive(false);

            // controls
            var ctr = UIKit.Box(hud, new Color(.06f, .07f, .1f, .88f), "Controls", false);
            ctr.rectTransform.anchorMin = new Vector2(0, 0); ctr.rectTransform.anchorMax = new Vector2(1, 0); ctr.rectTransform.pivot = new Vector2(.5f, 0);
            ctr.rectTransform.sizeDelta = new Vector2(0, 640); ctr.rectTransform.anchoredPosition = Vector2.zero;
            statusTxt = UIKit.Label(hud, "", 36, Pal.Text); statusTxt.rectTransform.At(.5f, 0, new Vector2(0, 650), new Vector2(1040, 110));
            var stSh = statusTxt.gameObject.AddComponent<Shadow>(); stSh.effectColor = new Color(0, 0, 0, .7f); stSh.effectDistance = new Vector2(2, -3);
            rowA = UIKit.Rect("RowA", ctr.transform).At(.5f, 0, new Vector2(0, 470), new Vector2(1040, 140));
            var ha = rowA.gameObject.AddComponent<HorizontalLayoutGroup>(); ha.spacing = 12; ha.childControlWidth = ha.childControlHeight = true; ha.childForceExpandWidth = true;
            rowB = UIKit.Rect("RowB", ctr.transform).At(.5f, 0, new Vector2(0, 340), new Vector2(1040, 110));
            var hb = rowB.gameObject.AddComponent<HorizontalLayoutGroup>(); hb.spacing = 12; hb.childControlWidth = hb.childControlHeight = true; hb.childForceExpandWidth = true;

            var joyRt = UIKit.Rect("Joystick", ctr.transform).At(0, 0, new Vector2(50, 30), new Vector2(290, 290));
            var joyImg = joyRt.gameObject.AddComponent<Image>(); joyImg.sprite = UIKit.Circle; joyImg.color = Pal.Panel2;
            joy = joyRt.gameObject.AddComponent<Joystick>();
            var knob = UIKit.Rect("Knob", joyRt).At(.5f, .5f, Vector2.zero, new Vector2(130, 130));
            var kImg = knob.gameObject.AddComponent<Image>(); kImg.sprite = UIKit.Circle; kImg.color = Pal.Me; kImg.raycastTarget = false;
            joy.knob = knob;
            joy.onCrouch = want => { duel.inputCrouch = want; joy.crouch = want; RefreshControls(); };
            var jl = UIKit.Label(joyRt, "bas : s'accroupir", 24, Pal.Muted); jl.rectTransform.At(.5f, 0, new Vector2(0, -36), new Vector2(300, 40));
            hintTxt = UIKit.Label(ctr.transform, "Glisse le doigt sur le mur d'en face pour viser", 30, Pal.Muted);
            hintTxt.rectTransform.At(0, 0, new Vector2(50, 90), new Vector2(440, 200));

            mainBtn = UIKit.Button(ctr.transform, "PRÊT", Pal.Bot, () => duel.MainAction(), 64);
            mainBtn.GetComponent<RectTransform>().At(1, 0, new Vector2(-50, 70), new Vector2(460, 220));

            var quit = UIKit.Button(hud, "Quitter", new Color(.04f, .05f, .07f, .75f), ShowHome, 26);
            quit.GetComponent<RectTransform>().At(0, 1, new Vector2(20, -360), new Vector2(150, 70));
        }

        void SideBlock(Transform parent, bool me, out Text hp, out RectTransform bar, out Text fx, out Text name)
        {
            float ax = me ? 0 : 1;
            var blk = UIKit.Rect(me ? "Me" : "Bot", parent).At(ax, 1, new Vector2(me ? 24 : -24, -24), new Vector2(400, 150));
            name = UIKit.Label(blk, me ? "TOI" : "BOT", 34, Pal.Text, me ? TextAnchor.UpperLeft : TextAnchor.UpperRight, true);
            name.rectTransform.Stretch(0, 90, 0, 0);
            hp = UIKit.Label(blk, "100", 34, Pal.Text, me ? TextAnchor.UpperRight : TextAnchor.UpperLeft, true);
            hp.rectTransform.Stretch(0, 90, 0, 0);
            var back = UIKit.Box(blk, Pal.C("#2a2f3d"), "BarBg");
            back.rectTransform.anchorMin = new Vector2(0, .5f); back.rectTransform.anchorMax = new Vector2(1, .5f); back.rectTransform.sizeDelta = new Vector2(0, 30); back.rectTransform.anchoredPosition = new Vector2(0, 0);
            var fill = UIKit.Box(back.transform, me ? Pal.C("#58a0ff") : Pal.C("#ff6e62"), "Fill");
            bar = fill.rectTransform; bar.anchorMin = new Vector2(me ? 0 : 1, 0); bar.anchorMax = new Vector2(me ? 1 : 1, 1); bar.pivot = new Vector2(me ? 0 : 1, .5f);
            bar.anchorMin = new Vector2(me ? 0 : 0, 0); bar.anchorMax = new Vector2(1, 1); bar.offsetMin = bar.offsetMax = Vector2.zero;
            fx = UIKit.Label(blk, "", 26, Pal.Gold, me ? TextAnchor.LowerLeft : TextAnchor.LowerRight, true);
            fx.rectTransform.Stretch(0, 0, 0, 100);
        }

        static Sprite ring;
        static Sprite MakeRing()
        {
            if (ring != null) return ring;
            const int S = 128; float R = S / 2f;
            var t = new Texture2D(S, S, TextureFormat.RGBA32, false);
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++) for (int x = 0; x < S; x++)
                {
                    float d = Mathf.Sqrt((x + .5f - R) * (x + .5f - R) + (y + .5f - R) * (y + .5f - R));
                    float a = Mathf.Clamp01(1 - Mathf.Abs(d - (R - 6)) / 3f);
                    px[y * S + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            t.SetPixels32(px); t.Apply();
            ring = Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(.5f, .5f));
            return ring;
        }

        void StartMatch()
        {
            sfx.Play("tick", 0); // unlock audio on iOS on the first tap
            Only(hud);
            emotePanel.gameObject.SetActive(false);
            duel.StartMatch();
            arena.SetupMatch();
            arena.SetWinAnim(null);
            botNameTxt.text = "BOT · " + duel.botName;
            joy.crouch = false;
            RefreshControls();
        }

        // ---------------- Controls ----------------
        public void ControlsChanged() => RefreshControls();

        void RefreshControls()
        {
            if (duel.me == null) return;
            var m = duel.Mode; var me = duel.me;
            UIKit.Clear(rowA); UIKit.Clear(rowB);
            var gad = GameData.EqItem("gadget", me.eq.gadget);
            if (m == Mode.MyHide)
            {
                joy.crouch = duel.inputCrouch;
                Chip(rowA, duel.inputCrouch ? "Accroupi" : "Debout", "changer", true, false, () => { duel.inputCrouch = !duel.inputCrouch; joy.crouch = duel.inputCrouch; RefreshControls(); });
                if (gad.id != "none")
                    Chip(rowA, gad.name, gad.id == "sensor" ? "pendant ton tir" : "×" + me.gadgetUses, me.gadgetUses > 0 && gad.id != "sensor", false, duel.UseGadget);
                else Chip(rowA, "Pas de gadget", "voir Équipement", false, false, null);
                ConsChip("capsule", "Capsule +25", me.Cons("capsule"));
                ConsChip("kit", "Trousse +50", me.kitUsed ? 0 : me.Cons("kit"));
                ConsChip("injection", "Injection +100", me.hp < 20 ? me.Cons("injection") : 0);
            }
            else
            {
                bool can = m == Mode.MyShoot;
                foreach (var w in GameData.WeaponOrder)
                {
                    var wd = GameData.Weapons[w]; int n = duel.WeaponAmmo(me, w);
                    string ws = w;
                    Chip(rowA, wd.name, w == "pistol" ? "∞" : n.ToString(), can && (w == "pistol" || n > 0), duel.weapon == w, () => { duel.weapon = ws; duel.PickAvailable(); RefreshControls(); });
                }
                foreach (var a in GameData.Weapons[duel.weapon].ammo)
                {
                    int n = me.Ammo(a); string aa = a;
                    Chip(rowB, $"{GameData.Ammo[a].name} ×{(a == "pistol" ? "∞" : n.ToString())}", null, can && (a == "pistol" || n > 0), duel.ammoSel[duel.weapon] == a, () => { duel.ammoSel[duel.weapon] = aa; RefreshControls(); }, 30);
                }
                if (gad.id == "sensor") Chip(rowB, "Capteur ×" + me.gadgetUses, null, can && me.gadgetUses > 0, false, duel.UseGadget, 30);
            }
            joy.gameObject.SetActive(m == Mode.MyHide);
            hintTxt.gameObject.SetActive(m == Mode.MyShoot);
            mainBtn.interactable = m == Mode.MyHide || m == Mode.MyShoot;
            mainBtn.Caption().text = m == Mode.MyHide ? "PRÊT" : "TIRER";
            mainBtn.GetComponent<Image>().color = m == Mode.MyHide ? Pal.Ok : Pal.Bot;
            timerRing.color = (m == Mode.MyHide || m == Mode.MyShoot) ? Pal.Me : m == Mode.Wait ? Pal.Line : Pal.Bot;
            arena.rig = m == Mode.MyShoot ? Arena.Rig.Scope : Arena.Rig.Overview;
            UpdateHP();
        }

        void ConsChip(string kind, string label, int usable)
        {
            Chip(rowB, $"{label} ×{duel.me.Cons(kind)}", null, usable > 0, false, () => duel.UseConsumable(kind), 28);
        }

        void Chip(RectTransform row, string title, string sub, bool enabled, bool on, UnityEngine.Events.UnityAction act, int size = 32)
        {
            var b = UIKit.Button(row, sub != null ? $"{title}\n<size=24><color=#97a0b3>{sub}</color></size>" : title, on ? Pal.Gold : Pal.Panel2, act, size, on ? Pal.Bg : Pal.Text);
            b.interactable = enabled;
        }

        void UpdateHP()
        {
            if (duel.me == null) return;
            meHp.text = duel.me.hp.ToString(); botHp.text = duel.bot.hp.ToString();
            SetBar(meBar, duel.me.hp / 100f, true); SetBar(botBar, duel.bot.hp / 100f, false);
            string Icons(Side s) => (s.burn > 0 ? "FEU " : "") + (s.regen > 0 ? "RÉGÉN " : "") + (s.absorb > 0 ? "GILET " : "");
            meFx.text = Icons(duel.me) + (duel.SmokeActiveForMe ? "FUMÉE" : ""); botFx.text = Icons(duel.bot);
        }

        static void SetBar(RectTransform bar, float k, bool left)
        {
            k = Mathf.Clamp01(k);
            bar.anchorMin = new Vector2(left ? 0 : 1 - k, 0); bar.anchorMax = new Vector2(left ? k : 1, 1);
            bar.offsetMin = bar.offsetMax = Vector2.zero;
        }

        // ---------------- Per frame ----------------
        void Update()
        {
            ApplySafeArea();
            float dt = Time.deltaTime;
            if (duel.InMatch)
            {
                HandleInput();
                duel.Tick(Mathf.Min(.05f, dt));
                UpdateHP();
                var m = duel.Mode;
                bool timed = (duel.phase == Phase.Hide && !duel.attIsMe) || duel.phase == Phase.Shoot;
                timerTxt.text = timed ? Mathf.CeilToInt(Mathf.Max(0, duel.timeLeft)).ToString() : duel.phase == Phase.Hide ? "…" : "–";
                timerTxt.color = timed && duel.timeLeft <= 3 ? Pal.Bad : Pal.Text;
                string r = $"Tour {duel.round} · ";
                phaseTxt.text = duel.phase == Phase.Intro ? "Le duel commence" :
                    m == Mode.MyHide ? r + "<b><color=#f1f3f8>1. Cache-toi</color></b> → 2. le bot tire" :
                    m == Mode.BotHide ? r + "<b><color=#f1f3f8>1. Le bot se cache</color></b> → 2. tu tires" :
                    m == Mode.MyShoot ? r + "1. le bot s'est caché → <b><color=#f1f3f8>2. Tire !</color></b>" :
                    m == Mode.BotShoot ? r + "1. tu t'es caché → <b><color=#f1f3f8>2. Le bot tire</color></b>" : phaseTxt.text;
                UpdateStatus(m);
                UpdateCross(m);
            }
            else if (duel.phase == Phase.End) duel.Tick(Mathf.Min(.05f, dt)); // runs the delayed end screen
            // banner / flash
            if (bannerT > 0) { bannerT -= dt; if (bannerT <= 0) bannerBg.gameObject.SetActive(false); }
            if (flashT > 0) { flashT -= dt; var c = flashTxt.color; c.a = Mathf.Clamp01(flashT / .25f); flashTxt.color = c; }
            UpdateFloats(dt);
        }

        void UpdateStatus(Mode m)
        {
            bool exp = duel.MeExposed && !duel.MeHiddenBySmoke;
            string s = "";
            if (duel.phase == Phase.Intro) s = "Le duel commence…";
            else if (m == Mode.MyHide) s = exp ? "<b><color=#ff8a80>Visible par un trou !</color></b> Déplace-toi." : duel.me.items.Exists(i => i.kind != "barrel") ? "<b>Ramasse les objets</b>, puis PRÊT" : "<b>Place-toi, puis PRÊT</b> : il ne voit pas où tu vas";
            else if (m == Mode.BotHide) s = "<b>Il se cache…</b> où va-t-il ?";
            else if (m == Mode.MyShoot) { var A = duel.CurrentAmmo; s = $"<b>{A.name}</b> · {A.desc}"; }
            else if (m == Mode.BotShoot) s = exp ? "<b><color=#ff8a80>Il te voit…</color></b>" : "<b>Il vise ton mur</b>, tu ne bouges plus";
            statusTxt.text = s;
        }

        void UpdateCross(Mode m)
        {
            bool show = m == Mode.MyShoot;
            cross.gameObject.SetActive(show);
            if (!show) return;
            var w = Arena.OnWall(false, duel.aim.x, duel.aim.y);
            var sp = arena.cam.WorldToScreenPoint(w);
            cross.anchoredPosition = ScreenToCanvas(sp);
            var A = duel.CurrentAmmo;
            float R = A.cls == AmmoClass.Explosive ? A.holeR * duel.bot.mat.expMul : A.pellets > 0 ? .74f : 0;
            spread.gameObject.SetActive(R > 0);
            if (R > 0)
            {
                var edge = arena.cam.WorldToScreenPoint(Arena.OnWall(false, duel.aim.x + R, duel.aim.y));
                float px = (ScreenToCanvas(edge) - ScreenToCanvas(sp)).magnitude * 2;
                spread.sizeDelta = new Vector2(px, px);
            }
            float pulse = 1 + Mathf.Sin(Time.time * 6) * .05f;
            cross.localScale = Vector3.one * pulse;
        }

        Vector2 ScreenToCanvas(Vector3 screen)
        {
            // cross is anchored at the bottom-left of the Hud (= safe area)
            RectTransformUtility.ScreenPointToLocalPointInRectangle(hud, screen, null, out var local);
            return local - hud.rect.min;
        }

        void HandleInput()
        {
            var m = duel.Mode;
            // keyboard (editor / desktop tests)
            if (m == Mode.MyHide && !joy.held)
            {
                float kx = (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.A) ? 1 : 0);
                duel.inputX = kx;
                if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) { duel.inputCrouch = true; RefreshControls(); }
                if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Z)) { duel.inputCrouch = false; RefreshControls(); }
            }
            else if (m == Mode.MyHide) duel.inputX = joy.x;
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) duel.MainAction();

            if (m != Mode.MyShoot) return;
            // aim: drag anywhere on the arena (not on buttons); the crosshair stays above the finger
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var t = Input.GetTouch(i);
                    if (t.phase == TouchPhase.Began && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId)) continue;
                    if (OverControls(t.position)) continue;
                    SetAim(t.position + new Vector2(0, Screen.height * .045f));
                    break;
                }
            }
            else if (Input.GetMouseButton(0))
            {
                var mp = (Vector2)Input.mousePosition;
                if (!OverControls(mp)) SetAim(mp);
            }
        }

        bool OverControls(Vector2 screen)
        {
            // bottom control panel and top bar are not aim zones
            RectTransformUtility.ScreenPointToLocalPointInRectangle(hud, screen, null, out var local);
            float y = local.y - hud.rect.min.y;
            return y < 640 || y > hud.rect.height - 230;
        }

        void SetAim(Vector2 screen)
        {
            if (!arena.ScreenToEnemyWall(screen, out var w)) return;
            duel.aim = new Vector2(Mathf.Clamp(w.x, .05f, GameData.COLS - .05f), Mathf.Clamp(w.y, .15f, GameData.WH - .05f));
        }

        // ---------------- Emotes ----------------
        void ToggleEmotes()
        {
            if (emotePanel.gameObject.activeSelf) { emotePanel.gameObject.SetActive(false); return; }
            UIKit.Clear(emotePanel);
            foreach (var c in GameData.Cos.FindAll(x => x.cat == "emote" && P.owned.Contains(x.id)))
            {
                var txt = c.name;
                UIKit.Button(emotePanel, txt, Pal.Panel2, () =>
                {
                    Say(true, txt); emotePanel.gameObject.SetActive(false);
                    if (Random.value < .4f) StartCoroutine(BotAnswer());
                }, 32).Size(90);
            }
            emotePanel.gameObject.SetActive(true);
        }

        System.Collections.IEnumerator BotAnswer()
        {
            yield return new WaitForSeconds(1.1f);
            Say(false, GameData.BotLines[Random.Range(0, GameData.BotLines.Length)]);
        }

        // ---------------- IDuelView ----------------
        public void Banner(string text, string kind, float seconds)
        {
            bannerTxt.text = text;
            bannerTxt.color = kind == "good" ? Pal.Ok : kind == "bad" ? Pal.Bad : Pal.Gold;
            bannerBg.gameObject.SetActive(true);
            bannerBg.transform.SetParent(Current(), false);
            bannerT = seconds;
        }

        RectTransform Current()
        {
            foreach (var x in new[] { hud, home, equip, shop, locker, end }) if (x.gameObject.activeSelf) return x;
            return hud;
        }

        public void Flash(string text, Color color)
        {
            flashTxt.text = text; color.a = 1; flashTxt.color = color; flashT = .95f;
        }

        public void FloatText(bool mySide, string text, Color color, float x, float y)
        {
            var t = UIKit.Label(floatLayer, text, 44, color, TextAnchor.MiddleCenter, true);
            t.rectTransform.sizeDelta = new Vector2(500, 70);
            t.rectTransform.anchorMin = t.rectTransform.anchorMax = Vector2.zero;
            var o = t.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0, 0, 0, .7f); o.effectDistance = new Vector2(3, -3);
            floats.Add((t, arena.WorldOfText(mySide, x, y), 1.3f, 1.3f));
        }

        public void Say(bool me, string text)
        {
            for (int i = bubbles.Count - 1; i >= 0; i--) if (bubbles[i].me == me) { Destroy(bubbles[i].t.transform.parent.gameObject); bubbles.RemoveAt(i); }
            var bg = UIKit.Box(floatLayer, Color.white, "Bubble");
            bg.rectTransform.anchorMin = bg.rectTransform.anchorMax = Vector2.zero; bg.rectTransform.sizeDelta = new Vector2(420, 80);
            var t = UIKit.Label(bg.transform, text, 34, Pal.C("#111111"), TextAnchor.MiddleCenter, true); t.rectTransform.Stretch(10, 0, 10, 0);
            bubbles.Add((t, me, 2.2f));
        }

        void UpdateFloats(float dt)
        {
            for (int i = floats.Count - 1; i >= 0; i--)
            {
                var f = floats[i]; f.life -= dt;
                if (f.life <= 0 || duel.phase == Phase.Home) { Destroy(f.t.gameObject); floats.RemoveAt(i); continue; }
                var w = f.w + new Vector3(0, (f.max - f.life) * .4f, 0);
                var sp = arena.cam.WorldToScreenPoint(w);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(floatLayer, sp, null, out var local);
                f.t.rectTransform.anchoredPosition = local - floatLayer.rect.min;
                var c = f.t.color; c.a = Mathf.Clamp01(f.life / f.max * 1.5f); f.t.color = c;
                floats[i] = f;
            }
            for (int i = bubbles.Count - 1; i >= 0; i--)
            {
                var b = bubbles[i]; b.life -= dt;
                if (b.life <= 0 || duel.me == null || duel.phase == Phase.Home) { Destroy(b.t.transform.parent.gameObject); bubbles.RemoveAt(i); continue; }
                var side = b.me ? duel.me : duel.bot;
                var w = b.me ? Arena.Wall(side.x, side.crouch ? 1.4f : .2f, Arena.ME_Z) : Arena.Wall(GameData.COLS / 2f, -.6f, Arena.EN_Z);
                var sp = arena.cam.WorldToScreenPoint(w);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(floatLayer, sp, null, out var local);
                ((RectTransform)b.t.transform.parent).anchoredPosition = local - floatLayer.rect.min;
                bubbles[i] = b;
            }
        }

        public void Shot(ShotInfo s) => arena.OnShot(s);
        public void WallsChanged() { if (duel.me != null) arena.RebuildWalls(); }
        public void Barrel(bool mySide, float x) { arena.OnBarrel(mySide, x); sfx.Play("boom"); }
        public void Smoke(bool mySide) => arena.OnSmoke(mySide);
        public void Sfx(string kind) => sfx.Play(kind);
        public void Vibrate()
        {
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }
    }
}
