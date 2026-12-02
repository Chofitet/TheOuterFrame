using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Localization/In Game Text Settings")]
public class InGameTextSettings : ScriptableObject
{
    [SerializeField]
    private List<LocalizationTextSettings> textSettings = new();

    public int GetMaxCharacters(InGameTextType type)
    {
        var settings = textSettings.Find(x => x.type == type);

        return settings != null
            ? settings.defaultMaxCharacters
            : 100000;
    }
}

[System.Serializable]
public class LocalizationTextSettings
{
    public InGameTextType type;
    public int defaultMaxCharacters = 100000;
}

public enum InGameTextType
{
    noType,
    UI,
    Ideas,
    BoardPostit,
    BoardPhoto,
    PC_UI,
    WirePhone_UI,
    TutorialPostit
}
