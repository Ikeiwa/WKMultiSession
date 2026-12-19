using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WKMultiSession.Core;
using WKMultiSession.Resources;
using WKMultiSession.Utilities;

namespace WKMultiSession.Behaviors;

public class SessionPanel : MonoBehaviour
{
    private UI_GamemodeScreen_Panel _ownerPanel;
    private UI_GamemodeScreen _gamemodeScreen;
    private SessionToggle _sessionToggle;
    private Transform _sessionsRoot;
    private readonly Dictionary<string, SessionToggle> _sessionToggles = [];
    private TMP_Text _sessionInfos;

    private string SaveName => SessionManager.GetSaveName(_gamemodeScreen.baseGamemode);

    public static void CreatePanel(UI_GamemodeScreen_Panel owner, UI_GamemodeScreen gamemodeScreen)
    {
        if (!SessionManager.CanSave(SessionManager.GetSaveName(gamemodeScreen.baseGamemode)))
            return;
        
        // Create open panel button
        var openPanel = Instantiate(owner.firstSelect.gameObject, owner.firstSelect.transform.parent);
        openPanel.transform.SetAsFirstSibling();
        openPanel.GetComponentInChildren<TMP_Text>().text = "";
        openPanel.RectTransform.Width = openPanel.RectTransform.Height;

        var openPanelIcon = new GameObject("Icon");
        openPanelIcon.transform.SetParent(openPanel.transform);
        var openPanelIconRect = openPanelIcon.AddComponent<RectTransform>();
        openPanelIconRect.sizeDelta = new Vector2(48f, 48f);
        openPanelIconRect.localScale = Vector3.one;
        openPanelIconRect.SetAnchor(HorizontalAnchor.Center, VerticalAnchor.Center);
        openPanelIconRect.anchoredPosition = Vector2.zero;
        var openPanelIconImage = openPanelIcon.AddComponent<RawImage>();
        openPanelIconImage.texture = ModResources.TryGetTexture("Icons/SwapSession");

        var openPanelButton = openPanel.GetComponent<Button>();
        openPanelButton.onClick.Clear();
        openPanelButton.colors = new ColorBlock
        {
            normalColor = Color.white,
            highlightedColor = new Color(1f, 0.62f, 0f),
            pressedColor = new Color(0.78f, 0.78f, 0.78f),
            selectedColor = new Color(0.96f, 0.57f, 0.02f),
            disabledColor = new Color(0.78f, 0.78f, 0.78f),
            colorMultiplier = openPanelButton.colors.colorMultiplier,
            fadeDuration = openPanelButton.colors.fadeDuration,
        };

        // Create Session Panel
        var sessionPanel = Instantiate(owner.newGameSettingsPanel, owner.newGameSettingsPanel.transform.parent);
        sessionPanel.name = "SessionPanel";
        sessionPanel.RectTransform.CopyFrom(owner.newGameSettingsPanel.RectTransform);
        sessionPanel.AddComponent<SessionPanel>().Setup(owner, gamemodeScreen, openPanelButton);
    }

    public void Setup(UI_GamemodeScreen_Panel owner, UI_GamemodeScreen gamemodeScreen, Button openButton)
    {
        _ownerPanel = owner;
        _gamemodeScreen = gamemodeScreen;
        openButton.onClick.AddListener(OpenPanel);

        // Edit bottom buttons
        var playButtonObj = gameObject.Search("Tab Selection Hor/Play");
        var playButton = playButtonObj.GetComponent<Button>();
        playButton.onClick.Clear();
        playButton.onClick.AddListener(NewSession);
        playButton.GetComponentInChildren<TMP_Text>().text = "NEW SESSION";

        var backButtonObj = gameObject.Search("Tab Selection Hor/Back");
        var backButton = backButtonObj.GetComponent<Button>();
        backButton.onClick.Clear();
        backButton.onClick.AddListener(ValidateSession);
        backButtonObj.transform.SetAsLastSibling();


        // Destroy un-needed stuff
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_TabPicker"));
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Background_Bindings"));
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Pip_Full"));
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Pip_Empty"));
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Pip Holder"));
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Title_Trinket"));
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Trinket Counter"));
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Title_Bindings"));
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Trinket_Grid"));
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Bindings_Grid"));
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Panel_Tab_Top/Score Title Text"));
        Destroy(gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Panel_Tab_Top/Score Title Parent"));
        Destroy(gameObject.GetComponentInChildren<UI_TrinketPicker>());

        // Setup Session List
        _sessionsRoot = gameObject.Search("NewGame_Settings_Page/PickerTab_Settings/Setting Panel Info").transform;
        _sessionsRoot.gameObject.AddComponent<ToggleGroup>().allowSwitchOff = false;
        _sessionToggle = gameObject
            .Search("NewGame_Settings_Page/PickerTab_Settings/Setting Panel Info/GamemodeSetting_Base")
            .AddComponent<SessionToggle>();
        _sessionToggle.Setup(this);
        _sessionToggle.gameObject.SetActive(false);

        var scrollRectObj = new GameObject("ScrollView");
        scrollRectObj.transform.SetParent(_sessionsRoot.parent);
        scrollRectObj.RectTransform.SetTransform(HorizontalAnchor.Stretch, VerticalAnchor.Stretch, new Vector2(0, -22),
            new Vector2(0, -44));
        scrollRectObj.transform.localScale = Vector3.one;
        scrollRectObj.AddComponent<RawImage>().color = new Color(0, 0, 0, 0);
        var viewPortObj = new GameObject("Viewport");
        viewPortObj.transform.SetParent(scrollRectObj.transform);
        viewPortObj.transform.localScale = Vector3.one;
        viewPortObj.RectTransform.SetTransform(HorizontalAnchor.Stretch, VerticalAnchor.Stretch, Vector2.zero,
            Vector2.zero);
        viewPortObj.AddComponent<RawImage>();
        viewPortObj.AddComponent<Mask>().showMaskGraphic = false;
        
        var scrollRect = scrollRectObj.AddComponent<ScrollRect>();
        scrollRect.viewport = viewPortObj.RectTransform;
        scrollRect.horizontal = false;
        scrollRect.content = _sessionsRoot.RectTransform;
        scrollRect.scrollSensitivity = 20;
        
        _sessionsRoot.transform.SetParent(viewPortObj.transform);
        _sessionsRoot.RectTransform.SetAnchor(HorizontalAnchor.Stretch, VerticalAnchor.Top);
        _sessionsRoot.RectTransform.pivot = new Vector2(0.5f, 1.0f);
        _sessionsRoot.RectTransform.anchoredPosition = Vector2.zero;

        _sessionsRoot.gameObject.AddComponent<ContentSizeFitter>().verticalFit =
            ContentSizeFitter.FitMode.PreferredSize;

        gameObject.Search("NewGame_Settings_Page/PickerTab_Settings/Panel_Tab_Top/Tab Title").GetComponent<TMP_Text>()
            .text = "Sessions";

        // Setup Session Infos
        gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Panel_Tab_Top/Tab Title").GetComponent<TMP_Text>()
            .text = "Session Infos";

        _sessionInfos = gameObject.Search("NewGame_Settings_Page/PickerTab_Trinket/Description")
            .GetComponent<TMP_Text>();
        _sessionInfos.text = string.Empty;
        _sessionInfos.margin = new Vector4(20, 55, 20, 20);
        _sessionInfos.fontSize = 24;
        _sessionInfos.rectTransform.SetTransform(HorizontalAnchor.Stretch, VerticalAnchor.Stretch, Vector2.zero,
            Vector2.zero);
    }

    private void OpenPanel()
    {
        _ownerPanel.gamemodeInfoPanel.SetActive(false);
        gameObject.SetActive(true);

        RefreshSessionList();
    }

    private void ClosePanel()
    {
        _ownerPanel.gamemodeInfoPanel.SetActive(true);
        gameObject.SetActive(false);
        UI_GamemodeScreen.instance.RefreshCurrentGamemode();
    }

    private void ValidateSession()
    {
        if (_sessionToggles.Count == 0)
        {
            SessionManager.SetSession(SaveName, SessionManager.DefaultSession);
        }
        else
        {
            var activeToggle = _sessionToggles.Values.FirstOrDefault(t => t.Active);
            if (activeToggle)
            {
                SessionManager.SetSession(SaveName, activeToggle.sessionName);
            }
        }
        

        ClosePanel();
    }

    private void RefreshSessionList()
    {
        _sessionToggles.Clear();

        var sessions = SessionManager.ListSessions(SaveName);
        var activeSession = SessionManager.GetSession(SaveName);

        for (int i = 0; i < _sessionsRoot.childCount; i++)
        {
            var child = _sessionsRoot.GetChild(i).gameObject;
            if (!child.activeSelf) continue;
            Destroy(child);
        }

        foreach (var session in sessions)
        {
            var sessionToggle = Instantiate(_sessionToggle.gameObject, _sessionsRoot).GetComponent<SessionToggle>();
            sessionToggle.gameObject.SetActive(true);
            sessionToggle.SetSession(session, session == activeSession);
            _sessionToggles.Add(session, sessionToggle);
        }
    }

    private void NewSession()
    {
        var allSessions = SessionManager.ListSessions(SaveName);

        string newSessionName = "New Session";
        int tries = 0;
        while (allSessions.Contains(newSessionName))
        {
            newSessionName = "New Session " + tries++;
        }

        SessionManager.AddSession(SaveName, newSessionName);
        RefreshSessionList();
    }

    public void RequestDeleteSession(string sessionName)
    {
        if (CL_OverlayUIManager.instance)
        {
            Message_Manager.Message_Packet packet = new Message_Manager.Message_Packet
            {
                type = "default",
                closeText = "<color=yellow>Nevermind",
                aText = "<color=red>Yes",
                message =
                    "<color=red><b>Warning!</b></color>\n<color=yellow>This will erase the session and saved run.",
                screenPos = new Vector2(0f, 0f),
                optionAFunction = () => { DeleteSession(sessionName); },
                closeFunction = () => { gameObject.SetActive(true); }
            };
            CL_OverlayUIManager.instance.messageManager.CreateMessage(packet);
        }

        gameObject.SetActive(false);
    }

    private void DeleteSession(string sessionName)
    {
        gameObject.SetActive(true);

        if (sessionName == SessionManager.GetSession(SaveName))
        {
            if (_sessionToggles.TryGetValue(SessionManager.DefaultSession, out var sessionToggle))
                sessionToggle.Select();
        }

        SessionManager.RemoveSession(SaveName, sessionName);
        RefreshSessionList();
    }

    public bool RenameSession(string oldSessionName, string newSessionName)
    {
        bool result = SessionManager.RenameSession(SaveName, oldSessionName, newSessionName);
        RefreshSessionList();
        return result;
    }

    public void FillSessionInfos(string sessionName)
    {
        var infos = SessionManager.GetSessionInfos(SaveName, sessionName);
        var gameTime = TimeSpan.FromSeconds(infos.gameTime);
        string playTimeStr =
            $"H:{gameTime.Hours} M:{gameTime.Minutes} S:{gameTime.Seconds + gameTime.Milliseconds / 1000.0f}";

        _sessionInfos.text =
            $"""
             <color=red><size=32>Region: {infos.saveName}</size></color>
             <color=yellow>Distance: {infos.travelDistance} Meters</color>
             Play time: {playTimeStr}
             Roaches: {infos.roaches}
             <color=red>Has Cheats: {(infos.hasCheated ? "<shake a=0.1>" : "")}{infos.hasCheated}{(infos.hasCheated ? "</shake>" : "")}</color>
             """;
    }
}