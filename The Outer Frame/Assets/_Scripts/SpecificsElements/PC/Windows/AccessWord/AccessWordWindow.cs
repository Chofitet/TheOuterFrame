using System.Collections;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AccessWordWindow : MonoBehaviour
{
    [SerializeField] GameEvent OnGoToSubject;
    [SerializeField] GameObject Conteiner;
    [SerializeField] TMP_Text SearchBar;
    [SerializeField] GameEvent OnCloseWoredAccessWindow;
    [SerializeField] GameEvent OnAccessWiki;
    [SerializeField] Image SearchBarGameObject;
    [SerializeField] GameEvent OnKeyboardSoundEvent;
    [SerializeField] Image BlockImage;
    [SerializeField] Sprite Unlocked;
    [SerializeField] GameEvent OnShakeNotebook;
    [SerializeField] Button SearchButton;
    [SerializeField] GameObject FailButton;
    WordData SearchedWord;
    WordData TryAccessWord;
    private bool isInPCView;
    bool isUnlockingPage;

    HardcodedTextReference TextList;
    TypingAnimText textAnim;
    bool isWaitingAWord;
    private void Start()
    {
        textAnim = SearchBar.GetComponent<TypingAnimText>();
        TextList = GetComponent<HardcodedTextReference>();
    }

    //OnWordAccessScreen
    public void SetSearchedWord(Component sender, object obj)
    {
        WordData S_word = (WordData)obj;

        SearchedWord = S_word;
        Conteiner.SetActive(true);
        startVerticalBarAnim();
        SearchButton.interactable = true;
        //AccessWord = WordsManager.WM.RequestBDWikiData(S_word).GetAccessWord();
    }

    //OnChangeView
    public void GetActualView(Component sender, object obj)
    {
        ViewStates view = (ViewStates)obj;

        if (view == ViewStates.PCView)
        {
            isInPCView = true;
        }
        else isInPCView = false;
    }

    //OnSelectedWordInNotebook
    public void CompleteAccessBar(Component sender, object obj)
    {
        SearchBar.text = " |";
        if (!isInPCView) return;
        if (!Conteiner.activeSelf) return;
        WordData _word = (WordData)obj;
        TryAccessWord = _word;
        SearchBar.text = DeleteSpetialCharacter(TryAccessWord.GetName(true));
        StopCoroutine(IdleSearchBarAnim());
        textAnim.SetCharacterPerSecond();
        isWaitingAWord = false;
        SearchBar.GetComponent<TypingAnimText>().AnimateTyping();
        OnKeyboardSoundEvent?.Invoke(this, null);
    }

    string DeleteSpetialCharacter(string txt)
    {
        return Regex.Replace(txt, @"[\?\.,\n\r]", "");
    }

    public void TryAccess()
    {
        if (!Conteiner.activeSelf) return;

        if (SearchBar.text == " |")
        {
            OnShakeNotebook?.Invoke(null, null);
        }
        else
        {
            if (TryAccessWord == WordsManager.WM.RequestBDWikiData(SearchedWord).GetAccessWord())
            {
                Invoke("UnlockPage", 2f);
                isUnlockingPage = true;
                SearchBarGameObject.color = new Color(SearchBarGameObject.color.r, SearchBarGameObject.color.g, SearchBarGameObject.color.b, 0.5f);
                SearchBar.text = TextList.GetHardcodedTextByIndex(1);
                SearchButton.GetComponent<Image>().color = Color.green; 
                OnAccessWiki?.Invoke(this, null);
                BlockImage.sprite = Unlocked;
                SearchButton.interactable = false;
                WordsManager.WM.RequestBDWikiData(SearchedWord).SetisWordAccessFound();
            }
            else
            {
                FailButton.SetActive(true);
                SearchBar.text = TextList.GetHardcodedTextByIndex(2);
                SearchBarGameObject.color = new Color(SearchBarGameObject.color.r, SearchBarGameObject.color.g, SearchBarGameObject.color.b, 0.5f);
                SearchButton.interactable = false;
                Invoke("startVerticalBarAnim", 2);
            }
        }

        if (TryAccessWord == null)
        {
            SearchBar.text = " |";
        }
    }

    public void PressOnSearchBar()
    {
        if (SearchBar.text == " |")
        {
            OnShakeNotebook?.Invoke(null, null);
        }
    }

    void UnlockPage()
    {
        isUnlockingPage = false;
        OnGoToSubject?.Invoke(this, SearchedWord);
        ClosePanel(null,null);
    }

    public void ClosePanelBTN()
    {
        ClosePanel(null, null);
    }

    public void ClosePanel(Component sender,object obj)
    {
        if (isUnlockingPage) return;
        StopCoroutine(IdleSearchBarAnim());
        Conteiner.SetActive(false);
        SearchedWord = null;
        TryAccessWord = null;
        OnCloseWoredAccessWindow?.Invoke(this, null);
    }

    void startVerticalBarAnim()
    {
        if (!Conteiner.activeSelf) return;
        FailButton.SetActive(false);
        SearchButton.interactable = true;
        SearchBarGameObject.color = new Color(SearchBarGameObject.color.r, SearchBarGameObject.color.g, SearchBarGameObject.color.b, 1f);
        SearchButton.GetComponent<Image>().color = Color.white;
        SearchBar.text = "";
        isWaitingAWord = true;
        textAnim.SetCharacterPerSecond(2);
        StartCoroutine(IdleSearchBarAnim());
    }

    IEnumerator IdleSearchBarAnim()
    {
        SearchBar.text = " |";
        textAnim.SetCharacterPerSecond(2);

        while (isWaitingAWord && Conteiner.activeSelf)
        {
            textAnim.AnimateTyping();
            yield return new WaitForSeconds(1f);
        }
    }

}
