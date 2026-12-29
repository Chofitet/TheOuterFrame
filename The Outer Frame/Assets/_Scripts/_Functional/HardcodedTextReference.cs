using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LocalizedTextComponentList))]
public class HardcodedTextReference : MonoBehaviour
{
    [SerializeField]
    private List<HardcodedTextEntry> hardcodedTexts = new();

    public List<HardcodedTextEntry> GetHardcodedTexts()
        => hardcodedTexts;

    private LocalizedTextComponentList localizedTexts;

    private void Reset()
    {
        localizedTexts = GetComponent<LocalizedTextComponentList>();
    }

    public string GetHardcodedTextByIndex(int index = 1)
    {
        index--;

        if (index < 0 || index >= hardcodedTexts.Count)
            return string.Empty;

        HardcodedTextEntry entry = hardcodedTexts[index];

        if (localizedTexts != null)
        {
            InGameText content = localizedTexts.GetContentByID(
                entry.LocalizationID
            );

            if (content != null)
                return content.GetText();
        }

        return entry.Text;
    }

    public string GetLocalizationID(int index)
    {
        if (index < 0 || index >= hardcodedTexts.Count)
            return string.Empty;

        return hardcodedTexts[index].LocalizationID;
    }

    public bool SetLocalizationID(int index, string id)
    {
        if (index < 0 || index >= hardcodedTexts.Count)
            return false;

        return hardcodedTexts[index].TrySetLocalizationID(id);
    }

    private void OnValidate()
    {
        HashSet<string> usedIDs = new HashSet<string>();

        if (localizedTexts == null)
            localizedTexts = GetComponent<LocalizedTextComponentList>();

        foreach (HardcodedTextEntry entry in hardcodedTexts)
        {
            if (entry == null)
                continue;

            string id = entry.LocalizationID;

            if (string.IsNullOrEmpty(id))
                continue;

            if (!usedIDs.Add(id))
            {
                entry.ClearLocalizationID();
            }
        }
    }


}

[System.Serializable]
public class HardcodedTextEntry
{
    [TextArea(3, 5)]
    [SerializeField] private string text;

    [SerializeField] private string localizationID;

    [SerializeField] private string localizationNote;

    public string Text => text;
    public string LocalizationID => localizationID;
    public string LocalizationNote => localizationNote;

    public bool TrySetLocalizationID(string id)
    {
        if (string.IsNullOrEmpty(id))
            return false;

        if (string.IsNullOrEmpty(localizationID))
        {
            localizationID = id;
            return true;
        }

        return localizationID == id;
    }

   


    public void ClearLocalizationID()
    {
        localizationID = string.Empty;
    }
}
