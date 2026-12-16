using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Modding;
using UnityEngine;
using UnityExplorer;
using UnityExplorer.Inspectors;
using UnityExplorer.Inspectors.MouseInspectors;

namespace UExplorer
{
    // Wraps sinai-dev's UnityExplorer (Standalone.Mono 4.9.0) as a Modding API mod for the Hollow Knight
    // versions whose Modding API generation predates the modern one: the Mod base class here has no
    // settings/preload surface and no HookGen'd On.* wrappers for third-party assemblies, so the mouse
    // inspector fix is a Harmony prefix instead of an On.UnityExplorer hook. Unity Explorer itself is
    // created lazily, on F7, exactly as upstream does.
    public class UExplorer : Mod
    {
        public override string GetVersion() => typeof(ExplorerStandalone).Assembly.GetName().Version.ToString();

        private GameObject UEobject;
        internal static UExplorer Instance;
        private bool isInitialized = false;
        private static Harmony harmony;
        private static MethodInfo onHitGameObject;

        public override void Initialize()
        {
            Instance = this;
            if (UEobject == null)
            {
                UEobject = new GameObject("Unity Explorer Silent Object");
                GameObject.DontDestroyOnLoad(UEobject);
                UEobject.AddComponent<KeyboardMono>();
            }
        }

        internal void InitExplorer()
        {
            if (!isInitialized)
            {
                isInitialized = true;
                ExplorerStandalone.CreateInstance();
                ExplorerStandalone.OnLog += OnLog;
                PatchWorldInspector();
            }
        }

        // Hollow Knight is a 2D game: Unity Explorer's own mouse inspector raycasts in 3D and so never hits
        // anything, so its world probe is replaced by a 2D overlap test at the cursor.
        private static void PatchWorldInspector()
        {
            try
            {
                harmony = new Harmony("io.github.uexplorer");
                onHitGameObject = AccessTools.Method(typeof(WorldInspector), "OnHitGameObject", new[] { typeof(GameObject) });
                MethodInfo target = AccessTools.Method(typeof(WorldInspector), nameof(WorldInspector.UpdateMouseInspect), new[] { typeof(Vector2) });
                harmony.Patch(target, prefix: new HarmonyMethod(typeof(UExplorer), nameof(UpdateMouseInspectPrefix)));
            }
            catch (Exception e)
            {
                Instance.LogError("Could not patch the world inspector for 2D: " + e);
            }
        }

        private static bool UpdateMouseInspectPrefix(WorldInspector __instance)
        {
            var cam = Camera.main;
            if (cam == null)
            {
                MouseInspector.Instance.StopInspect();
                return false;
            }

            var mousePos = Input.mousePosition;
            mousePos.z = cam.WorldToScreenPoint(Vector3.zero).z;
            var worldPos = cam.ScreenToWorldPoint(mousePos);
            var hits = Physics2D.OverlapPointAll(worldPos, Physics2D.AllLayers);
            var hit = hits.FirstOrDefault(x => x.transform.position.z > 0) ?? hits.LastOrDefault();
            if (hit == null)
            {
                __instance.ClearHitData();
            }
            else
            {
                onHitGameObject.Invoke(__instance, new object[] { hit.gameObject });
            }

            return false;
        }

        private void OnLog(string message, LogType logType)
        {
            string prefix = "[Explorer] ";
            switch (logType)
            {
                case LogType.Assert:
                    LogFine(prefix + message);
                    break;
                case LogType.Error:
                    LogError(prefix + message);
                    break;
                case LogType.Exception:
                    LogDebug(prefix + message);
                    break;
                case LogType.Log:
                    Log(prefix + message);
                    break;
                case LogType.Warning:
                    LogWarn(prefix + message);
                    break;
            }
        }
    }
}
