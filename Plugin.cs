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
    [BepInPlugin("conq.repoqol", "RepoCustomMenuMusic", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static AudioClip MEMEMUSIC  = null;
        private void Awake()
        {
            var harmony = new Harmony("conq.repoqol");
            harmony.Patch(AccessTools.Method(typeof(ConstantMusic),"Setup"),null, new HarmonyMethod(AccessTools.Method(typeof(ConstantMusicPatch), "Postfix")));
            //AssetBundleCreateRequest modResourceRequest = AssetBundle.LoadFromFileAsync(Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "/BepInEx/plugins/repomemes/repomemes.bundle"));
            //modResourceRequest.completed += (asyncReq) =>
            //{
            //    AssetBundle.GetAllLoadedAssetBundles().ToList()[0].
            //};
            var a = GetMeme();
            a.GetAwaiter().OnCompleted(() =>
            {
                MEMEMUSIC = a.Result;
            });


        }

        private static async Task<AudioClip> GetMeme()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "/BepInEx/plugins/CustomMenuMusic/menumusic.txt");
            string uri = "";
            try
            {
                uri = File.ReadAllText(path);
            }
            catch 
            {
                uri = "https://lambda.vgmtreasurechest.com/soundtracks/minecraft/bgdvvqqi/1-18.%20Sweden.mp3";
            }

            UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.MPEG);
            UnityWebRequestAsyncOperation sendWeb = www.SendWebRequest();

            while (!sendWeb.isDone)
            {
                await Task.Yield();
            }

            if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError || www.result == UnityWebRequest.Result.DataProcessingError)
            {
                Debug.Log("Error downloading new menu music!! :c");
                return null;
            }
            AudioClip music = DownloadHandlerAudioClip.GetContent(www);
            return music;
        }

    }


    public class ConstantMusicPatch : HarmonyPatch
    {
        public static MethodInfo TargetMethod()
        {
            return typeof(ConstantMusic).GetMethod("Setup");
        }

        [HarmonyPostfix]
        public static void Postfix(ref AudioClip ___clip, ref AudioSource ___audioSource)
        {
            if (___clip == null || ___audioSource == null) return;
            if (___clip.name == "msc main menu")
            {
                if(Plugin.MEMEMUSIC != null)
                {
                    ___clip = Plugin.MEMEMUSIC;
                    ___audioSource.clip = Plugin.MEMEMUSIC;
                }
                else
                    ___audioSource.mute = true;
            }
            else
                ___audioSource.mute = false;
        }
    }

}
