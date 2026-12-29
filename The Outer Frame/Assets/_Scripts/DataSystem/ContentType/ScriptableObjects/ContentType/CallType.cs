using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using static Cinemachine.CinemachineOrbitalTransposer;

[CreateAssetMenu(fileName = "New Call", menuName ="Calls")]
public class CallType : ContentType, IStateComparable, IReseteableScriptableObject,  ILocalizable
{
    
    [Header("StartTime")]
    [SerializeField] int StartHour;
    [SerializeField] int StartMinute;
    [Header("EndTime")]
    [SerializeField] int EndHour;
    [SerializeField] int EndMinute;

    [NonSerialized] TimeCheckConditional StartTime;
    [NonSerialized] TimeCheckConditional EndTime;


    [Header("Reaction Call")]
    [SerializeField] StateEnum state;
    [SerializeField] int DelayToShowCallInMinutes = 30;
    [SerializeField] int CatchWindowInMinutes = 30;

    [Header("Common Properties")]
    [SerializeField] string From;
    [SerializeField] string To;
    [SerializeField] [TextArea(minLines: 3, maxLines: 10)] string Dialogue;
    [SerializeField] [TextArea(minLines: 3, maxLines: 10)] string IterruptedDialogue;
    [SerializeField] bool Uninterruptible;

    [SerializeField] List<WordData> Involved = new List<WordData>(); 
    
    [SerializeField] List<ConditionalClass> Conditions = new List<ConditionalClass>();
    [SerializeField] bool isOrderMatters;

    [NonSerialized] private bool isCatch;
    [NonSerialized] private bool isInterrupted;
    [NonSerialized] WordData word;
    [NonSerialized] private bool wasEnterToDataBase;
    [NonSerialized] TimeData CachedStartTime;
    [NonSerialized] TimeData CachedFinishTime;


    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string DialogueNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string InterruptedDialogueNote;

    public override void ResetScriptableObject()
    {
        isCatch = false;
        isInterrupted = false;
        word = null;
        wasEnterToDataBase = false;
        CachedStartTime = new TimeData(0, 0, 0);
        CachedFinishTime = new TimeData(0, 0, 0);
        StartTime = new TimeCheckConditional();
        EndTime = new TimeCheckConditional();

    }

    public string GetDialogue() {
        if (!isInterrupted) return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "Dialogue", Dialogue);
        else return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "Iterrupted Dialogue", IterruptedDialogue); 
    }
    public override string GetText() { return Dialogue; }
    public override string GetTextSecundary(){return IterruptedDialogue;}
    public void SetCached(bool x)
    {
        isCatch = x;
        if (x) SetTimeWhenWasDone();
        else CompleteTime = new TimeData(0,0,0);

        MarkDirty();
    }
    public bool GetIsCatch() { return isCatch; }

    public void SetWasEnterToDataBase(bool x)
    {
        wasEnterToDataBase = x;
        MarkDirty();
    }
    public bool GetWasEnterToDataBase() { return wasEnterToDataBase; }

    public string GetFrom() { return From; }
    public string GetTo() { return To; }


    public List<WordData> GetInvolved() { return Involved; }

    public void SetIsinterrrupted() { if (!Uninterruptible)
        {
            isInterrupted = true;
            MarkDirty();
        }
    }
    public StateEnum GetState() { return state; }

    public void SetCachedStartTime(TimeData time) 
        {
            CachedStartTime = time;
            MarkDirty();
        }
    public void SetCachedFinishTime(TimeData time) { 
        CachedFinishTime = time;
        MarkDirty();
        }

    public TimeData GetCachedStartTime() { return CachedStartTime; }
    public TimeData GetCachedFinishTime() {  return CachedFinishTime; }


    public void SetWord(WordData _word)
    {
        word = _word;
        StartTime = new TimeCheckConditional();
        EndTime = new TimeCheckConditional();
        StartTime.Initialize(true, 0, StartHour, StartMinute);
        EndTime.Initialize(false, 0, EndHour, EndMinute);
        MarkDirty();
    }

    public WordData GetWord() { return word; }

    private TimeData CompleteTime;
    public void SetTimeWhenWasDone()
    {
        CompleteTime = TimeManager.timeManager.GetTime();
    }

    public TimeData GetTimeWhenWasDone() { return CompleteTime; }

    public void DefineTimeZone()
    {
        TimeData ActualTime = TimeManager.timeManager.GetTime();

        TimeData FixedStartTime = AddMinutesToTime(ActualTime, DelayToShowCallInMinutes);
        StartTime = ScriptableObject.CreateInstance<TimeCheckConditional>();
        StartTime.Initialize(true, FixedStartTime.Day, FixedStartTime.Hour, FixedStartTime.Minute);

        TimeData FixedEndTime = AddMinutesToTime(ActualTime, DelayToShowCallInMinutes + CatchWindowInMinutes);
        EndTime = ScriptableObject.CreateInstance<TimeCheckConditional>();
        EndTime.Initialize(false, FixedEndTime.Day, FixedEndTime.Hour, FixedEndTime.Minute);

        Debug.Log("Defined Time Zone. Start: " + FixedStartTime.ToString() + " Ends: " + FixedEndTime.ToString());
        MarkDirty();
    }

    private TimeData AddMinutesToTime(TimeData time, int minutesToAdd)
    {
        int totalMinutes = time.Minute + minutesToAdd;
        int extraHours = totalMinutes / 60;
        int finalMinutes = totalMinutes % 60;

        int totalHours = time.Hour + extraHours;
        int extraDays = totalHours / 24;
        int finalHours = totalHours % 24;

        int finalDays = time.Day + extraDays;

        return new TimeData
        {
            Day = finalDays,
            Hour = finalHours,
            Minute = finalMinutes
        };
    }

    public bool CheckForTimeZone()
    {
        if (!StartTime || !EndTime) return false;
        if (StartTime.GetStateCondition() && EndTime.GetStateCondition()) return true;
        else return false;
    }

    public bool CheckForConditionals()
    {

        if (Conditions == null) return true;

        foreach (ConditionalClass conditional in Conditions)
        {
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

        if (isOrderMatters) return CheckIfConditionalAreInOrder();
        else
        {
            return true;
        }
    }

    bool CheckIfConditionalAreInOrder()
    {
        List<int> nums = new List<int>();

        foreach (ConditionalClass conditional in Conditions)
        {
            IConditionable auxInterface = conditional.condition as IConditionable;

            if (auxInterface.CheckIfHaveTime())
            {
                nums.Add(auxInterface.GetTimeWhenWasComplete().GetTimeInNum());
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

    public IEnumerable<LocalizationEntry> GetLocalizationEntries()
    {
        yield return new LocalizationEntry(
            "Dialogue",
            nameof(Dialogue),
            Dialogue,
            DialogueNote,
            1600
        );

        yield return new LocalizationEntry(
            "Iterrupted Dialogue",
            nameof(IterruptedDialogue),
            IterruptedDialogue,
            InterruptedDialogueNote,
            1600
        );
    }
}
