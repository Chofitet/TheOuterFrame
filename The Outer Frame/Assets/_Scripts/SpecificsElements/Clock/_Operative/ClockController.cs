using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class ClockController : MonoBehaviour 
{
    [SerializeField] TMP_Text datetxt;
    [SerializeField] GameObject ClockBTN;
    [SerializeField] GameEvent OnViewChange;
    [SerializeField] TMP_Text MinuteMovibleFlipFront;
    [SerializeField] TMP_Text MinuteInamovibleFlipFront;
    [SerializeField] TMP_Text MinuteMovibleFlipBack;
    [SerializeField] TMP_Text MinuteInamovibleFlipBack;
    [SerializeField] AnimationClip MinuteAnim;

    [SerializeField] TMP_Text HourMovibleFlipFront;
    [SerializeField] TMP_Text HourInamovibleFlipFront;
    [SerializeField] TMP_Text HourMovibleFlipBack;
    [SerializeField] TMP_Text HourInamovibleFlipBack;
    [SerializeField] AnimationClip HourAnim;

    [SerializeField] Transform SpeedClockPos;
    [SerializeField] Transform NormalClockPoas;

    [SerializeField] BlinkMaterialEffect DialLight;
    [SerializeField] BlinkMaterialEffect ClockX2Light;

    TimeManager TM;
    Animator anim;
    bool isSpeedUp;
    private void Start()
    {
        TM = TimeManager.timeManager;
        anim = GetComponent<Animator>();

        /*Minute = $"{TM.GetActualMinute():00}";

        MinuteMovibleFlipFront.text = Minute;
        MinuteInamovibleFlipFront.text = Minute;
        MinuteInamovibleFlipBack.text = Minute;
        MinuteMovibleFlipBack.text = Minute;

        Hour = $"{TM.GetActualHour():00}";

        HourMovibleFlipFront.text = Hour;
        HourInamovibleFlipFront.text = Hour;
        HourInamovibleFlipBack.text = Hour;
        HourMovibleFlipBack.text = Hour;*/
    }

    private void OnEnable()
    {
        //TimeManager.OnMinuteChange += UpdateMinuteClock;
        //TimeManager.OnHourChange += UpdateHourClock;
    }
    private void OnDisable()
    {
       // TimeManager.OnMinuteChange -= UpdateMinuteClock;
       // TimeManager.OnHourChange -= UpdateHourClock;
    }

    string Minute;

    private void UpdateMinuteClock()
    {
        Minute = $"{TM.GetActualMinute():00}";

        string PreviousMinute = $"{TM.GetActualMinute() - 1:00}";

        if (TM.GetActualMinute() == 60)
        {
            Minute = "00";
            
        }

        MinuteMovibleFlipFront.text = Minute;
        MinuteInamovibleFlipFront.text = Minute;

        MinuteInamovibleFlipBack.text = PreviousMinute;
        MinuteMovibleFlipBack.text = PreviousMinute;

       Invoke("ChangeBackMinute", MinuteAnim.length);
       
        if (TM.GetActualMinute() == 60) return;

        anim.SetTrigger("minute");
    }

    void ChangeBackMinute()
    {
        MinuteInamovibleFlipBack.text = Minute;
        MinuteMovibleFlipBack.text = Minute;
    }

    string Hour;
    private void UpdateHourClock()
    {
        Hour = $"{TM.GetActualHour():00}";

        string PreviousHour = $"{TM.GetActualHour() - 1:00}";

        HourMovibleFlipFront.text = Hour;
        HourInamovibleFlipFront.text = Hour;

        HourInamovibleFlipBack.text = PreviousHour;
        HourMovibleFlipBack.text = PreviousHour;

        Invoke("ChangeBackHour", HourAnim.length * _TimeVariation);

        anim.SetTrigger("hour");
    }

    void ChangeBackHour()
    {
        HourInamovibleFlipBack.text = Hour;
        HourMovibleFlipBack.text = Hour;
    }

    ViewStates currentView;
    public void CheckView(Component sender, object obj)
    {
        currentView = (ViewStates)obj;

        if (delayToBack) return;
        if (!isSpeedUp) return;
        if (currentView == ViewStates.GeneralView) return;
        TimeManager.timeManager.NormalizeTime();
        
    }

    string currentAnimationName = "";

    private void Update()
    {
        AnimatorClipInfo[] animInfo = anim.GetCurrentAnimatorClipInfo(1);
        string currentName = animInfo[0].clip.name;

        currentAnimationName = currentName;


        if (currentName == "clock armature|speedDown")
        {
            ClockX2Light.TurnOffLight(null, null);
            DialLight.TurnOffLight(null, null);
        }
        else if(currentName == "clock armature|speedUp")
        {
            ClockX2Light.TurnOnLigth(null, null);
            DialLight.TurnOnLigth(null, null);
        }

        if(currentName == "clock armature|idleFast")
        {
            if(!isSpeedUp)
            {
                anim.SetTrigger("speedDown");
            }
        }

        if (currentName == "clock armature|idleNormal")
        {
            if (isSpeedUp)
            {
                anim.SetTrigger("speedUp");
            }
        }
    }

    public void CheckWithDelay(Component sender, object obj)
    {
      /*  AnimatorClipInfo[] animInfo = anim.GetCurrentAnimatorClipInfo(1);
        string currentName = animInfo[0].clip.name;


        if (!isSpeedUp && currentName == "clock armature|idleFast")
        {
            anim.SetTrigger("speedDown");

        }
        if(isSpeedUp && currentName == "clock armature|idleNormal")
        {
            anim.SetTrigger("speedUp");
        }*/

    }
    bool delayToBack = false;
    public void OnPressClockBTN(Component sender, object obj)
    {
        TimeManager.timeManager.SpeedUpTime();
    }


    public void OnNormalizeTime(Component sender, object obj)
    {
        if (isSpeedUp) anim.SetTrigger("speedDown");
        else return;
        //if (!isDoingClockDialAnim) { DialLight.TurnOffLight(null, null); ClockX2Light.TurnOffLight(null, null); }
        isSpeedUp = false;
        ClockBTN.GetComponent<Collider>().enabled = false;
        ClockBTN.transform.DOMove(NormalClockPoas.position, 0.4f).OnComplete(()=> ClockBTN.GetComponent<Collider>().enabled = true);
    }

    public void OnSpeedUpTime(Component sender, object obj)
    {
        if (delayToBack) return;
        if (!isSpeedUp) anim.SetTrigger("speedUp");
        else return;
        
        isSpeedUp = true;
       // DialLight.TurnOnLigth(null, null);
       // ClockX2Light.TurnOnLigth(null, null);
        OnViewChange?.Invoke(this, null);
        ClockBTN.GetComponent<Collider>().enabled = false;
        ClockBTN.transform.DOMove(SpeedClockPos.position, 0.4f).OnComplete(() => ClockBTN.GetComponent<Collider>().enabled = true);
        Invoke("CheckClockState", 0.1f);
        isDoingClockDialAnim = true;
    }

    float _TimeVariation;
    public void SetClockSpeed(Component sender, object obj)
    {
        float TimeVariation = (float)obj;
        _TimeVariation = 1/TimeVariation;
        anim.SetFloat("clockSpeed", TimeVariation);
    }

    void CheckClockState()
    {
        if (anim.GetBool("speedUp") && !isSpeedUp)
        {
            anim.SetBool("speedDown",false);
            anim.ResetTrigger("speedUp");
        }
    }

    bool isDoingClockDialAnim;
    public void TriggerClockDialX2()
    {
        isDoingClockDialAnim = false;

        //if (!isSpeedUp) { DialLight.TurnOffLight(null, null); ClockX2Light.TurnOffLight(null, null); }

    }




}
