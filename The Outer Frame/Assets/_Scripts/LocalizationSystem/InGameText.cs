using DocumentFormat.OpenXml.Wordprocessing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Content/InGame Text")]
public class InGameText : ContentType
{
    [SerializeField, TextArea(3, 10)]
    private string text;

    [SerializeField]
    private InGameTextType inGameTextType;

    [SerializeField, Min(0)]
    private int maxCharacters = 0;

    public override string GetText() => text;

    public override string GetTextSecundary() => string.Empty;

    public int GetCharacterLimit() { return maxCharacters; }
    public InGameTextType GetInGameTextType() { return inGameTextType; }

    public void SetTextType(InGameTextType textType)
    {
        inGameTextType = textType;
    }

    public void SetText(string newText)
    {
        if (text == newText) return;

        text = newText;

        if (DatatService.instance != null)
            MarkDirty();
    }

    public void SetLocalizationSettings(
    InGameTextType newType,
    int newMaxCharacters)
    {
        inGameTextType = newType;
        maxCharacters = newMaxCharacters;
    }

    public override IEnumerable<LocalizationEntry> GetLocalizationEntries()
    {
        yield return new LocalizationEntry(
           "text",
           nameof(text),
           text,
           maxCharacters
       );
    }
    }
