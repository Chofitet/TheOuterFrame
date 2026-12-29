using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Report", menuName = "Report")]
public class ReportType : ContentType, IStateComparable, IReseteableScriptableObject
{
    // [localization dropdown]

    
    

    [SerializeField] StateEnum Action;
    [SerializeField] StateEnum state;
    [SerializeField] bool isAutomatic;
    [SerializeField] int ChangeTimeOfAction;
    [SerializeField][TextArea(minLines: 3, maxLines: 10)] string Text;
    [SerializeField][TextArea(minLines: 3, maxLines: 10)] string TextForRepetition;
    [SerializeField] string CustomStatus;
    [SerializeField] List<PhotoInfo> Photos = new List<PhotoInfo>();
    [SerializeField] List<ConditionalClass> Conditionals;
    [SerializeField] ObjectToPrint ObjectType;
    [SerializeField] bool isOrderMatters;
    [SerializeField] bool AgentDown;
    [SerializeField] int AgentRecoveryTime = 0;
    [SerializeField] bool TriggerDrawerAnim;
    [SerializeField] bool DeleteDBReport;
    [SerializeField] bool SecondToLastReport;
    [SerializeField] bool LastReport;
    [NonSerialized] bool wasSet;
    [NonSerialized] bool doing;
    [NonSerialized] bool wasRegisteredInDB;

    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string TextNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string TextForRepetitionNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string CustomStatusNote;

    public StateEnum GetState() { return state; }
    public StateEnum GetAction() { return Action; }
    public override string GetText() 
        {
            return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "text", Text);
        }

    public override string GetTextSecundary(){ return TextForRepetition;}
    public string GetTextForRepetition() { return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "text_for_repetition", TextForRepetition);}
    public int GetChangeTimeOfAction() { return ChangeTimeOfAction; }

    public List<PhotoInfo> GetReportImage() { return Photos; }
    public bool GetKillAgent() { return AgentDown; }
    public int GetAgentRecoveryTime() { return AgentRecoveryTime; }

    public bool GetSecondToLastReport() { return SecondToLastReport; }

    public string GetCustomStatus() { return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "custom_status", CustomStatus); }

    private TimeData CompleteTime;
    public void SetTimeWhenWasDone()
    {
        CompleteTime = TimeManager.timeManager.GetTime();
    }

    //public List<FindableWordData> findableWords;

    private void OnEnable()
    {

        if (!state)
        {
            state = ScriptableObject.CreateInstance<StateEnum>();

            state.name = this.name + "_State";
        }
    }


    public override void ResetScriptableObject()
    {
        wasSet = false;
        doing = false;
        wasRegisteredInDB = false;
    }

    public TimeData GetTimeWhenWasDone() { return CompleteTime; }

    public bool GetWasSet() { return wasSet; }

    public void SetWasSet()
    {
        wasSet = true;
        MarkDirty();
    }
    public bool GetIsAutomatic() { return isAutomatic; }

    public void SetDoing(bool x) { 
        doing = x;
        MarkDirty();
    }

    public bool getDoing() { return doing; }

    public void setwasRegisteredInDB()
    {
        wasRegisteredInDB = true;
        MarkDirty();
    }

    public bool GetIsTheLastReport() { return LastReport; }

    public bool GetwasRegisteredInDB() { return wasRegisteredInDB; }

    public bool GetTriggerDrawerAnim() { return TriggerDrawerAnim; }

    public ObjectToPrint GetObjectToPrint() { return ObjectType; }

    public bool GetDeleteDBRepoert() { return DeleteDBReport; }

    public bool CheckIfIsDefault()
    {
        if (!state) return false;
        if (Action == state)
        {
            return true;
        }
        else return false;
    }
    public bool CheckConditionals()
    {
        //fue mostrado ya 
        if (wasSet) return false;

        //es el estado default
        if (Conditionals == null) return true;

        foreach (ConditionalClass conditional in Conditionals)
        {
            IConditionable auxInterface = conditional.condition as IConditionable;

            bool conditionState = auxInterface.GetStateCondition();

            //Debug.Log("last compete conditional of " + auxInterface + " is " + auxInterface.GetLastCompletedConditional());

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

        foreach (ConditionalClass conditional in Conditionals)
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

    public override IEnumerable<LocalizationEntry> GetLocalizationEntries()
    {
        yield return new LocalizationEntry(
           "text",
           nameof(Text),
           Text,
           TextNote,
           645 //with 2 photos
       );

        yield return new LocalizationEntry(
            "text_for_repetition",
            nameof(TextForRepetition),
            TextForRepetition,
            TextForRepetitionNote,
            645
        );

        yield return new LocalizationEntry(
            "custom_status",
            nameof(CustomStatus),
            CustomStatus,
            CustomStatusNote,
            20
        );

        foreach(PhotoInfo info in Photos)
        {
            yield return new LocalizationEntry(
             $"photo_text_{info.id}",
            nameof(info.text),
            info.text,
            info.LocalizationNote,
            50
        );
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        foreach (PhotoInfo info in Photos)
        {
            info.EnsureID();
            info.SetReportID(ID.ToString());
        }
    }
#endif

}
[Serializable]
public class ConditionalClass
{
    public ScriptableObject condition;
    public bool ifNot;

    [NonSerialized]public bool Doit;
    public void SetDoit(bool x = false)
    {
         Doit = x;
    }

    public ConditionalClass(WordData word, StateEnum state, bool ifNot = false)
    {
        WordStateConditional conditional = ScriptableObject.CreateInstance<WordStateConditional>();
        conditional.SetWord(word);
        conditional.SetState(state);
        condition = conditional;
    }

}

    

[Serializable]
public class PhotoInfo
{
    public string text;
    public Sprite photo;
    [HideInInspector] public string id;
    [HideInInspector] public string reportID;
    public string LocalizationNote;
    public string GetText()
    {
        return LocalizeSystem.Instance.GetLocalizedText(reportID, $"photo_text_{id}", text);
    }
    
#if UNITY_EDITOR
    public void EnsureID()
    {
        if (string.IsNullOrEmpty(id))
            id = Guid.NewGuid().ToString();
    }

    public void SetReportID(string id)
    {
        reportID = id;
    }
#endif
}

public enum ObjectToPrint
{
    report,
    Candy1,
    Candy2
}