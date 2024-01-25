using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SC_TimerBar : MonoBehaviour
{
    [HideInInspector] public SC_PlayerManager playerManager;

    public Image timerBar;
    public float maxTime;
    public float timeLeft;
    private void Awake()
    {
        playerManager = GetComponent<SC_PlayerManager>();
    }
    private void Start()
    {
        timeLeft = maxTime;
    }

    public void ResetTimer()
    {
        timeLeft = maxTime;
    }

    private void Update()
    {
        if(timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            timerBar.fillAmount = timeLeft / maxTime;
        }
        else
        {
            playerManager.CheckPattern();
        }
    }
}
