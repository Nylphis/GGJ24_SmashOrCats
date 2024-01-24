using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DentedPixel;

public class SC_TimerBar : MonoBehaviour
{
    public GameObject timerBar;
    public int time;

    private void Start()
    {
        AnimateBar();
    }
    public void AnimateBar()
    {
        LeanTween.scaleX(timerBar, 0, time);
    }
}
