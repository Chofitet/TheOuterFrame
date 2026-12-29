using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "New Word", menuName = "Word")]
public class WordData : DataType, IReseteableScriptableObject, ILocalizable
{
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string wordNameNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string FormNameVersionNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string DatabaseNameVersionNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string ProgressorNameVersionNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string ApInformLocationNote;
    [FoldoutGroup("Localize Notes")]
    [SerializeField][TextArea(minLines: 2, maxLines: 3)] string FindableWordNote;

    [Header("Word General Data")]
    [SerializeField] string wordName;
    [SerializeField] List<string> FindableAs = new List<string>();
    [SerializeField] string FormNameVersion;
    [FormerlySerializedAs("Form_DatabaseNameVersion")]
    [SerializeField] string DatabaseNameVersion;
    [SerializeField] bool AddDatabaseVersionOnFindableList = true;
    [SerializeField] string ProgressorNameVersion;
    [SerializeField] string PhoneNumber;
    [SerializeField] bool isAPhoneNumber;
    [SerializeField] ActionGoupType Type;
    [SerializeField] string ApInformLocation;

    [Header("Reports")]
    [SerializeField] List<ReportType> reportTypes = new List<ReportType>();

    [Header("TV News")]
    [SerializeField] List<TVNewType> TVNewTypes = new List<TVNewType>();

    [Header("BD Data")]
    [SerializeField] DataBaseType DBTypes;
    [SerializeField] List<DataBaseType> UpdatedDataBase = new List<DataBaseType>();
    [NonSerialized] DataBaseType CurrentDB;

    [Header("Calls")]
    [SerializeField] List<CallType> CallTypes = new List<CallType>();

    /*[Header("Availability call Window:")]
    [SerializeField] TimeCheckConditional StartTime;
    [SerializeField] TimeCheckConditional EndTime;*/

    [Header("Inactive Conditions")]
    [SerializeField] List<ScriptableObject> InactiveConditions = new List<ScriptableObject>();

    [Header("Erase Conditions")]
    [SerializeField] List<ConditionalClass> EraseConditions = new List<ConditionalClass>();

    [SerializeField] WordData WordThatReplaces;
    [SerializeField] bool CopyHistory;
    [SerializeField] List<DeleteCrossoutWorsd> WordsThatDeletes = new List<DeleteCrossoutWorsd>();

    [NonSerialized] List<StateEnum> stateHistory = new List<StateEnum>();
    [NonSerialized] List<StateEnum> CheckedStateHistory = new List<StateEnum>();
    [NonSerialized] List<StateEnum> DBEntryStateHistory = new List<StateEnum>();
    [NonSerialized] Dictionary<StateEnum, TimeData> StateHistoryTime = new Dictionary<StateEnum, TimeData>();
    [NonSerialized] StateEnum currentState;
    [NonSerialized] private List<ActionState> ActionsStates = new List<ActionState>();
    [NonSerialized] bool isFound;
    [NonSerialized] bool isPhoneNumberFound;
    [NonSerialized] bool isInactive;
    [NonSerialized] List<StateEnum> CurrentDoingActions = new List<StateEnum>();
    [NonSerialized] bool isPlacedInBoad;
    [NonSerialized] bool isPendingToShowLocation = false;
    [NonSerialized] bool WordWasRemember;
    [NonSerialized] bool AppearOnReport = false;
    [NonSerialized] int MemberWordNumPaperModel = 0;

    

    #region GetInputLogic

    public override void ResetScriptableObject()
    {
        stateHistory.Clear();
        CheckedStateHistory.Clear();
        StateHistoryTime.Clear();
        DBEntryStateHistory.Clear();
        currentState = null;
        ActionsStates.Clear();
        isFound = false;
        isPhoneNumberFound = false;
        isInactive = false;
        CurrentDoingActions.Clear();
        isPlacedInBoad = false;
        WordWasRemember = false;
        AppearOnReport = false;
        //MemberWordNumPaperModel = 0;
        //Debug.Log("reseted " + name);
    }


    public void InitSet()
    {
        SetCallsInfo();
        CurrentDB = DBTypes;
        DataBaseEmpy = false;
        SaveFindableAs();
        isFound = false;
        isPhoneNumberFound = false;
        isInactive = false;
        isPlacedInBoad = false;
    }

    public void disableSet()
    {
        RestartFindableAs();
    }

    public TVNewType GetTVnew(StateEnum state)
    {
        return FindInputInList(TVNewTypes, state);
    }

    public ReportType GetReport(StateEnum state)
    {
        if (!state) return null;
        //filtrado por acción
        List<ReportType> ListFilteredByState = new List<ReportType>();

        foreach (ReportType report in reportTypes)
        {
            if (!report) continue;
            if (report.GetAction() == null) continue;
            if (report.GetAction() == state)
            {
                ListFilteredByState.Add(report);
            }
        }

        //Filtrado por cumplimiento de condicional
        foreach (ReportType report in ListFilteredByState)
        {
            if (report.CheckConditionals())
            {
                if (report.GetWasSet()) continue;
                //if (report.CheckIfIsDefault() && GetLastReportOfAnAction(state) != null) continue;

                return report;
            }
        }

        //Devuelve el reporte guardado por último para esa acción para que luego se muestre como acción repetida
        return GetLastReportOfAnAction(state);

    }

    public ReportType GetReportFromState(StateEnum state)
    {
        foreach (ReportType report in reportTypes)
        {
            if (!report) continue;
            if (report.GetState() == state) return report;
        }
        return null;
    }

    public List<ReportType> GetListOfReportFromState(StateEnum state)
    {
        List<ReportType> auxList = new List<ReportType>();

        foreach (ReportType report in reportTypes)
        {
            if (!report) continue;
            if (auxList.Contains(report)) continue;
            if (report.GetState() == state) auxList.Add(report);
        }
        return auxList;
    }
    ReportType GetLastReportOfAnAction(StateEnum state)
    {

        ReportType aux = null;

        string WordName = name;

        foreach (ActionState AS in ActionsStates)
        {
            if (AS.GetState() == state) aux = AS.GetLastReport();
        }
        return aux;
    }

    public void SetDoingAction(StateEnum action, bool isDoing)
    {
        if (isDoing)
        {
            if (CurrentDoingActions.Contains(action)) return;
            CurrentDoingActions.Add(action);
        }
        else
        {
            if (!CurrentDoingActions.Contains(action)) return;
            CurrentDoingActions.Remove(action);
        }
        MarkDirty();
    }

    public bool CheckIfActionIsDoing(StateEnum action)
    {
        foreach (StateEnum currentaction in CurrentDoingActions)
        {
            if (action == currentaction) return true;
        }
        return false;
    }

    public StateEnum GetDoingAction(int i)
    {
        return CurrentDoingActions[i];
    }

    public DataBaseType GetDB()
    {
        GetDataUpdate();
        return CurrentDB;
    }

    public List<CallType> GetCall()
    {
        return CheckForCallInTimeZone();
    }

    public void SetReactionCall(StateEnum state)
    {
        CallType call = FindInputInList(CallTypes, state);
        if (call == default) return;
        call.DefineTimeZone();
    }

    private List<CallType> CheckForCallInTimeZone()
    {
        //Call from Pinchofono every minute to find a call in timeZone
        List<CallType> auxList = new List<CallType>();

        foreach (CallType call in CallTypes)
        {
            if (call.CheckForTimeZone())
            {
                auxList.Add(call);
            }
        }

        return auxList;
    }

    void SetCallsInfo()
    {
        foreach (CallType call in CallTypes)
        {
            if (!call)
            {
                Debug.LogWarning("The word " + GetName(false) + "have a empy call");
                return;
            }
            call.SetWord(this);
        }
    }

    public List<CallType> GetAllCathedCalls()
    {
        List<CallType> auxList = new List<CallType>();

        foreach (CallType call in CallTypes)
        {
            if (call.GetIsCatch())
            {
                auxList.Add(call);
            }
        }

        return auxList;
    }

    public List<CallType> GetAllinDBCalls()
    {
        List<CallType> auxList = new List<CallType>();

        foreach (CallType call in CallTypes)
        {
            if (call.GetWasEnterToDataBase())
            {
                auxList.Add(call);
            }
        }
        return auxList;
    }

    T FindInputInList<T>(List<T> list, StateEnum state) where T : IStateComparable
    {
        T aux = default;

        foreach (T input in list)
        {
            if (input == null) continue;
            if (state == input.GetState())
            {
                aux = input;
            }
        }
        return aux;
    }

    #endregion

    #region ChangeStateLogic
    public void ChangeState(ReportType report)
    {
        StateEnum state = report.GetState();

        string ActualWord = name;

        if (!stateHistory.Contains(state))
        {
            stateHistory.Add(report.GetState());
            StateHistoryTime.Add(report.GetState(), TimeManager.timeManager.GetTime());
        }

        string estados = wordName + ": ";
        foreach (StateEnum s in stateHistory)
        {
            estados += s.name + ", ";
        }

        Debug.Log(estados);

        foreach (ActionState AS in ActionsStates)
        {
            if (AS.GetState() == report.GetAction())
            {
                AS.SetReport(report);
            }
        }

        MarkDirty();
    }
    public bool CheckIfStateWasDone(StateEnum state)
    {
        for (int i = 0; i < stateHistory.Count; i++)
        {
            if (stateHistory[i] == state)
            {
                return true;
            }
        }
        return false;
    }

    public bool CheckIfStateSeenWasDone(StateEnum state)
    {
        for (int i = 0; i < CheckedStateHistory.Count; i++)
        {
            if (CheckedStateHistory[i] == state)
            {
                return true;
            }
        }
        return false;
    }

    public bool CheckIfStateSeenWasEntryInDB(StateEnum state)
    {
        for (int i = 0; i < DBEntryStateHistory.Count; i++)
        {
            if (DBEntryStateHistory[i] == state)
            {
                return true;
            }
        }
        return false;
    }
    public void CheckStateSeen(StateEnum newState)
    {
        CheckedStateHistory.Add(newState);
        MarkDirty();
    }

    public void AddStateInDBEntryStateHistory(StateEnum newState)
    {
        if (DBEntryStateHistory.Contains(newState)) return;
        DBEntryStateHistory.Add(newState);
        MarkDirty();
    }

    public void AddStateInHistory(StateEnum newState)
    {
        if (stateHistory.Contains(newState)) return;
        stateHistory.Add(newState);
        MarkDirty();
    }

    public void CleanStateFromHistory(StateEnum state)
    {
        if (stateHistory.Contains(state))
        {
            stateHistory.Remove(state);
            MarkDirty();
        }
    }



    #endregion

    #region InactiveLogic

    public bool GetInactiveStateSeen()
    {
        return CheckInactiveConditions(2);
    }

    public bool GetInactiveState() {

        return CheckInactiveConditions();
    }
    bool CheckInactiveConditions(int NumOfAlternativeConditional = 1)
    {
        if (isInactive) return true;
        if (InactiveConditions.Count == 0) return false;

        foreach (ScriptableObject conditional in InactiveConditions)
        {
            IConditionable auxInterface = conditional as IConditionable;

            if (!auxInterface.GetStateCondition(NumOfAlternativeConditional))
            {
                return false;
            }
        }
        return true;
    }
    public bool GetEraseState()
    {
        // desactivado el CheckEraseConditions()
        return false;
    }
    bool CheckEraseConditions()
    {
        if (EraseConditions.Count == 0) return false;

        foreach (ConditionalClass conditional in EraseConditions)
        {
            IConditionable auxInterface = conditional.condition as IConditionable;

            bool conditionState = auxInterface.GetStateCondition(2);

            if (!conditional.ifNot)
            {
                conditionState = !conditionState;
            }

            if (conditionState)
            {
                return false;
            }
            conditional.SetDoit(true);
        }

        return true;
    }





    public void SetInactive()
    {
        isInactive = true;
        MarkDirty();
    }

    public DeleteCrossoutWorsd CheckOtherWordDelete(WordData word)
    {
        if (WordsThatDeletes.Count == 0) return null;

        foreach (DeleteCrossoutWorsd dw in WordsThatDeletes)
        {
            dw.SetFound();
            if (dw.GetWord() == word) return dw;
        }

        return null;
    }

    #endregion

    public void GetDataUpdate()
    {
        if (UpdatedDataBase.Count == 0) return;
        foreach (DataBaseType DB in UpdatedDataBase)
        {
            if (DB == null)
            {
                Debug.Log("The word " + GetName(false) + " have a null update database");
                continue;
            }
            if (DB.CheckConditionals() && !DataBaseEmpy)
            {
                CurrentDB = DB;
                //DB.SetWasSetted();
            }
        }

    }
    [NonSerialized] bool DataBaseEmpy;
    public void SetDataBase(DataBaseType DB)
    {
        DataBaseEmpy = true;
        CurrentDB = DB;
    }

    public TVNewType GetVilifiedNew() {
        TVNewType VilifiedNew = null;
        // if(TVNewTypes.Count == 0 && !GetIsAPhoneNumber()) Debug.LogWarning("the word " + GetName() + " dont have a vilified new assigned");
        foreach (TVNewType _new in TVNewTypes)
        {
            if (_new.name.ToLower().Contains("vili"))
            {
                VilifiedNew = _new;
                VilifiedNew.removeCondition();
            }
            else
            {
                //Debug.LogWarning("the word " + GetName() + " dont have a vilified new assigned");
            }
        }
        return VilifiedNew; }

    public string GetName(bool UseTranslation) {

        if (LocalizeSystem.Instance && UseTranslation) return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "word_name", wordName);
        else return wordName;
    }

    public string FindFindableName(string wordCompere, bool comesFromDBTitle = false)
    {
        string aux = "";
        string normalizedWord = RemoveNonWordChars(wordCompere.Trim());

        if (comesFromDBTitle)
            return RemoveNonWordChars(GetDatabaseNameVersion().Trim());

        foreach (string s in LocalizedFindableAs)
        {
            string normalizedFindable = RemoveNonWordChars(s.Trim());

            if (normalizedWord == normalizedFindable)
                aux = normalizedFindable;
        }

        return aux;
    }

    string RemoveNonWordChars(string input)
    {
        StringBuilder sb = new StringBuilder(input.Length);

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];

            if (char.IsLetterOrDigit(c) || c == '_')
                sb.Append(c);
        }

        return sb.ToString();
    }

    public string GetFormNameVersion()
    {
        if (FormNameVersion == "") return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "word_name", wordName);
        else return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "form_name_version", FormNameVersion);
    }
    public string GetDatabaseNameVersion()
    {
        if (DatabaseNameVersion == "") return GetFormNameVersion();
        else return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "data_base_name_version", DatabaseNameVersion);
    }
    public string GetProgressorNameVersion()
    {
        if (ProgressorNameVersion == "") return GetFormNameVersion();
        else return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "progressor_base_name_version", ProgressorNameVersion); 
    }


    public string GetPhoneNumber() { return PhoneNumber; }
    public bool GetIsPhoneNumberFound() { return isPhoneNumberFound; }
    public void SetIsPhoneNumberFound()
    {
        isPhoneNumberFound = true;
        MarkDirty();
    }
    public bool GetIsAPhoneNumber() { return isAPhoneNumber; }

    public List<CallType> GetListOfCalls() { return CallTypes; }

    public void SetListOfCalls(List<CallType> list) { CallTypes = list; }

    public ActionGoupType GetActionGroupType() { return Type; }

    public WordData GetWordThatReplaces() { return WordThatReplaces; }
    public bool GetCopyHistory() { return CopyHistory; }
    public List<StateEnum> GetHistorySeen() { return CheckedStateHistory; }
    public List<StateEnum> GetHistory() { return stateHistory; }
    public List<ActionState> GetActionStatesList() { return ActionsStates; }
    public string GetApInformLocation() { return ApInformLocation; }
    public bool SetIsPendingToShowLocation(bool x) => isPendingToShowLocation = x; 
    public bool GetIsPendingToShowLocation() { return isPendingToShowLocation; }
    public void SetWordWasRemember() { 
        WordWasRemember = true;
        MarkDirty();
    }
    public bool GetWordWasRemember() { return WordWasRemember; }
    public void SetListOfActions(List<StateEnum> actions)
    {
        ActionsStates.Clear();
        foreach (StateEnum state in actions)
        {
            
            ActionsStates.Add(new ActionState(state));
            MarkDirty();
        }
    }

    public void CleanHistory()
    {
        stateHistory.Clear();
        CheckedStateHistory.Clear();
        MarkDirty();
    }

    public void ReplaceHistory(WordData oldword)
    {
        stateHistory.Clear();
        CheckedStateHistory.Clear();
        ActionsStates.Clear();

        foreach (StateEnum state in oldword.GetHistory())
        {
            stateHistory.Add(state);
        }
        foreach (StateEnum state in oldword.GetHistorySeen())
        {
            CheckedStateHistory.Add(state);
        }

        if (oldword.GetIsPhoneNumberFound()) SetIsPhoneNumberFound();

        ActionsStates = oldword.GetActionStatesList().Select(x => new ActionState(x)).ToList();

        MarkDirty();

        //chequear si al remplazarse, tiene el mismo vilify, conservar el lastReport de la ccion vilify
        // Si no, setearlo a null

        /* ReportType vilifyOldWord = oldword.GetVilifyReport();
         ReportType vilifyNewWord = GetVilifyReport();

         if (!vilifyOldWord) return;
         if(!vilifyNewWord) return;

         if (vilifyNewWord != vilifyOldWord) ActionsStates[8].SetReport(null);*/
    }

    public void DeleteFoundAsWord(string foundAsTxt)
    {
        string WordToRemove = "";

        foreach(string s in FindableAs)
        {
            if(foundAsTxt == s)
            {
                WordToRemove = s;
            }
        }

        FindableAs.Remove(WordToRemove);
    }

    List<string> InitFindableAs;
    List<string> LocalizedFindableAs;

    void SaveFindableAs()
    {
        InitFindableAs = new List<string>(FindableAs);
        AddFormDataBaseOnFindableAs();

        LocalizedFindableAs = new List<string>(FindableAs);
        List<string> auxLocalizedFindableAs = new List<string>();

        if (LocalizeSystem.Instance) auxLocalizedFindableAs = LocalizeSystem.Instance.GetLocalizedFindableWords(ID.ToString(), FindableAs);

        LocalizedFindableAs = FindableAs
        .Concat(auxLocalizedFindableAs)
        .Where(x => !string.IsNullOrWhiteSpace(x))
        .Distinct()
        .ToList();

    }

    void RestartFindableAs()
    {
        FindableAs = new List<string>(InitFindableAs);
        LocalizedFindableAs.Clear();
    }

    public List<string> GetFindableList() { return FindableAs; }

    void AddFormDataBaseOnFindableAs()
    {
        if (DatabaseNameVersion != "" && AddDatabaseVersionOnFindableList) FindableAs.Add(LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "data_base_name_version", DatabaseNameVersion));
    }

    public TimeData GetTimeOfState(StateEnum state)
    {
        foreach (StateEnum s in StateHistoryTime.Keys)
        {
            if (s == state)
            {
                return StateHistoryTime[s];
            }
        }
        return new TimeData(0,0,0);
    }

    public void SetIsFound(bool x = true)
    {
        isFound = x;

        if(ApInformLocation != "")
        {
            isPendingToShowLocation = true;
        }
        MarkDirty();
    }

    public string GetWordFirstLocationAppear()
    {
        if (!isPendingToShowLocation) return string.Empty;
        else return LocalizeSystem.Instance.GetLocalizedText(ID.ToString(), "ap_inform_location", ApInformLocation);
    }

    public void SetAppearOnReport()
    {
        AppearOnReport = true;
        MarkDirty();
    }
    public bool GetAppearOnReport() { return AppearOnReport; }

    public bool GetIsFound() { return isFound;}

   public void SetPlacedInBoard()
    {
        isPlacedInBoad = true;
        MarkDirty();
    }

    public void SetMemberWordNumPaperModel(int x)
    {
        MemberWordNumPaperModel = x;
        //MarkDirty();
    }

    public int GetMemberWordNumPaperModel() { return MemberWordNumPaperModel; }

    public bool GetPlacedInBoard() { return isPlacedInBoad; }

    public List<ReportType> GetReportList() { return reportTypes; }

    public WordData MarkWordsWordThatReplaceRetroactive()
    {
        WordData LastWord = GetWordThatReplaces();
        WordData currentWord = GetWordThatReplaces();
        WordData auxWord = GetWordThatReplaces();

        while (currentWord != null)
        {
            currentWord.SetIsFound();
            MarkDirty();

            auxWord = currentWord;

            currentWord = currentWord.GetWordThatReplaces();

            if (currentWord == auxWord) break;
        }

        return LastWord;
    }

    public List<WordData> SearchForWordsThatReplaceRetroactive()
    {
        List<WordData> words = new List<WordData>();

        WordData currentWord = GetWordThatReplaces();
        WordData auxWord = GetWordThatReplaces();

        while (currentWord != null)
        {
            auxWord = currentWord;

            words.Add(currentWord);

            currentWord = currentWord.GetWordThatReplaces();

            if (currentWord == auxWord) break;
        }

        return words;
    }

    ReportType GetVilifyReport()
    {
        foreach (ReportType report in reportTypes)
        {
            if (report.name.ToLower().Contains("vili"))
            {
                return report;
            }
        }
        return null;
    }

    public string GetFindableWordLocalizationNote() { return FindableWordNote; }

    public IEnumerable<LocalizationEntry> GetLocalizationEntries()
    {
        yield return new LocalizationEntry(
            "word_name",
            nameof(wordName),
            wordName,
            wordNameNote,
            25
        );

        /*foreach(string findableAs in FindableAs)
        {
            yield return new LocalizationEntry(
            "findable_as",
            nameof(FindableAs),
            findableAs,
            60
        );
        }*/

        yield return new LocalizationEntry(
            "form_name_version",
            nameof(FormNameVersion),
            FormNameVersion,
            FormNameVersionNote,
            25
        );
        yield return new LocalizationEntry(
            "data_base_name_version",
            nameof(DatabaseNameVersion),
            DatabaseNameVersion,
            DatabaseNameVersionNote,
            25
        );
        yield return new LocalizationEntry(
            "progressor_base_name_version",
            nameof(ProgressorNameVersion),
            ProgressorNameVersion,
            ProgressorNameVersionNote,
            25
        );
        yield return new LocalizationEntry(
            "ap_inform_location",
            nameof(ApInformLocation),
            ApInformLocation,
            ApInformLocationNote,
            24

        );
    }

}


[Serializable]
public class ActionState
{
    StateEnum state;
    ReportType LastReport = null;

    public ActionState(StateEnum _state)
    {
        state = _state;
    }

    public ActionState(ActionState other)
    {
        state = other.state;
        LastReport = other.LastReport; 
    }


    public StateEnum GetState() { return state; }
    public ReportType GetLastReport() { return LastReport; }
    public void SetReport(ReportType report){ LastReport = report; }
}

[Serializable]
public class DeleteCrossoutWorsd
{
    [SerializeField] WordData word;
    [SerializeField] deleteType DeleteType;

    public enum deleteType
    {
        Erase,
        CrossOut,
    }

    public void SetFound()
    {
        word.SetIsFound();
    }

    public WordData GetWord() { return word; }
    public bool isErase()
    {
        if (DeleteType == deleteType.Erase) return true;
        else return false;
    }
}