using System.Collections.Generic;
using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using ClosedXML.Excel;
using System.Linq;

public static class LocalizationExporter
{
    private static InGameTextSettings InGameTextSettings;

    private static void LoadLocalizationSettings()
    {
        InGameTextSettings = AssetDatabase.LoadAssetAtPath<InGameTextSettings>(
            "Assets/_Scripts/LocalizationSystem/InGameTextSettings.asset"
        );
    }

    private static readonly Dictionary<Type, string> SheetNames =
        new Dictionary<Type, string>()
        {
            { typeof(WordData), "WordsData" },
            { typeof(ReportType), "Reports" },
            { typeof(CallType), "Transcription Calls" },
            { typeof(DataBaseType), "DBs" },
            { typeof(TVNewType), "ReaciveNews" },
            { typeof(TVRandomNewType), "Random News" },
            { typeof(TVScheduledNewType), "Scheduled News" },
            { typeof(StateEnum), "Actions" },
            { typeof(IdentificatorGooQuestion), "Goo Protocol Questions" }
        };

    private static readonly Dictionary<InGameTextType, string> InGameTextSheetNames = new()
{
    { InGameTextType.noType, "InGameText" },
    { InGameTextType.UI, "UI" },
    { InGameTextType.PC_UI, "PC UI" },
    { InGameTextType.Ideas, "Ideas" },
    { InGameTextType.BoardPostit, "Board Postits" },
    { InGameTextType.BoardPhoto, "Board Photos" },
    { InGameTextType.WirePhone_UI, "WirePhoneUI" },
    { InGameTextType.TutorialPostit, "Tutorial Postits" }
};



    [MenuItem("Tools/Localization/Export Excel")]
    public static void Export()
    {
        string path = EditorUtility.SaveFilePanel(
            "Export Localization",
            "",
            "TOF_Localization.xlsm",
            "xlsm"
        );

        LoadLocalizationSettings();

        if (string.IsNullOrEmpty(path))
            return;

        using (var workbook = File.Exists(path)
            ? new XLWorkbook(path)
            : new XLWorkbook())
        {
            HashSet<string> uniqueTexts = new HashSet<string>();

            int totalWords = 0;
            int uniqueWords = 0;

            Dictionary<string, IXLWorksheet> worksheets =
                new Dictionary<string, IXLWorksheet>();

            // Guarda las filas existentes identificadas por ContentID + Key.
            Dictionary<string, Dictionary<string, int>> existingRows =
                new Dictionary<string, Dictionary<string, int>>();

            // Próxima fila disponible por sheet.
            Dictionary<string, int> nextRows =
                new Dictionary<string, int>();

            string[] assets = AssetDatabase.FindAssets("t:ScriptableObject");

            int exportedEntries = 0;
            int addedEntries = 0;
            int skippedAssets = 0;

            foreach (string guid in assets)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);

                ScriptableObject asset =
                    AssetDatabase.LoadAssetAtPath<ScriptableObject>(assetPath);

                if (!(asset is DataType data) ||
                    !(asset is ILocalizable localizable))
                    continue;

                string sheetName;

                if (asset is InGameText inGameText)
                {
                    if (!InGameTextSheetNames.TryGetValue(
                        inGameText.GetInGameTextType(), out sheetName))
                    {
                        Debug.LogWarning(
                            $"No sheet configured for InGameText type: {inGameText.GetInGameTextType()} ({asset.name})");

                        skippedAssets++;
                        continue;
                    }
                }
                else
                {
                    Type assetType = asset.GetType();

                    if (!SheetNames.TryGetValue(assetType, out sheetName))
                        continue;
                }

                Guid contentID;

                try
                {
                    contentID = data.ID;
                }
                catch (FormatException)
                {
                    Debug.LogWarning($"Invalid ID: {asset.name}");
                    skippedAssets++;
                    continue;
                }

                if (contentID == Guid.Empty)
                {
                    Debug.LogWarning($"Asset without ID: {asset.name}");
                    skippedAssets++;
                    continue;
                }

                // Inicializamos la sheet si todavía no la procesamos.
                if (!worksheets.ContainsKey(sheetName))
                {
                    IXLWorksheet worksheet;

                    if (workbook.Worksheets.Contains(sheetName))
                    {
                        worksheet = workbook.Worksheet(sheetName);
                    }
                    else
                    {
                        worksheet = workbook.Worksheets.Add(sheetName);
                    }

                    SetupSheet(worksheet);

                    worksheets.Add(sheetName, worksheet);

                    existingRows.Add(
                        sheetName,
                        GetExistingRows(worksheet)
                    );

                    nextRows.Add(
                        sheetName,
                        (worksheet.LastRowUsed()?.RowNumber() ?? 1) + 1
                    );
                }

                foreach (LocalizationEntry entry in localizable.GetLocalizationEntries())
                {
                    if (string.IsNullOrWhiteSpace(entry.English))
                        continue;

                    IXLWorksheet worksheet = worksheets[sheetName];

                    string entryID = GetEntryID(
                        contentID.ToString(),
                        entry.Key
                    );

                    int wordCount = CountWords(entry.English);
                    totalWords += wordCount;

                    string normalizedText = entry.English.Trim()
                        .Replace("\r\n", "\n")
                        .Replace("\r", "\n");

                    int uniqueWordCount = 0;

                    if (uniqueTexts.Add(normalizedText))
                    {
                        uniqueWordCount = wordCount;
                        uniqueWords += wordCount;
                    }

                    int row;

                    // Si ya existe, reutilizamos esa fila.
                    if (existingRows[sheetName].TryGetValue(entryID, out row))
                    {
                        // No modificamos la columna Spanish.
                    }
                    else
                    {
                        // Si es nueva, agregamos una fila al final.
                        row = nextRows[sheetName]++;
                        existingRows[sheetName].Add(entryID, row);
                        addedEntries++;
                    }

                    // Actualizamos solamente las columnas exportadas desde Unity.
                    worksheet.Cell(row, 1).Value = contentID.ToString();

                    worksheet.Cell(row, 2).Value = asset.name;
                    worksheet.Cell(row, 3).Value = entry.Key;
                    int charactersLimit = GetCharactersLimit(entry, asset);
                    worksheet.Cell(row, 4).Value = charactersLimit;
                    worksheet.Cell(row, 5).Value = entry.Note;
                    worksheet.Cell(row, 6).Value = entry.English;

                    //worksheet.Cell(row, 6).Value = wordCount;
                    //worksheet.Cell(row, 7).Value = uniqueWordCount;

                    exportedEntries++;
                }
            }

            if (worksheets.Count == 0)
            {
                Debug.LogWarning("No localization entries found.");
                return;
            }

            ExportFindableWords(workbook);

            if (File.Exists(path))
                workbook.Save();
            else
                workbook.SaveAs(path);

            Debug.Log(
                $"Localization synchronized! " +
                $"Entries: {exportedEntries}. " +
                $"New entries: {addedEntries}. " +
                $"Skipped assets: {skippedAssets}. " +
                $"Total words: {totalWords}. " +
                $"Unique words: {uniqueWords}."
            );
        }
    }

    private static void SetupSheet(IXLWorksheet worksheet)
    {
        if (worksheet.LastRowUsed() == null)
        {
            worksheet.Cell(1, 1).Value = "ContentID";
            worksheet.Cell(1, 2).Value = "FileName";
            worksheet.Cell(1, 3).Value = "Key";
            worksheet.Cell(1, 4).Value = "CharacterLimit";
            worksheet.Cell(1, 5).Value = "Context / Notes";
            worksheet.Cell(1, 6).Value = "English";
            worksheet.Cell(1, 7).Value = "Spanish";

            // Add Languages

            // worksheet.Cell(1, 2).Value = "Words";
            // worksheet.Cell(1, 3).Value = "Unique Words";

            worksheet.Row(1).Style.Font.Bold = true;
            worksheet.SheetView.FreezeRows(1);

            worksheet.Column(1).Width = 38;
            worksheet.Column(2).Width = 20;
            worksheet.Column(3).Width = 20;
            worksheet.Column(4).Width = 7;
            worksheet.Column(5).Width = 30;
            worksheet.Column(6).Width = 40;
            worksheet.Column(7).Width = 40;

            worksheet.Column(5).Style.Alignment.WrapText = true;
            worksheet.Column(6).Style.Alignment.WrapText = true;
            worksheet.Column(7).Style.Alignment.WrapText = true;
        }
    }

    private static void ExportFindableWords(XLWorkbook workbook)
    {
        const string sheetName = "FindableWords";

        IXLWorksheet worksheet;

        if (workbook.Worksheets.Contains(sheetName))
            worksheet = workbook.Worksheet(sheetName);
        else
            worksheet = workbook.Worksheets.Add(sheetName);

        SetupFindableSheet(worksheet);

        Dictionary<string, int> existingRows = new Dictionary<string, int>();

        foreach (var row in worksheet.RowsUsed().Skip(1))
        {
            string id = row.Cell(1).GetString();

            if (!string.IsNullOrWhiteSpace(id) && !existingRows.ContainsKey(id))
                existingRows.Add(id, row.RowNumber());
        }

        int nextRow = (worksheet.LastRowUsed()?.RowNumber() ?? 1) + 1;

        string[] assets = AssetDatabase.FindAssets("t:WordData");

        int exported = 0;
        int added = 0;

        foreach (string guid in assets)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);

            WordData word = AssetDatabase.LoadAssetAtPath<WordData>(assetPath);

            if (word == null)
                continue;

            Guid contentID;

            try
            {
                contentID = word.ID;
            }
            catch (FormatException)
            {
                Debug.LogWarning($"Invalid ID: {word.name}");
                continue;
            }

            if (contentID == Guid.Empty)
            {
                Debug.LogWarning($"WordData without ID: {word.name}");
                continue;
            }

            string id = contentID.ToString();

            int row;

            if (!existingRows.TryGetValue(id, out row))
            {
                row = nextRow++;
                existingRows.Add(id, row);
                added++;
            }

            worksheet.Cell(row, 1).Value = id;
            worksheet.Cell(row, 2).Value = word.name;
            worksheet.Cell(row, 3).Value = "FindableWordList";
            worksheet.Cell(row, 4).Value = 55;
            worksheet.Cell(row, 5).Value = word.GetFindableWordLocalizationNote();

            worksheet.Cell(row, 6).Value =
                string.Join("\n", word.GetFindableList());

            exported++;
        }

        Debug.Log(
            $"FindableWords synchronized! " +
            $"Exported: {exported}. " +
            $"New entries: {added}."
        );
    }

    private static void SetupFindableSheet(IXLWorksheet worksheet)
    {
        if (worksheet.LastRowUsed() != null)
            return;

        //worksheet.Cell(1, 1).Value = "It is mandatory to add all translated variations of a word to its list!\r\n\r\nGo to the corresponding language column and add each new translation on a separate line.";

        worksheet.Cell(1, 1).Value = "ContentID";
        worksheet.Cell(1, 2).Value = "FileName";
        worksheet.Cell(1, 3).Value = "Key";
        worksheet.Cell(1, 4).Value = "CharacterLimit";
        worksheet.Cell(1, 5).Value = "English";
        worksheet.Cell(1, 6).Value = "Spanish";

        worksheet.Row(1).Style.Font.Bold = true;
        worksheet.SheetView.FreezeRows(1);

        worksheet.Column(1).Width = 38;
        worksheet.Column(2).Width = 25;
        worksheet.Column(3).Width = 25;
        worksheet.Column(4).Width = 10;
        worksheet.Column(5).Width = 50;
        worksheet.Column(6).Width = 50;

        worksheet.Column(5).Style.Alignment.WrapText = true;
        worksheet.Column(6).Style.Alignment.WrapText = true;
    }

    private static Dictionary<string, int> GetExistingRows(
        IXLWorksheet worksheet)
    {
        Dictionary<string, int> rows = new Dictionary<string, int>();

        if (worksheet.LastRowUsed() == null)
            return rows;

        foreach (IXLRow row in worksheet.RowsUsed().Skip(1))
        {
            string contentID = row.Cell(1).GetString().Trim();
            string key = row.Cell(3).GetString().Trim();

            if (string.IsNullOrEmpty(contentID) ||
                string.IsNullOrEmpty(key))
                continue;

            string entryID = GetEntryID(contentID, key);

            // Evitamos duplicados en el índice.
            if (!rows.ContainsKey(entryID))
                rows.Add(entryID, row.RowNumber());
        }

        return rows;
    }

    private static string GetEntryID(string contentID, string key)
    {
        return contentID + "|" + key;
    }

    private static int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return text.Split(
            new char[] { ' ', '\t', '\n', '\r' },
            StringSplitOptions.RemoveEmptyEntries
        ).Length;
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

    private static string EscapeForLog(string value)
    {
        if (value == null)
            return "null";

        return value
            .Replace("\\", "\\\\")
            .Replace("\r", "\\r")
            .Replace("\n", "\\n")
            .Replace("\t", "\\t");
    }

    private static int GetCharactersLimit(
    LocalizationEntry entry,
    ScriptableObject asset)
    {
        if (!(asset is InGameText inGameText))
            return entry.CharactersLimit;

        if (inGameText.GetCharacterLimit() > 0)
            return inGameText.GetCharacterLimit();

        return InGameTextSettings.GetMaxCharacters(inGameText.GetInGameTextType());
    }
}

