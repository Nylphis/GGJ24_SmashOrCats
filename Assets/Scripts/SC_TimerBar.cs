using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SC_TimerBar : MonoBehaviour
{
    [HideInInspector] public SC_PlayerManager playerManager;
    [HideInInspector] public SC_LaunchFX sc_launchFX;

    public List<Sprite> publicImage;

    public GameObject timerBar;
    private Image timerImage;
    public float maxTime;
    public float timeLeft;

    public bool pauseTimer;

    private void Awake()
    {
        playerManager = GetComponent<SC_PlayerManager>();
        timerImage = timerBar.GetComponent<Image>();
        sc_launchFX = GetComponent<SC_LaunchFX>();
    }
    private void Start()
    {
        timeLeft = maxTime;
    }

    public void ResetTimer()
    {
        Invoke("WaitForAnimation", 0.8f);
    }

    public void WaitForAnimation()
    {
        sc_launchFX.PlayDustBurstParticule();
        pauseTimer = true;
        timeLeft = maxTime;
        timerBar.GetComponent<Image>().sprite = publicImage[Random.Range(0, publicImage.Count)];
        timerImage = timerBar.GetComponent<Image>();
    }

    private void Update()
    {
        if (pauseTimer)
        {
            if (timeLeft > 0)
            {
                timeLeft -= Time.deltaTime;
                timerImage.fillAmount = timeLeft / maxTime;
            }
            else
            {
                playerManager.CheckPattern();
                pauseTimer = false;
            }
        }
        
    }
}
