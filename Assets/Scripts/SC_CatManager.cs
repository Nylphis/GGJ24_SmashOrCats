using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SC_CatManager : MonoBehaviour
{
    [HideInInspector] public SC_UpdateUI sc_updateUI;
    [HideInInspector] public SC_TimerBar sc_timerBar;
    [HideInInspector] public SC_PlayerManager sc_playerManager;
    [HideInInspector] public SC_Scoring sc_scoring;

    public GameObject actualCat;
    public GameObject catSpawnPoint;
    public bool typeOfCat;

    private bool isGoodChoice;

    private void Awake()
    {
        sc_updateUI = GetComponent<SC_UpdateUI>();
        sc_timerBar = GetComponent<SC_TimerBar>();
        sc_playerManager = GetComponent<SC_PlayerManager>();
        sc_scoring = GetComponent<SC_Scoring>();
    }

    public void Start()
    {
        NewCat();
    }
    public void NewCat()
    {
        actualCat = SC_PoolOfCat.instance.GetCatFromPool();
        typeOfCat = actualCat.GetComponent<SC_IsGoodCat>().isGoodCat;
        actualCat.transform.position = catSpawnPoint.transform.position;
        actualCat.transform.parent = catSpawnPoint.transform;
        sc_timerBar.ResetTimer();
        sc_playerManager.playerKeyPressed.Clear();
    }

    public void KeepCat()
    {
        if (typeOfCat)
        {
            isGoodChoice = true;
        }
        else
        {
            isGoodChoice = false;
        }
        ResultOfChoice();
        sc_updateUI.DisplayKeep();
        print("KEEP");
    }

    public void ThrowCat()
    {
        if(typeOfCat) 
        {
            isGoodChoice = false;
        }
        else
        {
            isGoodChoice= true;
        }
        ResultOfChoice();
        sc_updateUI.DisplayThrow();
        print("THROW");
    }
    public void QTEFailed()
    {
        isGoodChoice = false;
        ResultOfChoice();
        sc_updateUI.DisplayYouSuck();
        print("YOU SUCK");
    }

    public void OutOfTime()
    {
        isGoodChoice = false;
        ResultOfChoice();
        sc_updateUI.DisplayYouSuck();
    }

    public void ResultOfChoice()
    {
        if(isGoodChoice)
        {
            sc_scoring.ScoreUP();
            //augmenter le score
            print("score up");
        }
        else
        {
            sc_scoring.ScoreDown();
            //baisser le score
            print("scoredown");
        }
        SC_PoolOfCat.instance.ReturnCatToPool(actualCat);
        NewCat();
    }

    
}
