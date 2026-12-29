using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;

public class LocalizeSystem : MonoBehaviour, IDataPersistence
{
    public static LocalizeSystem Instance;

    public LanguageData CurrentLanguage;

    private Dictionary<string, string> translations = new Dictionary<string, string>();

    public Action OnLanguageChanged;


    public List<LanguageData> LanguagesList = new List<LanguageData>()
    {
        new LanguageData("en", "English"),
        new LanguageData("es", "Español")
    };


    private void Awake()
    {
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CurrentLanguage = LanguagesList[0];

    }


    public void SetLanguage(LanguageData language)
    {
        if (language == null)
            return;

        CurrentLanguage = language;
        translations.Clear();

        if (language.Code != "en")
            LoadLanguage(language);

        OnLanguageChanged?.Invoke();
    }

    public void SetLanguageByName(string languageName)
    {
        SetLanguage(GetLanguageByName(languageName));
    }
    public void SetLanguageByCode(string languageCode)
    {
        SetLanguage(GetLanguageByCode(languageCode));
    }

    private void LoadLanguage(LanguageData language)
    {
        if (language.Code == "en") return;

        TextAsset file = Resources.Load<TextAsset>("Localization/" + language.Code);

        if (file == null)
        {
            Debug.LogWarning("Localization file not found: " + language.Code);
            return;
        }

        LocalizationData data = JsonUtility.FromJson<LocalizationData>(file.text);

        if (data == null || data.entries == null)
        {
            Debug.LogWarning("Invalid localization file: " + language.Code);
            return;
        }

        foreach (LocalizationEntryJSON entry in data.entries)
        {
            string key = GetKey(entry.contentID, entry.key);

            if (translations.ContainsKey(key))
            {
                Debug.LogWarning("Duplicate localization key: " + key);
                continue;
            }

            translations.Add(key, entry.value);
        }

    }

    public string GetLocalizedText(string id, string key, string originalText)
    {
        if (CurrentLanguage.Code == "en")
            return originalText;

        string localizationKey = GetKey(id, key);

        if (translations.TryGetValue(localizationKey, out string translatedText))
            return translatedText;

        return originalText;
    }

    private string GetKey(string id, string key)
    {
        return id + "_" + key;
    }

    public List<string> GetLocalizedFindableWords(string id, List<string> originalList)
    {
        string originalText = string.Join("\n", originalList);

        string localizedText = GetLocalizedText(
            id,
            "FindableWordList",
            originalText
        );

        return localizedText
            .Split(new[] { "\r\n", "\n", "\r" },
                StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();
    }

    LanguageData GetLanguageByName(string name)
    {
        foreach (LanguageData language in LanguagesList)
        {
            if (language.Name == name) return language;
        }

        return LanguagesList[0];
    }

    private LanguageData GetLanguageByCode(string code)
    {
        foreach (LanguageData language in LanguagesList)
        {
            if (language.Code == code)
                return language;
        }

        return LanguagesList[0];
    }

    public LanguageData GetCurrentLanguage()
    {
        return CurrentLanguage;
    }


    public void LoadData(GameData data)
    {
        SetLanguageByCode(data.Language);
    }

    public void SaveData(GameData data)
    {
        data.Language = CurrentLanguage.Code;
    }

}

[Serializable]
public class LocalizationData
{
    public List<LocalizationEntryJSON> entries = new List<LocalizationEntryJSON>();
}

[Serializable]
public class LocalizationEntryJSON
{
    public string contentID;
    public string key;
    [TextArea] public string value;
}

[System.Serializable]
public class LanguageData
{
    public string Code;
    public string Name;

    public LanguageData(string code, string name)
    {
        Code = code;
        Name = name;
    }
}


