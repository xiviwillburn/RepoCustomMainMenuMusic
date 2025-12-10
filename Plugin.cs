using BepInEx;
using HarmonyLib;
using Photon.Voice.Unity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace SilenceMainMenuMusic
{
    [BepInPlugin("conq.repoqol.custommenumusic", "RepoCustomMenuMusic", "1.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static Plugin Instance { get; private set; }
        private int music;
        private int sfx;
        private Harmony harmony;
        private void Awake()
        {
            harmony = new Harmony("conq.repoqol.custommenumusic");
            harmony.PatchAll();
            Instance = this;
        }

        public void SoundOff()
        {
            music = DataDirector.instance.SettingValueFetch(DataDirector.Setting.MusicVolume);
            sfx = DataDirector.instance.SettingValueFetch(DataDirector.Setting.SfxVolume);
            DataDirector.instance.SettingValueSet(DataDirector.Setting.MusicVolume, 0);
            DataDirector.instance.SettingValueSet(DataDirector.Setting.SfxVolume, 0);
            Logger.LogMessage("Muting menu and sounds!");
        }

        public void SoundOn()
        {
            DataDirector.instance.SettingValueSet(DataDirector.Setting.MusicVolume, music);
            DataDirector.instance.SettingValueSet(DataDirector.Setting.SfxVolume, sfx);
            Logger.LogMessage("Unmuting menu and sounds!");
            //harmony.UnpatchSelf();
        }

        [HarmonyPatch(typeof(RunManager), nameof(RunManager.ChangeLevel))]
        public class ChangeLevelPatch : HarmonyPatch
        {
            [HarmonyPrefix]
            public static void Patch()
            {
                Plugin.Instance.SoundOn();
            }
        }

        [HarmonyPatch(typeof(RunManager), nameof(RunManager.LeaveToMainMenu))]
        public class RunManagerPatch : HarmonyPatch {
            [HarmonyPrefix] 
            public static void Patch()
            {
                Plugin.Instance.SoundOff();
            }
        }

    }

}
