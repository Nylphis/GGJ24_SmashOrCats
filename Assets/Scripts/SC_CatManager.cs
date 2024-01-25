using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class SC_CatManager : MonoBehaviour
{
    [HideInInspector] public SC_UpdateUI sc_updateUI;
    [HideInInspector] public SC_TimerBar sc_timerBar;
    [HideInInspector] public SC_PlayerManager sc_playerManager;
    [HideInInspector] public SC_Scoring sc_scoring;
    [HideInInspector] public SC_PublicInteraction sc_publicInteraction;
    [HideInInspector] public SC_LaunchFX sc_launchFX;

    public float timeBetweenCat = 1f;
    public GameObject actualCat;
    public GameObject catSpawnPoint;
    public bool typeOfCat;
    public bool newCatIsHere;

    private bool isGoodChoice;

    private void Awake()
    {
        sc_updateUI = GetComponent<SC_UpdateUI>();
        sc_timerBar = GetComponent<SC_TimerBar>();
        sc_playerManager = GetComponent<SC_PlayerManager>();
        sc_scoring = GetComponent<SC_Scoring>();
        sc_publicInteraction = GetComponent<SC_PublicInteraction>();
        sc_launchFX = GetComponent<SC_LaunchFX>();
        newCatIsHere = true;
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
        //actualCat.transform.parent = catSpawnPoint.transform;
        sc_timerBar.ResetTimer();
        sc_playerManager.playerKeyPressed.Clear();
    }

    public void KeepCat()
    {
        if (typeOfCat)
        {
            isGoodChoice = true;
            sc_launchFX.PlayCadeauAnimation();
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
            sc_launchFX.PlayConfettisParticule();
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

    /// <summary>
    /// En fonction de la réussite du joueur, déclenche la variation du score, les interactions du public et l'arrivée d'un nouveau chat
    /// </summary>
    public void ResultOfChoice()
    {
        if (newCatIsHere)
        {
            if (isGoodChoice)
            {
                sc_scoring.ScoreUP();
                //add VFX cadeaux
                print("score up");
            }
            else
            {
                sc_scoring.ScoreDown();
                //add VFX mort
                print("scoredown");
            }
            SC_PoolOfCat.instance.ReturnCatToPool(actualCat);

            sc_publicInteraction.PublicInteraction();
            newCatIsHere = false;
        }
    }
}
