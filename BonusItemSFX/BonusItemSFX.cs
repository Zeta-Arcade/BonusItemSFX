using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Unity;
using UnityEngine;
using UnityEngine.Audio;
using System.Collections;
using System.Security.Permissions;

namespace BonusItemSFX
{
    [BepInPlugin(modGUID, modName, modVersion)]
    public class BonusItemSFX : BaseUnityPlugin
    {
        private const string modGUID = "ZetaArcade.BonusItemSFX";
        private const string modName = "BonusItemSFX";
        private const string modVersion = "1.0.1";
        private Harmony harmony = new Harmony(modGUID);
        public static BepInEx.Logging.ManualLogSource Logger; //Access this elsewhere via BonusItemSFX.Logger.LogDebug($"???");
        public static BonusItemSFX Instance;
        public static AssetBundle MyCustomAssets;
        public static string LastCollectedItemName;
        public AudioClip fancyItemCollect;
        public static bool SFXOnCooldown = false;
        private Coroutine cooldownCoroutine;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            Logger = base.Logger;
            string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            MyCustomAssets = AssetBundle.LoadFromFile(Path.Combine(directoryName, "bonusitemsfx"));
            if (MyCustomAssets == null)
            {
                Logger.LogError($"Failed to load custom assets!");
                return;
            }
            fancyItemCollect = MyCustomAssets.LoadAsset<AudioClip>("Assets/zetasstuff/LuigiKeyGet.ogg");
            if (fancyItemCollect == null)
            {
                Logger.LogError($"Failed to load key get sound effect!");
            }
            ConfigHandler.Init(Config); 
            harmony.PatchAll();
            Logger.LogInfo($"Plugin is loaded!");
        }
        public void BeginSFXCooldown()
        {
            if (cooldownCoroutine != null)
            {
                StopCoroutine(cooldownCoroutine);
            }
            cooldownCoroutine = StartCoroutine(ResetCooldownAfterDelay(ConfigHandler.SFXCooldown.Value));
        }
        private IEnumerator ResetCooldownAfterDelay(float delay)
        {
            BonusItemSFX.SFXOnCooldown = true;
            yield return new WaitForSeconds(delay);
            BonusItemSFX.SFXOnCooldown = false;
        }
    }
    [HarmonyPatch(typeof(HUDManager))]
    public class HUDManagerSFXPatch
    {
        [HarmonyPatch("DisplayNewScrapFound")]
        [HarmonyPrefix]
        private static void DisplayNewScrapFoundPatch(ref HUDManager __instance)
        {
            if (__instance.itemsToBeDisplayed.Count <= 0)
            {
                return;
            }
            if (__instance.itemsToBeDisplayed[0] == null || __instance.itemsToBeDisplayed[0].itemProperties.spawnPrefab == null)
            {
                __instance.itemsToBeDisplayed.Clear();
                return;
            }
            BonusItemSFX.LastCollectedItemName = __instance.itemsToBeDisplayed[0].itemProperties.itemName;
            if (ConfigHandler.debugMode.Value)
            {
                BonusItemSFX.Logger.LogInfo($"Last collected item name is: " + __instance.itemsToBeDisplayed[0].itemProperties.itemName);
            }
            if (!BonusItemSFX.SFXOnCooldown) //Skip if sound effect should be on cooldown
            {
                if (ConfigHandler.whitelistOnly.Value) //If only items in whitelist
                {
                    if (ConfigHandler.itemWhitelist.Value != null || ConfigHandler.itemWhitelist.Value != "") //If whitelist isn't empty
                    {
                        string[] itemWhitelist = ConfigHandler.itemWhitelist.Value.Split(',').Select(s => s.Trim().ToLowerInvariant()).ToArray();
                        if (itemWhitelist.Contains(BonusItemSFX.LastCollectedItemName.ToLowerInvariant())) //If item is found in array
                        {
                            if (ConfigHandler.whitelistIgnoresThreshold.Value || !ConfigHandler.useValueThreshold.Value) //If whitelist ignores threshold or threshold is disabled
                            {
                                __instance.UIAudio.PlayOneShot(BonusItemSFX.Instance.fancyItemCollect);
                                BonusItemSFX.Instance.BeginSFXCooldown();
                            }
                            else if (__instance.itemsToBeDisplayed[0].scrapValue >= ConfigHandler.valueThreshold.Value) //If item falls into threshold range
                            {
                                __instance.UIAudio.PlayOneShot(BonusItemSFX.Instance.fancyItemCollect);
                                BonusItemSFX.Instance.BeginSFXCooldown();
                            }
                        }
                    }
                }
                else
                {
                    string[] itemWhitelist = ConfigHandler.itemWhitelist.Value.Split(',').Select(s => s.Trim().ToLowerInvariant()).ToArray();
                    if (ConfigHandler.whitelistIgnoresThreshold.Value && itemWhitelist.Contains(BonusItemSFX.LastCollectedItemName.ToLowerInvariant())) //If item is in whitelist and it should ignore threshold
                    {
                        __instance.UIAudio.PlayOneShot(BonusItemSFX.Instance.fancyItemCollect);
                        BonusItemSFX.Instance.BeginSFXCooldown();
                    }
                    else if (!ConfigHandler.useValueThreshold.Value) //If threshold is disabled anyways (At this point, basically any item will trigger it, since it doesnt have to be in the whitelist and there is no threshold!)
                    {
                        __instance.UIAudio.PlayOneShot(BonusItemSFX.Instance.fancyItemCollect);
                        BonusItemSFX.Instance.BeginSFXCooldown();
                    }
                    else if (__instance.itemsToBeDisplayed[0].scrapValue >= ConfigHandler.valueThreshold.Value) //If item falls into threshold range
                    {
                        __instance.UIAudio.PlayOneShot(BonusItemSFX.Instance.fancyItemCollect);
                        BonusItemSFX.Instance.BeginSFXCooldown();
                    }
                }
            }
        }
    }
}
