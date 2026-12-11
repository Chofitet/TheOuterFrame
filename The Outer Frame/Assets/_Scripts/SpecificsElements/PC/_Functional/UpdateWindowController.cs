using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpdateWindowController : MonoBehaviour
{
    [SerializeField] TMP_Text Datatxt;
    [SerializeField] GameObject DeletingPanel;
    [SerializeField] Image BackGround;
    [SerializeField] GameEvent OnWikiWindow;
    [SerializeField] Image DatabaseImage;
    [SerializeField] Sprite NoImage;
    [SerializeField] TMP_Text PaperType;
    Coroutine AwaitToCloseCoroutine;
    bool isDeleting;
    bool DeletingOnce;
    HardcodedTextReference TextList;

    private void Start()
    {
        TextList = GetComponent<HardcodedTextReference>();
    }
    public void UpdatePC(Component sender, object obj)
    {
        if (DeletingOnce) return;
        WordData word = (WordData)obj;

        Datatxt.text = WordsManager.WM.FindWordWithPhoneNum(word).GetDatabaseNameVersion();

        Sprite _image = WordsManager.WM.RequestBDWikiData(word).GetImage();
        if (_image == null) DatabaseImage.sprite = NoImage;
        else DatabaseImage.sprite = _image;

        bool isAReport = sender.gameObject.GetComponent<IndividualReportController>() != null ? true : false;

        PaperType.text = isAReport ? TextList.GetHardcodedTextByIndex(1) : TextList.GetHardcodedTextByIndex(2);

        if(AwaitToCloseCoroutine != null) StopCoroutine(AwaitToCloseCoroutine);

        AwaitToCloseCoroutine = StartCoroutine(AwaitToClose());

        if (isDeleting && !DeletingOnce)
        {
            SetDeletingPC();
            OnWikiWindow?.Invoke(this, null);
            DeletingOnce = true;
        }
    }

    IEnumerator AwaitToClose()
    {
        yield return new WaitForSeconds(2);
        transform.GetChild(0).gameObject.SetActive(false);
    }

    public void DeletingPC(Component sender, object obj)
    {
        isDeleting = true;
    }

    void SetDeletingPC()
    {
        DeletingPanel.SetActive(true);
    }

}
