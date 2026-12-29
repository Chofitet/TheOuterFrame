using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public static class LocalizedTextComponentEditor
{
     private static readonly Dictionary<InGameTextType, string> FolderNames = new()
{
    { InGameTextType.noType, "General" },
    { InGameTextType.UI, "UI" },
    { InGameTextType.PC_UI, "PCUI" },
    { InGameTextType.BoardPostit, "BoardPostit" },
    { InGameTextType.Ideas, "Ideas" },
    { InGameTextType.BoardPhoto, "BoardPhoto" },
    { InGameTextType.WirePhone_UI, "WirePhoneUI" },
    { InGameTextType.TutorialPostit, "TutorialPostit" }
};


    private const string folder =
       "Assets/ScriptableObjects/InGameTexts";

    [MenuItem("Tools/Localization/Synchronize InGameTexts")]
    public static void Synchronize()
    {
        {
            int created = 0;
            int updated = 0;
            int unchanged = 0;

            EnsureFolder();

            SynchronizePrefabs(ref created, ref updated, ref unchanged);
            SynchronizeScenes(ref created, ref updated, ref unchanged);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                $"InGameText Synchronization Complete!\n" +
                $"Created: {created}\n" +
                $"Updated: {updated}\n" +
                $"Unchanged: {unchanged}"
            );
        }
    }

    // =====================================
    // PREFABS
    // =====================================

    private static void SynchronizePrefabs(
        ref int created,
        ref int updated,
        ref int unchanged)
    {
        string[] guids = AssetDatabase.FindAssets(
            "t:Prefab",
            new[] { "Assets" }
        );

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject root = PrefabUtility.LoadPrefabContents(path);

            try
            {
                bool changed = ProcessGameObject(
                    root, ref created, ref updated, ref unchanged
                );

                if (changed)
                    PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }

    // =====================================
    // SCENES
    // =====================================

    private static void SynchronizeScenes(
        ref int created,
        ref int updated,
        ref int unchanged)
    {
        Scene scene = SceneManager.GetActiveScene();

        if (!scene.IsValid() || !scene.isLoaded)
            return;

        bool changed = false;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (ProcessGameObject(
                root, ref created, ref updated, ref unchanged))
            {
                changed = true;
            }
        }

        if (changed)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }

    // =====================================
    // PROCESS GAME OBJECT
    // =====================================

    private static bool ProcessGameObject(
        GameObject root,
        ref int created,
        ref int updated,
        ref int unchanged)
    {
        bool changed = false;

        // Single texts
        LocalizedTextComponent[] singleComponents =
            root.GetComponentsInChildren<LocalizedTextComponent>(true);

        foreach (var component in singleComponents)
        {
            if (ProcessSingleText(component, ref created, ref updated, ref unchanged))
                changed = true;
        }

        // Lists of texts
        LocalizedTextComponentList[] listComponents =
            root.GetComponentsInChildren<LocalizedTextComponentList>(true);

        foreach (var component in listComponents)
        {
            if (component.NoProcess) continue;
            if (ProcessTextList(component, ref created, ref updated, ref unchanged))
                changed = true;
        }

        return changed;
    }

    // =====================================
    // SINGLE TEXT
    // =====================================

    private static bool ProcessSingleText(LocalizedTextComponent component,
    ref int created,
    ref int updated,
    ref int unchanged)
    {
        if (component == null || component.TextField == null)
            return false;

        TMP_Text tmp = component.TextField;

        if (string.IsNullOrWhiteSpace(tmp.text))
            return false;

        InGameText content;

        bool changed = GetOrCreateContent(
            tmp.text,
            component.Content,
            component.GetAssetName(),
            component.GetTextType(),
            component.LocalizationID,
            out content
        );

        if (content == null)
            return false;

        if (component.Content != content)
        {
            component.AssignContent(content);
            MarkComponentDirty(component);
            changed = true;
        }

        CountResult(changed, component.Content == content,
            ref created, ref updated, ref unchanged);

        return changed;
    }

    // =====================================
    // TEXT LIST
    // =====================================

    private static bool ProcessTextList(LocalizedTextComponentList component,
    ref int created,
    ref int updated,
    ref int unchanged)
    {
        if (component == null || component.Reference == null)
            return false;

        List<HardcodedTextEntry> entries =
            component.Reference.GetHardcodedTexts();

        bool changed = false;

        // 1. Comprobar que Contents no tenga IDs duplicados.
        Dictionary<string, InGameText> contentsByID = new();

        foreach (InGameText content in component.Contents)
        {
            if (content == null)
                continue;

            string id = content.ID.ToString();

            if (contentsByID.ContainsKey(id))
            {
                Debug.LogError(
                    $"Duplicate Localization ID '{id}' in {component.name}. Synchronization aborted.",
                    component);

                return false;
            }

            contentsByID.Add(id, content);
        }

        HashSet<string> processedIDs = new();

        for (int i = 0; i < entries.Count; i++)
        {
            HardcodedTextEntry entry = entries[i];

            if (entry == null || string.IsNullOrWhiteSpace(entry.Text))
                continue;

            string localizationID = entry.LocalizationID;

            if (!string.IsNullOrEmpty(localizationID))
            {
                if (!processedIDs.Add(localizationID))
                {
                    Debug.LogError(
                        $"Duplicate Localization ID '{localizationID}' in HardcodedTextReference on {component.name}.",
                        component);

                    continue;
                }
            }

            InGameText existing = null;

            if (!string.IsNullOrEmpty(localizationID))
                contentsByID.TryGetValue(localizationID, out existing);

            InGameText content;

            InGameTextType textType = component.TextType;

            bool contentChanged = GetOrCreateContent(
                entry.Text,
                existing,
                "",
                textType,
                localizationID,
                out content
            );

            if (content == null)
                continue;

            if (string.IsNullOrEmpty(localizationID))
            {
                localizationID = content.ID.ToString();

                if (!component.Reference.SetLocalizationID(i, localizationID))
                {
                    Debug.LogError(
                        $"Could not assign Localization ID to entry {i} on {component.name}.",
                        component);

                    continue;
                }

                MarkComponentDirty(component.Reference);
                processedIDs.Add(localizationID);
                changed = true;
            }

            if (existing == null)
            {
                if (!component.AssignContent(content))
                {
                    Debug.LogError(
                        $"Could not assign InGameText '{content.name}' to {component.name}.",
                        component);

                    continue;
                }

                contentsByID.Add(localizationID, content);
                MarkComponentDirty(component);
                changed = true;
            }

            if (contentChanged)
                changed = true;

            CountResult(
                contentChanged,
                existing == null,
                ref created,
                ref updated,
                ref unchanged
            );
        }

        return changed;
    }

    // =====================================
    // SHARED CONTENT CREATION / UPDATE
    // =====================================

    private static bool GetOrCreateContent(string text,
    InGameText existing,
    string assetName,
    InGameTextType textType,
    string localizationID,
    out InGameText content)
    {
        content = existing;

        if (existing == null)
        {
            content = CreateContent(
                text,
                assetName,
                textType,
                localizationID
            );

            return true;
        }

        // Si ya existe, no necesitamos reconstruir su ID.
        if (existing.GetText() != text)
        {
            existing.SetText(text);
            EditorUtility.SetDirty(existing);
            return true;
        }

        return false;
    }

    private static InGameText CreateContent(string text,
    string assetName,
    InGameTextType textType,
    string localizationID)
    {
        string fileName = GetAssetName(text, assetName);

        string subfolder = FolderNames.TryGetValue(textType, out string folderName)
            ? folderName
            : "General";

        string targetFolder = $"{folder}/{subfolder}";

        EnsureCategoryFolder(subfolder);

        string path = AssetDatabase.GenerateUniqueAssetPath(
            $"{targetFolder}/{fileName}.asset"
        );

        InGameText content =
            ScriptableObject.CreateInstance<InGameText>();

        content.SetText(text);
        content.SetTextType(textType);

        // Restore persistent ID
        if (!string.IsNullOrEmpty(localizationID))
        {
            if (!content.RestoreID(localizationID))
            {
                Debug.LogError($"Invalid Localization ID: {localizationID}");
                UnityEngine.Object.DestroyImmediate(content);
                return null;
            }
        }

        AssetDatabase.CreateAsset(content, path);
        DataServiceEditor.Register(content);

        EditorUtility.SetDirty(content);

        return content;
    }

    // =====================================
    // HELPERS
    // =====================================

    private static void MarkComponentDirty(Component component)
    {
        EditorUtility.SetDirty(component);

        if (PrefabUtility.IsPartOfPrefabInstance(component))
        {
            PrefabUtility.RecordPrefabInstancePropertyModifications(
                component
            );
        }
    }

    private static void CountResult(
        bool changed,
        bool wasCreated,
        ref int created,
        ref int updated,
        ref int unchanged)
    {
        if (!changed)
            unchanged++;
        else if (wasCreated)
            created++;
        else
            updated++;
    }

    private static void EnsureCategoryFolder(string folderName)
{
    string path = $"{folder}/{folderName}";

    if (!AssetDatabase.IsValidFolder(path))
    {
        AssetDatabase.CreateFolder(folder, folderName);
    }
}

    // =====================================
    // ASSET NAME
    // =====================================

    private static string GetAssetName(
        string text,
        string assetName)
    {
        if (!string.IsNullOrEmpty(assetName))
            return $"{assetName}";

        if (string.IsNullOrWhiteSpace(text))
            return "LocalizationText_Empty";

        string name = string.Join("_", text.Trim()
            .Split(
                new[] { ' ', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries
            )
            .Take(10));

        foreach (char c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');

        return $"LocalizationText_{name}";
    }

    // =====================================
    // FOLDER
    // =====================================

    private static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
        {
            AssetDatabase.CreateFolder(
                "Assets",
                "ScriptableObjects"
            );
        }

        if (!AssetDatabase.IsValidFolder(folder))
        {
            AssetDatabase.CreateFolder(
                "Assets/ScriptableObjects",
                "InGameTexts"
            );
        }
    }
}
