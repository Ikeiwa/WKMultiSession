using System;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using WKMultiSession.Resources;

namespace WKMultiSession.Core;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
public class PluginEntry : BaseUnityPlugin
{
    private void Awake()
    {
        ModLogger.InitLog(Logger);
        ModConfig.InitConfig(Config);
        ModResources.InitResources();
        
        new Harmony(PluginInfo.PLUGIN_GUID).PatchAll();
        ModLogger.Info($"Plugin {PluginInfo.PLUGIN_GUID} is loaded!");
    }
}
