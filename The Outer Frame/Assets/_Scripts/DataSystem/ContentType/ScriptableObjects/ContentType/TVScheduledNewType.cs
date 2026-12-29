using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "New ScheduledNew", menuName = "News/ScheduledNew")]
public class TVScheduledNewType : ContentType, INewType, IReseteableScriptableObject, IPopUp, IAnalytics, ILocalizable
{
    [TextArea(minLines: 3, maxLines: 10)][SerializeField] string headline;
    [TextArea(minLines: 3, maxLines: 10)][SerializeField] string headlineTwoLines;
    [SerializeField][TextArea(minLines: 3, maxLines: 10)] string text;
    [SerializeField] NewType newType;
    [TextArea(minLines: 3, maxLines: 10)][SerializeField] string CustomAclarationAlert;
    [SerializeField] Sprite image;
    [SerializeField] int channel;
    [SerializeField] int Priority = 1;
    [SerializeField] int alertLevelIncrement;
    [SerializeField] bool Emergency;
    [HideInInspector][SerializeField] int Day;
    [SerializeField] int Hour;
    [SerializeField] int Minute;
    [SerializeField] int MinTransmitionTime = 10;
    [SerializeField] List<ConditionalClass> Conditions = new List<ConditionalClass>();

    [SerializeField] List<ConditionalClass> ReplacedIf = new List<ConditionalClass>();
    [SerializeField] bool isOrderMatters;

    [SerializeField] TVScheduledNewType ReplacedBy;
    [NonSerialized] bool wasStremed;
    [NonSerialized] TimeData TimeStreamedEnds;

    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string headlineNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string headlineTwoLinesNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string textNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string CustomAclarationAlertNote;

    public override void ResetScriptableObject()
    {
        wasStremed = false;
        TimeStreamedEnds = new TimeData(0,0,0);
    }

    //Lista de condicionantes y chequeo de si son true todas para desactivar o reprogramar noticia

    public TimeData GetTimeToShow() { return new TimeData(Day, Hour, Minute); }
    public string GetHeadline() { return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "Headline", headline); }

    public bool GetIfIsAEmergency() { return Emergency; }

    public int GetMinTransmitionTime() { return MinTransmitionTime; }

    public void SetTimeStreamedEnds(TimeData time)
    {
        TimeStreamedEnds = time;
        MarkDirty();
    }

    Sprite INewType.GetNewImag() { return image; }

    public TVScheduledNewType GetNew()
    {
        if (CheckForConditionals(ReplacedIf))
        {
            if (!ReplacedBy) return this;
            return ReplacedBy;
        }
        else return this;
    }

    public override string GetText() { return text; }
    public override string GetTextSecundary()
    {
        if (headline != "") return headline;
        else return headlineTwoLines;
    }

    public bool CheckForConditionals(List<ConditionalClass> list)
    {
        if (list.Count == 0) return true;
        foreach (ConditionalClass conditional in list)
        {
            if (conditional.condition is not IConditionable)
            {
                Debug.LogWarning(conditional.condition + " is not a valid conditional");
                return false;
            }
            IConditionable auxInterface = conditional.condition as IConditionable;

            bool conditionState = auxInterface.GetStateCondition();

            if (!conditional.ifNot)
            {
                conditionState = !conditionState;
            }

            if (conditionState)
            {
                return false;
            }
        }

        if (isOrderMatters) return CheckIfConditionalAreInOrder(list);
        else return true;
    }

    bool CheckIfConditionalAreInOrder(List<ConditionalClass> list)
    {
        List<int> nums = new List<int>();

        foreach (ConditionalClass conditional in list)
        {
            IConditionable auxConditional = conditional.condition as IConditionable;

            if (auxConditional.CheckIfHaveTime())
            {
                nums.Add(auxConditional.GetTimeWhenWasComplete().GetTimeInNum());
            }

        }

        for (int i = 0; i < nums.Count - 1; i++)
        {
            if (nums[i] > nums[i + 1])
            {
                return false;
            }
        }

        return true;
    }

    public int GetIncreaseAlertLevel()
    {
        return alertLevelIncrement;
    }

    public string GetNewText()
    {
        return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "Text", text);
    }

    public bool GetStateConditionalToAppear()
    {
        TimeData timeNew = GetTimeToShow();
        TimeData ActualTime = TimeManager.timeManager.GetTime();

        if (timeNew.Day == ActualTime.Day && timeNew.Hour == ActualTime.Hour && timeNew.Minute == (ActualTime.Minute))
        {
            if (CheckForConditionals(Conditions))
            {
                return true;
            }
        }
        return false;
    }

    public int GetTimeToAppear()
    {
        return 0;
    }

    public int GetChannelNum()
    {
        return channel;
    }

    public int GetPriority()
    {
        return Priority;
    }

    public void SetWasStreamed()
    {
        wasStremed = true;
        MarkDirty();
    }

    public bool GetWasStreamed()
    {
        return wasStremed;
    }

    public string GetHeadline2()
    {
        return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "Headline Two Lines", headlineTwoLines);
    }

    public NewType GetNewType()
    {
        return newType;
    }

    public AnalyticsEntry GetAnalyticsData()
    {
        return new AnalyticsEntry
        {
            ID = ID.ToString(),
            CompletedTime = GetTimeToShow(),
            FinishedTime = TimeStreamedEnds,
            WasDone = wasStremed
        };
    }

    public void SetStremedTime(TimeData time)
    {
        //no implemented. Time Already schedule
    }

    public IEnumerable<LocalizationEntry> GetLocalizationEntries()
    {
        yield return new LocalizationEntry(
            "Headline",
            nameof(headline),
            headline,
            headlineNote,
            33
        );

        yield return new LocalizationEntry(
            "Headline Two Lines",
            nameof(headlineTwoLines),
            headlineTwoLines,
            headlineTwoLinesNote,
            78
        );

        yield return new LocalizationEntry(
            "Text",
            nameof(text),
            text,
            textNote,
            215
        );

        yield return new LocalizationEntry(
            "Custom Aclaration Alert",
            nameof(CustomAclarationAlert),
            CustomAclarationAlert,
            CustomAclarationAlertNote,
            73
        );
    }

    //POPUP implementation

    public string PopupText
    {
        get { return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "Custom Aclaration Alert", CustomAclarationAlert); }
    }

    public PopUpType PopUpType
    {
        get
        {
            if (alertLevelIncrement > 0) return PopUpType.bad;
            if (alertLevelIncrement < 0) return PopUpType.None;
            return PopUpType.common;
        }
    }
}
