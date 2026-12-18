using HarmonyLib;
using WKMultiSession.Behaviors;
using WKMultiSession.Core;

namespace WKMultiSession.Patches;

[HarmonyPatch(typeof(UI_GamemodeScreen_Panel), nameof(UI_GamemodeScreen_Panel.Initialize))]
public static class Patch_UIGamemodeScreenPanel_Initialize
{
    [HarmonyPostfix]
    public static void Postfix(UI_GamemodeScreen_Panel __instance, UI_GamemodeScreen gS)
    {
        if (__instance.GetComponentInChildren<SessionPanel>()) return;
        
        SessionPanel.CreatePanel(__instance, gS);
    }
}