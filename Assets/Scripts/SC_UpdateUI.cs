using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SC_UpdateUI : MonoBehaviour
{
    [HideInInspector] public SC_CreatePattern sc_createPattern;

    public GameObject shoutKeep;
    public GameObject shoutThrow;
    public GameObject shoutSuck;

    public GameObject keepBox;
    public GameObject throwBox;

    public Sprite upImageSprite;
    public Sprite downImageSprite;
    public Sprite leftImageSprite;
    public Sprite rightImageSprite;

    public Dictionary<String, Sprite> patternToImage = new Dictionary<String, Sprite>();

    public List<String> displayTest = new List<String>();

    private void Awake()
    {
        sc_createPattern = GetComponent<SC_CreatePattern>();
        patternToImage = new Dictionary<String, Sprite>()
        {
            {"Up", upImageSprite},
            {"Down", downImageSprite},
            {"Left", leftImageSprite},
            {"Right", rightImageSprite}
        };
    }
    private void Start()
    {
        DisplayPatternKeep();
    }

    public void DisplayPatternKeep()
    {
        for (int i = 0; i < keepBox.transform.childCount; i++)
        {
            keepBox.transform.GetChild(i).GetComponent<Image>().sprite = patternToImage[sc_createPattern.keepPattern[i]];
        }
    }

    public void DisplayPatternThrow()
    {
        for (int i = 0; i < throwBox.transform.childCount; i++)
        {
            throwBox.transform.GetChild(i).GetComponent<Image>().sprite = patternToImage[sc_createPattern.throwPattern[i]];
        }
    }
    public void DisplayKeep()
    {
        shoutKeep.SetActive(true);
        Invoke("HideKeep", 1);
    }

    public void DisplayThrow()
    {
        shoutThrow.SetActive(true);
        Invoke("HideThrow", 1);
    }

    public void DisplayYouSuck()
    {
        shoutSuck.SetActive(true);
        Invoke("HideYouSuck", 1);
    }

    public void HideKeep()
    {
        shoutKeep.SetActive(false);
    }

    public void HideThrow()
    {
        shoutThrow.SetActive(false);
    }

    public void HideYouSuck()
    {
        shoutSuck.SetActive(false);
    }
}
