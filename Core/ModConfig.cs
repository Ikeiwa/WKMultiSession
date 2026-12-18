using BepInEx.Configuration;
using UnityEngine;

namespace WKMultiSession.Core;

public static class ModConfig
{
    private static ConfigFile _config;
    
    public static void InitConfig(ConfigFile config)
    {
        _config = config;
    }
}