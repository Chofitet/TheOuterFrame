using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalizationEntry
{
    public string Key;
    public string PropertyPath;
    public string English;
    public int WordsCount;
    public int CharactersLimit;
    public LocalizationEntry(string key, string propertyPath, string english, int charactersLimit)
    {
        Key = key;
        PropertyPath = propertyPath;
        English = english;
        CharactersLimit = charactersLimit;
    }
}

public interface ILocalizable
{
    IEnumerable<LocalizationEntry> GetLocalizationEntries();


}
