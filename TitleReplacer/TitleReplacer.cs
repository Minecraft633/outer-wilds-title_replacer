using OWML.Common;
using OWML.ModHelper;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TitleReplacer
{
    public class TitleReplacer : ModBehaviour
    {
        private TitleAnimationController gfxController;

        private void Start()
        {
            ModHelper.Console.WriteLine($"TitleReplacer loaded!", MessageType.Info);
            SceneManager.sceneLoaded += OnSceneLoaded;

            //TitleScreen is already open
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "TitleScreen") return;

            var tex = ModHelper.Assets.GetTexture(ModHelper.Config.GetSettingsValue<string>("Path to logo"));
            var anim = GameObject.FindObjectOfType<TitleAnimRenderer>();
            var staticlogo = ModHelper.Config.GetSettingsValue<bool>("Is logo static? (Use if your logo doesn't match the current Outer Wilds logo)");
            var cam = Camera.main;

            if (staticlogo)
            {
                foreach (var buf in cam.GetCommandBuffers(CameraEvent.AfterEverything)
                       .Where(b => b.name == "AnimatedTitleUI").ToArray())
                    cam.RemoveCommandBuffer(CameraEvent.AfterEverything, buf); // kill that boy

                foreach (var r in anim.GetComponentsInChildren<SkinnedMeshRenderer>()) r.enabled = false;

                var go = new GameObject("CustomLogo", typeof(RectTransform), typeof(RawImage));
                go.transform.SetParent(anim._logoGroup.transform, false);
                var img = go.GetComponent<RawImage>();
                img.texture = tex;
                img.raycastTarget = false;

                var rt = (RectTransform)go.transform;
                float width = 500f;
                float height = width * tex.height / tex.width;
                rt.anchorMin = rt.anchorMax = new Vector2(0.195f, 0.77f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(width, height);
                rt.anchoredPosition = Vector2.zero;
            }
            else
            {
                var animRenderer = GameObject.FindObjectOfType<TitleAnimRenderer>();
                var retexturedLogoMaterial = GameObject.Instantiate(animRenderer._logoMaterial);

                animRenderer._logoMaterial = retexturedLogoMaterial;
                retexturedLogoMaterial.mainTexture = tex;
                //insert wait until title here
                animRenderer.Awake();
            }
        }
    }
}
