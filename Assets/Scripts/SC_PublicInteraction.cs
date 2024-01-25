using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SC_PublicInteraction : MonoBehaviour
{
    [HideInInspector] public SC_CatManager sc_catManager;
    [HideInInspector] public SC_CreatePattern sc_createPattern;

    public int catPassed = 0;

    private void Awake()
    {
        sc_catManager = GetComponent<SC_CatManager>();
        sc_createPattern = GetComponent<SC_CreatePattern>();
    }

    public void PublicInteraction()
    {
        catPassed++;
        float rng = Random.Range(0f, 10f);
        if (rng >= 6f && catPassed >= 2)
        {
            catPassed = 0;
            float wichQTE = Random.Range(0f, 1f);
            if(wichQTE == 0f)
            {
                sc_createPattern.GetThrowPattern();
                sc_createPattern.SendToUI();
            }
            else
            {
                sc_createPattern.GetKeepPattern();
                sc_createPattern.SendToUI();
            }
        }
        Invoke("SendNewCat", 1f);
    }

    public void SendNewCat()
    {
        sc_catManager.NewCat();
        sc_catManager.newCatIsHere = true;
    }
}
