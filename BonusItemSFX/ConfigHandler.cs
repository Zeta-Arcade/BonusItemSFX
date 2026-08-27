using BepInEx.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace BonusItemSFX
{
    internal class ConfigHandler : MonoBehaviour
    {
        public static ConfigEntry<bool> debugMode;
        public static ConfigEntry<bool> useValueThreshold;
        public static ConfigEntry<int> valueThreshold;
        public static ConfigEntry<string> itemWhitelist;
        public static ConfigEntry<bool> whitelistIgnoresThreshold;
        public static ConfigEntry<bool> whitelistOnly;
        public static ConfigEntry<float> SFXCooldown;
        public static void Init(ConfigFile config)
        {
            debugMode = config.Bind<bool>("Debugging", "Print Debug Info", false, "If true, prints debug info into the log, namely telling you the 'Item name' of every last item collected in the ship, useful for the Whitelist or for the SoundAPI condition.");
            useValueThreshold = config.Bind<bool>("Value Threshold", "Use Value Threshold?", true, "If true, items must be at the threshold's value or higher to trigger the special sound effect when collected.");
            valueThreshold = config.Bind<int>("Value Threshold", "Value Threshold", 250, "If 'Use Value Threshold' is enabled, then items must be this value or higher to trigger the special sound effect when collected.");
            itemWhitelist = config.Bind<string>("Item Whitelist", "Whitelist", "Apparatus,Upturned Apparatus,Demonic Painting,Majora's Mask,Bozo-Apparatus,Haunted apparatus,Pink Apparatus,Plasma apparatus,Red Apparatus,Team Purple Apparatus,Green Team Apparatus,Toxic Apparatus,Baboon Hawk Head", "A comma seperated list of items to play sound effects for when collected, depending on the other settings.");
            whitelistIgnoresThreshold = config.Bind<bool>("Item Whitelist", "Whitelist ignores threshold?", true, "If true, any items in the whitelist will trigger the sound when collected, regardless of value. If false, items in the whitelist must also reach the value requirement to play a sound (if 'Use Value Threshold' is enabled)");
            whitelistOnly = config.Bind<bool>("Item Whitelist", "Whitelist Only", false, "If true, ONLY items in the whitelist can trigger a sound effect. If false, the whitelist is just used to bypass the Value Threshold, meaning any items collected above the Value Threshold can trigger a sound still. Disabling this AND disabling the Value Threshold (or making it 0) will mean ANY item collected will play the sound effect, as there is no filter!!");
            SFXCooldown = config.Bind<float>("Sound", "SFX Cooldown", 2f, "The cooldown between sound effects to prevent them overlapping (Useful if you collect many high-value items at once, like with the Cruiser). Set to 0 if you don't want any cooldown!");
        }
    }
}
