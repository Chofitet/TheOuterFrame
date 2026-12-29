using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalizationEntry
{
    public string Key;
    public string PropertyPath;
    public string English;
    public int WordsCount;
    public string Note;
    public int CharactersLimit;
    public LocalizationEntry(string key, string propertyPath, string english,string note, int charactersLimit)
    {
        Key = key;
        PropertyPath = propertyPath;
        English = english;
        Note = note;
        CharactersLimit = charactersLimit;
    }
}

public interface ILocalizable
{
    IEnumerable<LocalizationEntry> GetLocalizationEntries();


}
