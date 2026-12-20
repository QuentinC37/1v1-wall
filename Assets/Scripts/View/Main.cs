// Entry point: builds the whole game at startup, in any scene. No prefab or scene setup needed.
using UnityEngine;

namespace Wall1v1
{
    public class Main : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (FindFirstObjectByType<Main>() != null) return;
            new GameObject("1V1 WALL").AddComponent<Main>();
        }

        void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.orientation = ScreenOrientation.Portrait;
            QualitySettings.shadowDistance = 30;
            Input.multiTouchEnabled = true;

            Profile.Load();

            var cam = Camera.main;
            if (cam == null)
            {
                var cgo = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = cgo.AddComponent<Camera>();
                cgo.AddComponent<AudioListener>();
            }
            cam.nearClipPlane = .05f; cam.farClipPlane = 150;
            Look.Apply(cam);
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) l.gameObject.SetActive(false);

            var duel = new Duel();
            var arena = new GameObject("Arena").AddComponent<Arena>();
            arena.transform.SetParent(transform, false);
            var sfx = gameObject.AddComponent<Sfx>();
            var ui = gameObject.AddComponent<GameUI>();
            arena.Init(duel, cam);
            ui.Init(duel, arena, sfx);
        }
    }
}
