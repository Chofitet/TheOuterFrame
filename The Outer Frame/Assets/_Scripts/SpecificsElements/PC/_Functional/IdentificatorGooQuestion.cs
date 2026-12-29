using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Question", menuName = "Content/Identificator Goo Question")]
public class IdentificatorGooQuestion : ContentType, ILocalizable
{
    [SerializeField] string question;
    [SerializeField] List<string> answers;
    [SerializeField] int correctAnswer;
    int NumPage;

    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string questionNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string headlineTwoLinesNote;
    public void SetPage(int page)
    {
        NumPage = page;
    }
    public int GetPage() { return NumPage; }

    public string GetQuestion() { return question; }
    public List<string> GetAnswers() { return answers; }
    public int GetCorrectAnswer() { return correctAnswer; }

    public override string GetText() { return null; }

    public override string GetTextSecundary() { return null; }

    public override IEnumerable<LocalizationEntry> GetLocalizationEntries()
    {
        yield return new LocalizationEntry(
          "question",
          nameof(question),
          question,
          questionNote,
          120
      );

        foreach(string ans in answers)
        {
            yield return new LocalizationEntry(
          $"answer{answers.IndexOf(ans)}",
          nameof(ans),
          ans,
          "", // no implemented
          113
      );

        }
    }
}
