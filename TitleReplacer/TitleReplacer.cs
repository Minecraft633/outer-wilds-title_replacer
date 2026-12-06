using OWML.ModHelper;
using OWML.Common;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;
using System;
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
            var logopath = ModHelper.Config.GetSettingsValue<string>("Path to logo");

            //code stolen from new horizons lol
            if (scene.name != "TitleScreen") return;

            ModHelper.Console.WriteLine("TitleScreen loaded", MessageType.Info);

            var logo = ModHelper.Assets.GetTexture(logopath);
            var animRenderer = GameObject.FindObjectOfType<TitleAnimRenderer>();
            var retexturedLogoMaterial = GameObject.Instantiate(animRenderer._logoMaterial);
            retexturedLogoMaterial.mainTexture = logo;
            animRenderer._logoMaterial = retexturedLogoMaterial;
            animRenderer.Awake();
        }
    }
}