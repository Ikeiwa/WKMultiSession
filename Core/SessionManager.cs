using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using BepInEx.Bootstrap;
using Newtonsoft.Json;
using UnityEngine;

namespace WKMultiSession.Core;

public static class SessionManager
{
    public class GameModeSessions
    {
        public readonly List<string> Sessions = [];
        public string ActiveSession;
    }

    public struct SessionInfos
    {
        public string saveName;
        public string gamemode;
        public float travelDistance;
        public float gameTime;
        public bool hasCheated;
        public int roaches;

        public SessionInfos(CL_SaveManager.SessionSave save)
        {
            saveName = save.saveName;
            gamemode = save.gamemode;
            travelDistance = save.travelDistance;
            gameTime = save.gameTime;
            hasCheated = save.hasCheated;
            roaches = save.roaches;
        }
    }
    
    private static Dictionary<string, GameModeSessions> _sessions = null;
    private const string SessionsFolder = "Sessions";
    private const string ConfigFile = "active-sessions.json";
    public const string DefaultSession = "default";

    public static string GetSaveName(M_Gamemode gamemode)
    {
        return gamemode.gamemodeName.ToLower() +
               (CL_GameManager.IsHardmode() ? "-hardmode" : string.Empty);
    }

    public static bool CanSave(string saveName)
    {
        string path = Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/");
        ShipmatesIO.CreateDirectory(path);
        int saveCount = Directory.EnumerateFiles(path, $"{saveName}#*#-save.session").Count();
        
        return saveCount > 0;
    }

    public static string GetSession(string saveName)
    {
        ModLogger.Debug($"Loading session for {saveName}");
        
        if (_sessions == null)
            LoadSessions();

        if (_sessions != null && _sessions.TryGetValue(saveName, out var session))
        {
            if(!session.Sessions.Contains(session.ActiveSession))
                AddSession(saveName, session.ActiveSession);
            return session.ActiveSession;
        }

        SetSession(saveName, DefaultSession);

        return DefaultSession;
    }

    public static void SetSession(string saveName, string session)
    {
        ModLogger.Debug($"Setting session {session} for {saveName}");
        
        if (_sessions == null)
            LoadSessions();

        AddGameMode(saveName);

        _sessions[saveName].ActiveSession = session;
        SaveSessions();
    }

    public static void AddSession(string saveName, string session)
    {
        ModLogger.Debug($"Adding session {session} to {saveName}");
        
        if (string.IsNullOrWhiteSpace(session))
            return;

        session = session.ToLowerInvariant();
        
        if (_sessions == null)
            LoadSessions();

        AddGameMode(saveName);
        
        if(!_sessions[saveName].Sessions.Contains(session))
            _sessions[saveName].Sessions.Add(session);
        
        SaveSessions();
    }

    public static void RemoveSession(string saveName, string session)
    {
        ModLogger.Debug($"Removing session {session} from {saveName}");
        
        if (_sessions == null)
            LoadSessions();
        
        if(string.IsNullOrWhiteSpace(session))
            return;

        AddGameMode(saveName);
        
        ShipmatesIO.CreateDirectory(Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/"));
        string savePath = Path.Combine(ShipmatesIO.PersistentDataPath, $"Sessions/{saveName}#{session}#-save.session");
        ModLogger.Debug($"Deleting savefile {savePath}");
        
        if(File.Exists(savePath))
            File.Delete(savePath);
        
        var currentSession = _sessions[saveName];
        currentSession.Sessions.Remove(session);

        if (currentSession.ActiveSession == session || currentSession.Sessions.Count == 0)
            SetSession(saveName, DefaultSession);
        
        SaveSessions();
    }

    public static bool RenameSession(string saveName, string oldSession, string newSession)
    {
        ModLogger.Debug($"Renaming session {oldSession} to {newSession} for {saveName}");
        
        if (_sessions == null)
            LoadSessions();
        
        if(string.IsNullOrWhiteSpace(oldSession) || string.IsNullOrWhiteSpace(newSession))
            return false;
        
        AddGameMode(saveName);
        
        if(_sessions[saveName].Sessions.Contains(newSession))
            return false;

        if (!_sessions[saveName].Sessions.Contains(oldSession))
        {
            _sessions[saveName].Sessions.Add(newSession);
            return false;
        }
        
        ShipmatesIO.CreateDirectory(Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/"));
        string oldSavePath = Path.Combine(ShipmatesIO.PersistentDataPath, $"Sessions/{saveName}#{oldSession}#-save.session");
        string newSavePath = Path.Combine(ShipmatesIO.PersistentDataPath, $"Sessions/{saveName}#{newSession}#-save.session");

        if (File.Exists(oldSavePath))
        {
            if(File.Exists(newSavePath))
                File.Delete(newSavePath);
            File.Move(oldSavePath, newSavePath);
            ModLogger.Debug($"Renaming save file \n{oldSavePath}\nto\n{newSavePath}");
        }
        
        string oldSaveJsonPath = oldSavePath+".json";
        string newSaveJsonPath = newSavePath+".json";

        if (File.Exists(oldSaveJsonPath))
        {
            if(File.Exists(newSaveJsonPath))
                File.Delete(newSaveJsonPath);
            File.Move(oldSaveJsonPath, newSaveJsonPath);
            ModLogger.Debug($"Renaming save file json \n{oldSaveJsonPath}\nto\n{newSaveJsonPath}");
        }
        
        int oldSessionIndex = _sessions[saveName].Sessions.IndexOf(oldSession);
        _sessions[saveName].Sessions[oldSessionIndex] = newSession;

        if (_sessions[saveName].ActiveSession == oldSession)
            _sessions[saveName].ActiveSession = newSession;
        
        SaveSessions();

        return true;
    }

    public static List<string> ListSessions(string saveName)
    {
        if (_sessions == null)
            LoadSessions();
        
        AddGameMode(saveName);
        
        return _sessions.TryGetValue(saveName, out var sessions) ? sessions.Sessions : [];
    }

    private static void LoadSessions()
    {
        ShipmatesIO.CreateDirectory(Path.Combine(ShipmatesIO.PersistentDataPath, SessionsFolder + "/"));

        var path = Path.Combine(ShipmatesIO.PersistentDataPath, $"{SessionsFolder}/{ConfigFile}");
        if (!File.Exists(path))
            _sessions = new Dictionary<string, GameModeSessions>();

        try
        {
            _sessions = JsonConvert.DeserializeObject<Dictionary<string, GameModeSessions>>(File.ReadAllText(path));
        }
        catch
        {
            _sessions = new Dictionary<string, GameModeSessions>();
        }
    }

    public static void SaveSessions()
    {
        if (_sessions == null) return;

        var path = Path.Combine(ShipmatesIO.PersistentDataPath, $"{SessionsFolder}/{ConfigFile}");
        File.WriteAllText(path, JsonConvert.SerializeObject(_sessions));
    }

    public static SessionInfos GetSessionInfos(string saveName, string session)
    {
        ModLogger.Debug($"Getting session {session} stats for {saveName}");
        
        saveName = $"{saveName}#{session}#";
        
        ShipmatesIO.CreateDirectory(Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/"));
        string savePath = Path.Combine(ShipmatesIO.PersistentDataPath, "Sessions/" + saveName + "-save.session");
        string jsonPath = savePath + ".json";

        if (File.Exists(jsonPath))
        {
            try
            {
                return JsonConvert.DeserializeObject<SessionInfos>(File.ReadAllText(jsonPath));
            }
            catch
            {
                // ignored
            }
        }

        if (File.Exists(savePath))
        {
            byte[] array = ShipmatesIO.ReadAllBytes(savePath);
            if (array == null || array.Length == 0)
            {
                return new SessionInfos();
            }
            
            using MemoryStream memoryStream = new MemoryStream(array);
            using GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
            using StreamReader streamReader = new StreamReader(gZipStream, Encoding.UTF8);
            var sessionSave = JsonUtility.FromJson<CL_SaveManager.SessionSave>(streamReader.ReadToEnd());

            var sessionInfos = new SessionInfos(sessionSave);
            File.WriteAllText(jsonPath, JsonConvert.SerializeObject(sessionInfos));
            
            return sessionInfos;
        }
        
        return new SessionInfos();
    }

    private static void AddGameMode(string saveName)
    {
        if (_sessions.ContainsKey(saveName)) return;
        _sessions[saveName] = new GameModeSessions();
        _sessions[saveName].Sessions.Add(DefaultSession);
    }
}