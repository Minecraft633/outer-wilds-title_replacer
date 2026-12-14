using HarmonyLib;
using OWML.Common;
using OWML.ModHelper;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace TitleReplacer
{
    [HarmonyPatch]
    public class TitleReplacer : ModBehaviour
    {
        static IModHelper helper;

        private void Start()
        {
            helper = ModHelper;
            new Harmony("TitleReplacer").PatchAll(Assembly.GetExecutingAssembly());
            ModHelper.Console.WriteLine("TitleReplacer loaded!", MessageType.Info);
            var anim = FindObjectOfType<TitleAnimRenderer>(); // while they are out partying btw
            if (anim != null)
            {
                RemoveTitleBuffer(); // ahhh almost almost
                AccessTools.Method(typeof(TitleAnimRenderer), "Awake").Invoke(anim, null);
            }
        }

        static void RemoveTitleBuffer()
        {
            var cam = Camera.main;

            foreach (var buf in cam.GetCommandBuffers(CameraEvent.AfterEverything)
                   .Where(b => b.name == "AnimatedTitleUI").ToArray())
                cam.RemoveCommandBuffer(CameraEvent.AfterEverything, buf);
        }

        static bool IsStatic()
        {
            return helper.Config.GetSettingsValue<bool>("Static logo (If your logo doesn't match the current Outer Wilds logo)");
        }

        static Texture2D GetLogo()
        {
            return helper.Assets.GetTexture(helper.Config.GetSettingsValue<string>("Path to logo"));
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(TitleAnimRenderer), "Awake")]
        static void BeforeAwake(ref Material ____logoMaterial)
        {
            if (IsStatic()) return;

            ____logoMaterial = GameObject.Instantiate(____logoMaterial);
            ____logoMaterial.mainTexture = GetLogo();
        }
        //world peace vs world war ahh functions
        [HarmonyPostfix]
        [HarmonyPatch(typeof(TitleAnimRenderer), "Awake")]
        static void AfterAwake(TitleAnimRenderer __instance, CanvasGroup ____logoGroup)
        {
            if (!IsStatic()) return;

            var tex = GetLogo();
            RemoveTitleBuffer();

            foreach (var r in __instance.GetComponentsInChildren<SkinnedMeshRenderer>()) r.enabled = false; // you shall be killed number 2

            var go = new GameObject("CustomLogo", typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(____logoGroup.transform, false); // hii guys i am the logo i surely didn't kill the old one
            var img = go.GetComponent<RawImage>();
            img.texture = tex;
            img.raycastTarget = false;

            var rt = (RectTransform)go.transform; // boring ahh positions code
            float width = 500f;
            float height = width * tex.height / tex.width;
            rt.anchorMin = rt.anchorMax = new Vector2(0.195f, 0.77f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(width, height);
            rt.anchoredPosition = Vector2.zero;
        }
    }
}
