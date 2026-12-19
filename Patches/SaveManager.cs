using System.IO;
using HarmonyLib;
using Newtonsoft.Json;
using WKMultiSession.Core;

namespace WKMultiSession.Patches;

[HarmonyPatch(typeof(CL_SaveManager), nameof(CL_SaveManager.SaveSessionToFile))]
public static class Patch_CLSaveManager_SaveSessionToFile
{
    [HarmonyPrefix]
    public static void Prefix(CL_SaveManager.SessionSave data, ref string fileName)
    {
        var session = SessionManager.GetSession(fileName);
        fileName = $"{fileName}#{session}#";
        
        ShipmatesIO.CreateDirectory(Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/"));
        string path = Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/" + fileName + "-save.session.json");

        var sessionInfos = new SessionManager.SessionInfos(data);
        File.WriteAllText(path, JsonConvert.SerializeObject(sessionInfos));
    }
}

[HarmonyPatch(typeof(CL_SaveManager), nameof(CL_SaveManager.LoadSessionFromFile))]
public static class Patch_CLSaveManager_LoadSessionFromFile
{
    [HarmonyPrefix]
    public static void Prefix(ref string fileName)
    {
        var session = SessionManager.GetSession(fileName);
        string customFileName = $"{fileName}#{session}#";

        if (session == SessionManager.DefaultSession)
        {
            ShipmatesIO.CreateDirectory(Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/"));
            string defaultPath = Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/" + fileName + "-save.session");
            string customPath = Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/" + customFileName + "-save.session");

            if (!File.Exists(customPath) && File.Exists(defaultPath))
            {
                File.Copy(defaultPath, customPath);
            }
        }
        
        fileName = customFileName;
    }
}

[HarmonyPatch(typeof(CL_SaveManager), "DeleteSessionSave")]
public static class Patch_CLSaveManager_DeleteSessionSave
{
    [HarmonyPrefix]
    public static void Prefix(ref string gamemodeName, ref bool hardmode)
    {
        var fileName = gamemodeName.ToLower();
        if (hardmode) fileName += "-hardmode";
        
        var session = SessionManager.GetSession(fileName);
        gamemodeName = $"{fileName}#{session}#";
        hardmode = false;
        
        ShipmatesIO.CreateDirectory(Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/"));
        string jsonPath = Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/" + gamemodeName + "-save.session.json");
        
        if(File.Exists(jsonPath))
            File.Delete(jsonPath);
        
        SessionManager.RemoveSession(fileName, session);
    }
}

[HarmonyPatch(typeof(CL_SaveManager), nameof(CL_SaveManager.GetSessionArea))]
public static class Patch_CLSaveManager_GetSessionArea
{
    [HarmonyPostfix]
    public static void Postfix(string gamemode, bool hardmode, ref string __result)
    {
        var fileName = gamemode.ToLower();
        if (hardmode) fileName += "-hardmode";
        
        var session = SessionManager.GetSession(fileName);
        if (session != SessionManager.DefaultSession)
        {
            __result = session;
        }
    }
}