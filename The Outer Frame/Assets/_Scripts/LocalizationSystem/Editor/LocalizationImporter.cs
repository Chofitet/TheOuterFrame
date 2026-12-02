using ClosedXML.Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public class LocalizationImporter : EditorWindow
{
    private string excelPath = "";
    private string language = "es";
    private string columnName = "Spanish";

    [MenuItem("Tools/Localization/Import Excel")]
    public static void OpenWindow()
    {
        GetWindow<LocalizationImporter>("Localization Importer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Localization Importer", EditorStyles.boldLabel);

        EditorGUILayout.Space();

        excelPath = EditorGUILayout.TextField("Excel File", excelPath);

        if (GUILayout.Button("Browse Excel"))
        {
            string path = EditorUtility.OpenFilePanel(
                "Select Localization Excel",
                "",
                ""
            );

            if (!string.IsNullOrEmpty(path))
            {
                string extension = Path.GetExtension(path).ToLower();

                if (extension == ".xlsx" || extension == ".xlsm")
                    excelPath = path;
                else
                    Debug.LogWarning("Select an .xlsx or .xlsm file.");
            }
        }

        EditorGUILayout.Space();

        language = EditorGUILayout.TextField("Language Code", language);
        columnName = EditorGUILayout.TextField("Excel Column", columnName);

        EditorGUILayout.Space();

        if (GUILayout.Button("Import Translations"))
        {
            Import();
        }
    }

    private void Import()
    {
        if (!File.Exists(excelPath))
        {
            Debug.LogError("Excel file not found.");
            return;
        }

        if (string.IsNullOrWhiteSpace(language) ||
            string.IsNullOrWhiteSpace(columnName))
        {
            Debug.LogError("Language and column name are required.");
            return;
        }

        List<LocalizationEntryJSON> entries = new List<LocalizationEntryJSON>();

        HashSet<string> importedKeys = new HashSet<string>();

        int skipped = 0;
        int duplicates = 0;

        try
        {
            using (var workbook = new XLWorkbook(excelPath))
            {
                foreach (var worksheet in workbook.Worksheets)
                {
                    int idColumn = FindColumn(worksheet, "ContentID");
                    int keyColumn = FindColumn(worksheet, "Key");
                    int translationColumn = FindColumn(worksheet, columnName);

                    if (idColumn == 0 || keyColumn == 0 ||
                        translationColumn == 0)
                    {
                        Debug.LogWarning(
                            $"Skipping sheet '{worksheet.Name}': " +
                            "required columns not found."
                        );
                        continue;
                    }

                    foreach (var row in worksheet.RowsUsed().Skip(1))
                    {
                        string id = row.Cell(idColumn).GetString().Trim();
                        string key = row.Cell(keyColumn).GetString().Trim();
                        string translation = row.Cell(translationColumn).GetString();

                        if (string.IsNullOrWhiteSpace(id) ||
                            string.IsNullOrWhiteSpace(key) ||
                            string.IsNullOrWhiteSpace(translation))
                        {
                            skipped++;
                            continue;
                        }

                        string uniqueKey = id + "_" + key;

                        if (!importedKeys.Add(uniqueKey))
                        {
                            Debug.LogWarning(
                                $"Duplicate translation skipped: {uniqueKey}"
                            );
                            duplicates++;
                            continue;
                        }

                        entries.Add(new LocalizationEntryJSON
                        {
                            contentID = id,
                            key = key,
                            value = translation
                        });
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to read Excel:\n" + e);
            return;
        }

        LocalizationData data = new LocalizationData
        {
            entries = entries
        };

        string json = JsonUtility.ToJson(data, true);

        string folder = "Assets/Resources/Localization";

        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        string outputPath = $"{folder}/{language}.json";

        File.WriteAllText(outputPath, json, Encoding.UTF8);

        AssetDatabase.Refresh();

        Debug.Log(
            $"Localization imported!\n" +
            $"Language: {language}\n" +
            $"Entries: {entries.Count}\n" +
            $"Skipped: {skipped}\n" +
            $"Duplicates: {duplicates}\n" +
            $"File: {outputPath}"
        );
    }

    private static int FindColumn(IXLWorksheet worksheet, string header)
    {
        var firstRow = worksheet.FirstRowUsed();

        if (firstRow == null)
            return 0;

        foreach (var cell in firstRow.CellsUsed())
        {
            if (string.Equals(
                cell.GetString().Trim(),
                header,
                StringComparison.OrdinalIgnoreCase))
            {
                return cell.Address.ColumnNumber;
            }
        }

        return 0;
    }
}