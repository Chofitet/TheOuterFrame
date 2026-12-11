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

    [SerializeField]
    private string localizationID;
    public string LocalizationID => localizationID;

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
       // UpdateText(); encontrar una mejor forma de llamar a actualizarse los textos al entrar a una escena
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
        if (newContent == null)
            return;

        content = newContent;

        if (string.IsNullOrEmpty(localizationID))
        {
            localizationID = newContent.ID.ToString();
        }
    }

    public bool RestoreContentID(InGameText target)
    {
        if (target == null)
            return false;

        if (string.IsNullOrEmpty(localizationID))
        {
            AssignContent(target);
            return true;
        }

        target.RestoreID(localizationID);
        AssignContent(target);

        return true;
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
#if UNITY_EDITOR
    private void OnValidate()
    {
        if (content != null)
            content.SetLocalizationSettings(textType, maxCharacters);


        if (Application.isPlaying || content == null)
            return;

        UnityEditor.EditorApplication.delayCall += ValidateUniqueContent;
    }

    private void ValidateUniqueContent()
    {
        if (this == null || content == null)
            return;

        var scene = gameObject.scene;

        if (!scene.IsValid() || !scene.isLoaded)
            return;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            var components =
                root.GetComponentsInChildren<LocalizedTextComponent>(true);

            foreach (var component in components)
            {
                if (component == null || component == this)
                    continue;

                if (component.content == content)
                {
                    ClearContentReference();
                    return;
                }
            }
        }
    }

    private void ClearContentReference()
    {
        content = null;
        localizationID = string.Empty;

        UnityEditor.EditorUtility.SetDirty(this);

        Debug.LogWarning(
            $"Duplicated LocalizedTextComponent detected on {name}. " +
            "Content reference cleared. Run localization synchronization.",
            this);
    }
#endif
}
