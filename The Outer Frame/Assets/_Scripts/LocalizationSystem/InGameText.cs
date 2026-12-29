using DocumentFormat.OpenXml.Wordprocessing;
using System;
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

    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string LocalizationNote;

    public override string GetText()
    {
        if (LocalizeSystem.Instance == null)
            return text;

        return LocalizeSystem.Instance.GetLocalizedText(
            ID.ToString(),
            "text",
            text
        );
    }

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
           LocalizationNote,
           maxCharacters
       );
    }

    public bool RestoreID(string id)
    {
        if (!Guid.TryParse(id, out Guid guid))
            return false;

        this.ID = guid;
        return true;
    }

    public void SetLocalizationNote(string note)
    {
        if (LocalizationNote == note)
            return;

        LocalizationNote = note;
    }
}
