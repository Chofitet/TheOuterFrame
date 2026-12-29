using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(HardcodedTextReference))]
public class LocalizedTextComponentList : MonoBehaviour
{
    [SerializeField] private HardcodedTextReference reference;
    [SerializeField] private List<InGameText> contents = new();
    public bool NoProcess;
    [SerializeField] private InGameTextType textType;

    [SerializeField, Min(0)]
    private int maxCharacters;

    public InGameTextType TextType => textType;
    public int MaxCharacters => maxCharacters;

    public HardcodedTextReference Reference => reference;
    public List<InGameText> Contents => contents;

    private void Reset()
    {
        reference = GetComponent<HardcodedTextReference>();
    }

    public InGameText GetContentByID(string localizationID)
    {
        if (string.IsNullOrEmpty(localizationID))
            return null;

        InGameText result = null;

        foreach (InGameText content in contents)
        {
            if (content == null || content.ID.ToString() != localizationID)
                continue;

            if (result != null)
            {
                Debug.LogError(
                    $"Duplicate Localization ID '{localizationID}' in {name}.",
                    this);

                return null;
            }

            result = content;
        }

        return result;
    }

    public bool AssignContent(InGameText content)
    {
        if (content == null)
            return false;

        // Eliminar referencias vacías o Missing.
        contents.RemoveAll(item => item == null);

        string localizationID = content.ID.ToString();

        InGameText existing = GetContentByID(localizationID);

        if (existing != null)
        {
            if (existing == content)
                return true;

            Debug.LogError(
                $"Another InGameText already uses ID '{localizationID}' in {name}.",
                this);

            return false;
        }

        contents.Add(content);

        return true;
    }

    public InGameTextType GetTextType() { return textType; }

    private void OnValidate()
    {
        if (reference == null)
            reference = GetComponent<HardcodedTextReference>();

        foreach (InGameText content in contents)
        {
            if (content == null)
                continue;

            content.SetLocalizationSettings(textType, maxCharacters);
        }

        if (reference == null)
            return;

        foreach (HardcodedTextEntry entry in reference.GetHardcodedTexts())
        {
            if (entry == null || string.IsNullOrEmpty(entry.LocalizationID))
                continue;

            InGameText content = GetContentByID(entry.LocalizationID);

            if (content == null)
                continue;

            content.SetLocalizationNote(entry.LocalizationNote);
        }
    }
}
