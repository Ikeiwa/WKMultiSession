using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using WKMultiSession.Core;
using WKMultiSession.Resources;
using WKMultiSession.Utilities;

namespace WKMultiSession.Behaviors;

public class SessionToggle : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private SessionPanel _sessionPanel;
    [SerializeField] private Toggle _toggle;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private Button _editButton;
    [SerializeField] private Button _deleteButton;
    [SerializeField] private TMP_InputField _inputField;
    public string sessionName;

    public bool Active => _toggle.isOn;

    public void Setup(SessionPanel panel)
    {
        _sessionPanel = panel;
        var gameModeSetting = gameObject.GetComponent<UI_GamemodeSetting>();
        _toggle = gameModeSetting.toggle;
        _titleText = gameModeSetting.titleText;
        _titleText.transform.SetParent(transform);
        _titleText.rectTransform.SetAnchor(HorizontalAnchor.Stretch, VerticalAnchor.Stretch);
        _titleText.rectTransform.sizeDelta = new Vector2(-152, 0);
        _titleText.rectTransform.anchoredPosition = new Vector2(-24, 0);

        Destroy(gameModeSetting.lockObject);
        Destroy(gameModeSetting.descriptionText.gameObject);
        Destroy(gameModeSetting);

        _toggle.onValueChanged.Clear();
        _toggle.isOn = false;
        _toggle.group = transform.parent.GetComponent<ToggleGroup>();

        _editButton = new GameObject("EditButton").AddComponent<Button>();
        _editButton.transform.SetParent(transform);
        var editButtonImg = _editButton.gameObject.AddComponent<RawImage>();
        editButtonImg.texture = ModResources.TryGetTexture("Icons/EditSession");
        editButtonImg.raycastPadding = new Vector4(5, 5, 5, 5);
        _editButton.targetGraphic = editButtonImg;
        _editButton.RectTransform.SetAnchor(HorizontalAnchor.Right, VerticalAnchor.Center);
        _editButton.RectTransform.anchoredPosition = new Vector2(-76, 0);
        _editButton.RectTransform.sizeDelta = new Vector2(58, 58);
        _editButton.colors = new ColorBlock
        {
            normalColor = Color.white,
            highlightedColor = new Color(1f, 0.62f, 0f),
            pressedColor = new Color(0.78f, 0.78f, 0.78f),
            selectedColor = new Color(0.96f, 0.57f, 0.02f),
            disabledColor = new Color(0.78f, 0.78f, 0.78f),
            colorMultiplier = _editButton.colors.colorMultiplier,
            fadeDuration = _editButton.colors.fadeDuration,
        };
        _editButton.gameObject.SetActive(false);

        _deleteButton = new GameObject("DeleteButton").AddComponent<Button>();
        _deleteButton.transform.SetParent(transform);
        var deleteButtonImg = _deleteButton.gameObject.AddComponent<RawImage>();
        deleteButtonImg.texture = ModResources.TryGetTexture("Icons/DeleteSession");
        deleteButtonImg.raycastPadding = new Vector4(5, 5, 5, 5);
        _deleteButton.targetGraphic = deleteButtonImg;
        _deleteButton.RectTransform.SetAnchor(HorizontalAnchor.Right, VerticalAnchor.Center);
        _deleteButton.RectTransform.anchoredPosition = new Vector2(-28, 0);
        _deleteButton.RectTransform.sizeDelta = new Vector2(58, 58);
        _deleteButton.colors = new ColorBlock
        {
            normalColor = Color.white,
            highlightedColor = new Color(1f, 0f, 0f),
            pressedColor = new Color(0.78f, 0.78f, 0.78f),
            selectedColor = new Color(0.96f, 0f, 0.02f),
            disabledColor = new Color(0.78f, 0.78f, 0.78f),
            colorMultiplier = _deleteButton.colors.colorMultiplier,
            fadeDuration = _deleteButton.colors.fadeDuration,
        };
        _deleteButton.gameObject.SetActive(false);

        _inputField = new GameObject("InputField").AddComponent<TMP_InputField>();
        _inputField.transform.SetParent(transform);
        _inputField.transform.localScale = Vector3.one;
        _inputField.RectTransform.CopyFrom(_titleText.rectTransform);
        _inputField.transition = Selectable.Transition.None;
        var inputFieldImg = _inputField.gameObject.AddComponent<RawImage>();
        inputFieldImg.color = new Color(0, 0, 0, 0);
        _inputField.targetGraphic = inputFieldImg;

        var textArea = new GameObject("TextArea", typeof(RectMask2D));
        textArea.transform.SetParent(_inputField.transform);
        textArea.transform.localScale = Vector3.one;
        textArea.RectTransform.SetTransform(HorizontalAnchor.Stretch, VerticalAnchor.Stretch, Vector2.zero,
            Vector2.zero);
        _inputField.textViewport = textArea.RectTransform;
        
        var placeHolder = Instantiate(_titleText.gameObject, textArea.transform);
        placeHolder.transform.localScale = Vector3.one;
        placeHolder.RectTransform.SetTransform(HorizontalAnchor.Stretch, VerticalAnchor.Stretch, Vector2.zero,
            Vector2.zero);
        var placeHolderText = placeHolder.GetComponent<TMP_Text>();
        placeHolderText.text = "Enter session name...";
        placeHolderText.color = new Color(0.63f, 0.4f, 0.13f, 0.35f);
        _inputField.placeholder = placeHolderText;
        
        var inputText = Instantiate(_titleText.gameObject, textArea.transform);
        inputText.transform.localScale = Vector3.one;
        inputText.RectTransform.SetTransform(HorizontalAnchor.Stretch, VerticalAnchor.Stretch, Vector2.zero,
            Vector2.zero);
        var inputTextText = inputText.GetComponent<TMP_Text>();
        inputTextText.text = "";
        _inputField.textComponent = inputTextText;
        _inputField.fontAsset = _titleText.font;
        _inputField.richText = false;
        _inputField.gameObject.SetActive(false);
    }

    public void SetSession(string session, bool active)
    {
        sessionName = session;
        _inputField.text = _titleText.text = session;
        _toggle.isOn = active;
        _toggle.onValueChanged.AddListener(OnToggleChanged);
        _editButton.onClick.AddListener(StartRenaming);
        _deleteButton.onClick.AddListener(Delete);
        _inputField.onDeselect.AddListener(Rename);
        _inputField.onSubmit.AddListener(Rename);
        OnToggleChanged(_toggle.isOn);
    }

    private void OnToggleChanged(bool isOn)
    {
        if (isOn)
            _sessionPanel.FillSessionInfos(sessionName);
    }

    public void Select()
    {
        _toggle.isOn = true;
    }

    private void Delete()
    {
        _sessionPanel.RequestDeleteSession(sessionName);
    }

    private void StartRenaming()
    {
        if (_inputField.gameObject.activeSelf)
        {
            Rename(_inputField.text);
            return;
        }
        
        _inputField.gameObject.SetActive(true);
        _titleText.gameObject.SetActive(false);
        _inputField.ActivateInputField();
    }

    private void Rename(string newName)
    {
        if (_sessionPanel.RenameSession(sessionName, newName))
            _titleText.text = newName;
        
        _inputField.text = newName;
        _inputField.gameObject.SetActive(false);
        _titleText.gameObject.SetActive(true);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (sessionName == SessionManager.DefaultSession)
            return;

        _editButton.gameObject.SetActive(true);
        _deleteButton.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _editButton.gameObject.SetActive(false);
        _deleteButton.gameObject.SetActive(false);
    }
}