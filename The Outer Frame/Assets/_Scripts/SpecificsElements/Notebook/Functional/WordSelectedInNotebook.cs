using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using Unity.VisualScripting;

public class WordSelectedInNotebook : MonoBehaviour
{
    public static WordSelectedInNotebook Notebook { get; private set; }
    [SerializeField] GameEvent OnSelectedWordInNotebook;
    [SerializeField] GameEvent OnSlidePhones;
    [SerializeField] GameEvent OnShowWordsNotebook;
    [SerializeField] GameEvent OnShowNumNotebook;
    [SerializeField] GameEvent OnDelayNotChangeView;
    [SerializeField] GameEvent OnButtonElementClick;
    [SerializeField] GameEvent OnRefreshNotebook;
    [SerializeField] GameEvent OnRemoveEraceInstance;
    [SerializeField] GameEvent OnTaked4Words;
    WordData SelectedWord;
    bool isInTutorial;

    List<WordData> WordsFound = new List<WordData>();
    public List<WordData> WordsfromBeginning = new List<WordData>();

    [Header("Final ShortCut")]
    [SerializeField] bool TriggerFinal;
    public List<WordData> WordsToTriggerFinal= new List<WordData>();

    private void Awake()
    {

        if (Notebook != null && Notebook != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Notebook = this;
        }

    }

    public void AddWordToNotebook(Component sender, object obj)
    {
        WordData word = (WordData)obj;
        if (!word) return;

        if (!word.GetIsAPhoneNumber()) AddWord(word);
        else AddNumber(word);
        OnRefreshNotebook?.Invoke(this, null);
        if(WordsFound.Count == 4 && isInTutorial) OnTaked4Words?.Invoke(this, null);
    }

    bool AddWordsToRememberOnce;
    public void AddWordsToRemember(Component sender, object obj)
    {
        if (AddWordsToRememberOnce) return;

        List<WordData> wordsToRemember = (List<WordData>)obj;

        StartCoroutine(AddWordsToRememberCoroutine(wordsToRemember));

        AddWordsToRememberOnce = true;
    }

    IEnumerator AddWordsToRememberCoroutine(List<WordData> wordsToRemember)
    {
        foreach (WordData word in wordsToRemember)
        {
            AddWordToNotebook(null, word);

            yield return new WaitForSeconds(0.8f);
        }
    }

    void AddWord(WordData word, bool isDirectly = false)
    {
        OnDelayNotChangeView?.Invoke(this, 1f);

        if (word.GetIsFound()) return;
        if (word.GetWordThatReplaces())
        {
            ReplaceWordInList(word.MarkWordsWordThatReplaceRetroactive(), word);
        }
        else
        {
            WordsFound.Add(word);
        }

        if (!isDirectly) OnSlidePhones?.Invoke(this, false);
        DeleteOtherWords(word);
        OnShowWordsNotebook?.Invoke(this, word);
        OnShowNumNotebook?.Invoke(this, word);

        /*if(word.GetPhoneNumber() != "" ) comentado porque sacamos esta funcionalidad, el numero solo se puede encontrar a si mismo
        {
            StartCoroutine(SlideDelay(IsNumAlreadyInList(word), word, isDirectly));
            OnDelayNotChangeView?.Invoke(this, 1f);
        }*/


    }
    void AddNumber(WordData num, bool isDirectly = false)
    {
        if (IsWordAlreadyExist(num).Count == 0)
        {
            WordsFound.Add(num);
            OnDelayNotChangeView?.Invoke(this, 2f);
        }
        else
        {
            foreach(WordData w in IsWordAlreadyExist(num))
            {
                w.SetIsPhoneNumberFound();
            }
        }
        num.SetIsPhoneNumberFound();
        if (!isDirectly) OnSlidePhones?.Invoke(this,true);
        OnShowNumNotebook?.Invoke(this, num);
        
    }

    void a(WordData word)
    {
        word.SetIsPhoneNumberFound();
    }

    bool isNotebookDown;
    IEnumerator SlideDelay(WordData num, WordData word, bool isDirectly = false)
    {
        yield return new WaitForSeconds(1.1f);
        if(!isNotebookDown && !isDirectly) OnSlidePhones?.Invoke(this, true);
        if(!num) OnShowNumNotebook?.Invoke(this, word);
        else OnShowNumNotebook?.Invoke(this, word);
        yield return new WaitForSeconds(1.1f);

        if (!isNotebookDown && !isDirectly) OnSlidePhones?.Invoke(this, false);
    }

    WordData IsNumAlreadyInList(WordData word)
    {
        WordData aux = null;
        foreach(WordData num in WordsFound)
        {
            if (!num.GetIsAPhoneNumber()) continue;
            if(num.GetName(false) == word.GetPhoneNumber())
            {
                aux = num;
                
            }
        }
        WordsFound.Remove(aux);
        return aux;
    }

    List<WordData> IsWordAlreadyExist(WordData Num)
    {
        List<WordData> WordsWithNumber = new List<WordData>();
        foreach(WordData word in WordsFound)
        {
            if(word.GetPhoneNumber() == Num.GetPhoneNumber())
            {
                WordsWithNumber.Add(word);
                continue;
            }
        }
        return WordsWithNumber;
    }

    void ReplaceWordInList(WordData oldWord, WordData newWord)
    {
        int index = WordsFound.IndexOf(oldWord);
        if (index != -1)
        {
            WordsFound[index] = newWord;
            if (oldWord.GetIsPhoneNumberFound()) newWord.SetIsPhoneNumberFound();
            if(newWord.GetCopyHistory()) newWord.ReplaceHistory(oldWord);
        }
        else
        {
            oldWord.SetIsFound();
            WordsFound.Add(newWord);
        }
    }

    void DeleteOtherWords(WordData word)
    {
        foreach(WordData _word in WordsFound)
        {
            DeleteCrossoutWorsd DeleteInfo = word.CheckOtherWordDelete(_word);
            if (DeleteInfo == null) continue;
            else
            {
                if (DeleteInfo.isErase()) OnRemoveEraceInstance?.Invoke(this, _word);
                else _word.SetInactive();
            }

        }
    }


    WordData SearchForWordThatReplaceRetroactive(WordData word)
    {
        WordData currentWord = word.GetWordThatReplaces();
        WordData auxWord = word.GetWordThatReplaces();

        while (currentWord != null)
        {
            currentWord.SetIsFound();

            auxWord = currentWord;

            currentWord = currentWord.GetWordThatReplaces();

            if (currentWord == auxWord) break;
        }

        return auxWord;
    }

    public void UnselectWord()
    {
        if (actualView != ViewStates.DossierView || actualView != ViewStates.OnTakenPaperView) return;
        SelectedWord = null; }


    public void SetSelectedWord(WordData word)
    {
        SelectedWord = word;
        if (actualView == ViewStates.OnTakenPaperView || actualView == ViewStates.GeneralView || actualView == ViewStates.TutorialView) OnButtonElementClick?.Invoke(this, ViewStates.DossierView);
        OnSelectedWordInNotebook?.Invoke(this, SelectedWord);
        
    }
    public void ForceSelectedWord(WordData word)
    {
        SelectedWord = word;
    }

    ViewStates actualView;
    public void ActualView(Component sender, object obj)
    {
        actualView = (ViewStates)obj;

        if (actualView == ViewStates.BoardView) SelectedWord = null;

        if (actualView == ViewStates.GeneralView) isNotebookDown = true;
        else isNotebookDown = false;
    }

    public WordData GetSelectedWord(){return SelectedWord;}

    public List<WordData> GetWordsList() { return WordsFound; }

    public void SetIsInTutorial(Component sender, object obj)
    {
        isInTutorial = (bool)obj;
        if (!isInTutorial) AddWordsDirectly();
    }

    void AddWordsDirectly()
    {
        foreach (WordData w in WordsfromBeginning)
        {
            if (!w.GetIsAPhoneNumber())
            { 
                AddWord(w, true);
                w.SetIsFound();
            }
            else AddNumber(w, true);

        }
        if(TriggerFinal)
        {
            foreach (WordData w in WordsToTriggerFinal)
            {
                if (!w.GetIsAPhoneNumber()) AddWord(w, true);
                else AddNumber(w, true);

            }
        }
        
    }

    public List<WordData> GetWordsInBeggining()
    {
        List<WordData> aux = new List<WordData>();

        if (isInTutorial)
        {
            return aux;
        }
        else return WordsfromBeginning;
    }

}

