using OWML.ModHelper;
using OWML.Common;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;
using System;

namespace TitleReplacer
{
    public class TitleReplacer : ModBehaviour
    {
        private TitleAnimationController gfxController;

        private void Start()
        {
            var logopath = ModHelper.Config.GetSettingsValue<string>("Path to logo");
            ModHelper.Console.WriteLine($"TitleReplacer loaded", MessageType.Info);
            SceneManager.sceneLoaded += OnSceneLoaded;

            //TitleScreen is already open
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (gfxController != null) gfxController.OnTitleLogoAnimationComplete -= OnTitleLogoAnimationComplete;
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {   
            //code stolen from new horizons lol
            if (scene.name != "TitleScreen") return;

            ModHelper.Console.WriteLine("TitleScreen loaded", MessageType.Info);

            var logo = ImageUtilities.TintImage(ImageUtilities.GetTexture(Main.Instance, logopath));
            var animRenderer = GameObject.FindObjectOfType<TitleAnimRenderer>();
            var colouredLogoMaterial = GameObject.Instantiate(animRenderer._logoMaterial).Rename("MENU_OuterWildsLogoANIM_mat_Coloured");
            colouredLogoMaterial.mainTexture = logo;
            animRenderer._logoMaterial = colouredLogoMaterial;
            animRenderer.Awake();
        }
    }
}
