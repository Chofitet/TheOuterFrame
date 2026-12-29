using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{

    [SerializeField] GameEvent OnSaveGame;
    void Start()
    {
        SetResolutionDropDown();
        SetLanguagesDropDown();

        IsFullScreen = Screen.fullScreen;
        FullScreenToggle.isOn = IsFullScreen;
    }

    public void ShowMenu(Component sender, object obj)
    {
        VisivilityOfMenu(true);
    }

    public void VisivilityOfMenu(bool x)
    {
        if (!x)
        {
            GetComponent<CanvasGroup>().alpha = 0;
            GetComponent<CanvasGroup>().interactable = false;
            GetComponent<CanvasGroup>().blocksRaycasts = false;
        }
        else
        {
            GetComponent<CanvasGroup>().alpha = 1;
            GetComponent<CanvasGroup>().interactable = true;
            GetComponent<CanvasGroup>().blocksRaycasts = true;
        }
    }

    public void ApplyBtn()
    {
        ConfirmResolution();
        ConfirmQuality();
        VisivilityOfMenu(false);
        ConfirmLanguage();

        OnSaveGame?.Invoke(this, null);
    }

    public void BackBTN()
    {
        VisivilityOfMenu(false);
        BackLanguage();
    }

    ///------------------------ Quality ------------------------------------///
    [SerializeField] bool EnableQualityOp = true;
    [SerializeField] TMP_Dropdown qualityDropdown;
    int quality = 5;

    public void SetQuality()
    {
        if (!EnableQualityOp) return;
        quality = qualityDropdown.value;
        Debug.Log($"Set quality: {quality}");

    }

    void ConfirmQuality()
    {
        if (!EnableQualityOp) return;
        QualitySettings.SetQualityLevel(quality, true);
    }


    ///------------------------ Resolution ------------------------------------///

    [SerializeField] TMP_Dropdown ResDropDown;
    [SerializeField] Toggle FullScreenToggle;
    Resolution[] AllResolutions;
    bool IsFullScreen;
    int SelectedResolution;
    List<Resolution> SelectedResolutionList = new List<Resolution>();

    void SetResolutionDropDown()
    {
        IsFullScreen = true;
        AllResolutions = Screen.resolutions;

        List<string> resolutionStringList = new List<string>();
        string newRes;

        int currectResIndex = 0;
        int index = 0;
        foreach (Resolution res in AllResolutions)
        {
            newRes = res.width.ToString() + " x " + res.height.ToString();

            if (!resolutionStringList.Contains(newRes))
            {
                resolutionStringList.Add(newRes);
                SelectedResolutionList.Add(res);
            }

            if (res.width == Screen.currentResolution.width && res.height == Screen.currentResolution.height)
            {
                currectResIndex = index;
            }

            index++;
        }
        ResDropDown.AddOptions(resolutionStringList);
        ResDropDown.value = currectResIndex;
        ResDropDown.RefreshShownValue();
    }

    public void SetResolution()
    {
        SelectedResolution = ResDropDown.value;
        ResDropDown.RefreshShownValue();

    }

    public void SetFullScreen()
    {
        IsFullScreen = FullScreenToggle.isOn;

    }

    void ConfirmResolution()
    {
        Screen.SetResolution(
            SelectedResolutionList[SelectedResolution].width,
            SelectedResolutionList[SelectedResolution].height,
            IsFullScreen
        );
    }

    ///------------------------ Language ------------------------------------///

    [SerializeField] TMP_Dropdown LanguageDropDown;
    int SelectedLanguage;
    int LastLanguage;

    void SetLanguagesDropDown()
    {
        List<string> LanguageStringList = new List<string>();

        int currectLanguageIndex = 0;
        int index = 0;
        string newLanguage;

        foreach (LanguageData language in LocalizeSystem.Instance.LanguagesList)
        {
            newLanguage = language.Name;

            if (!LanguageStringList.Contains(newLanguage))
            {
                LanguageStringList.Add(newLanguage);
            }

            if(language == LocalizeSystem.Instance.GetCurrentLanguage()) currectLanguageIndex = index;

            index++;
        }
        LanguageDropDown.AddOptions(LanguageStringList);
        LanguageDropDown.value = currectLanguageIndex;
        LanguageDropDown.RefreshShownValue();
        LastLanguage = LanguageDropDown.value;
    }

    public void SetLanguage()
    {
        SelectedLanguage = LanguageDropDown.value;
        LanguageDropDown.RefreshShownValue();

        string languageName = LanguageDropDown.options[LanguageDropDown.value].text;

        LocalizeSystem.Instance.SetLanguageByName(languageName);
    }

    public void BackLanguage()
    {
        LanguageDropDown.value = LastLanguage;
        LanguageDropDown.RefreshShownValue();
        string languageName = LanguageDropDown.options[LanguageDropDown.value].text;

        LocalizeSystem.Instance.SetLanguageByName(languageName);
    }

    void ConfirmLanguage()
    {
        LastLanguage = LanguageDropDown.value;
    }

}
