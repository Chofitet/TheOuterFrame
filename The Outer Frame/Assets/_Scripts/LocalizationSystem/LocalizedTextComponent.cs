using DocumentFormat.OpenXml.Wordprocessing;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LocalizedTextComponent : MonoBehaviour
{
    [SerializeField] private TMP_Text textField;
    [SerializeField] private InGameText content;
    [SerializeField] string AssetName;

    [SerializeField] private InGameTextType textType;

    [SerializeField, Min(0)]
    private int maxCharacters;

    public TMP_Text TextField => textField;
    public InGameText Content => content;

    private void OnEnable()
    {
        if (LocalizeSystem.Instance != null)
            LocalizeSystem.Instance.OnLanguageChanged += UpdateText;

        
    }

    private void OnDisable()
    {
        if (LocalizeSystem.Instance != null)
            LocalizeSystem.Instance.OnLanguageChanged -= UpdateText;
    }
    private void Start()
    {
        UpdateText();
    }

    public void UpdateText()
    {
        if (textField == null || content == null)
            return;

        string originalText = content.GetText();

        textField.text = LocalizeSystem.Instance.GetLocalizedText(
            content.ID.ToString(),
            "text",
            originalText
        );
    }

    public void AssignContent(InGameText newContent)
    {
        content = newContent;
    }

    private void OnValidate()
    {
        if (content == null)
            return;

        content.SetLocalizationSettings(textType, maxCharacters);
    }

    private void Reset()
    {
        textField = GetComponent<TMP_Text>();
    }

    public string GetAssetName()
    {
        if (AssetName != null) return AssetName;
        else return "";
    }
    public InGameTextType GetTextType() { return textType; }
}
