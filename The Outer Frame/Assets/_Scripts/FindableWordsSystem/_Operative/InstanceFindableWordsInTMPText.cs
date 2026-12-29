using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class InstanceFindableWordsInTMPText : MonoBehaviour
{
    TMP_Text textField;
    private void Awake()
    {
        textField = GetComponent<TMP_Text>();
        // FindableWordsManager.FWM.InstanciateFindableWord(textField, FindableBtnType.FindableBTN);

    }

    private void Start()
    {
        textField = GetComponent<TMP_Text>();
        FindableWordsManager.FWM.InstanciateFindableWord(textField, FindableBtnType.FindableBTN);
    }

    private void OnEnable()
    {
        textField = GetComponent<TMP_Text>();
        FindableWordsManager.FWM.InstanciateFindableWord(textField, FindableBtnType.FindableBTN);

    }
    public void InstanciateWords()
    {
        FindableWordsManager.FWM.InstanciateFindableWord(textField, FindableBtnType.FindableBTN);
    }

    public void InstanciateWords(Component sender, object obj)
    {
       // FindableWordsManager.FWM.InstanciateFindableWord(textField, FindableBtnType.FindableBTN);
    }    
}
