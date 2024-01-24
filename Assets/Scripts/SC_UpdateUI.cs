using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SC_UpdateUI : MonoBehaviour
{
    public SC_CreatePattern sc_createPattern;

    public GameObject shoutKeep;
    public GameObject shoutThrow;
    public GameObject shoutSuck;

    public Sprite upImageSprite;
    public Sprite downImageSprite;
    public Sprite leftImageSprite;
    public Sprite rightImageSprite;

    public Dictionary<String, Sprite> patternToImage = new Dictionary<String, Sprite>();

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

    public void DisplayPatternKeep(List<string> patternsKeep)
    {
        patternsKeep = sc_createPattern.keepPattern.ToList();
        // Désactiver tous les GameObjects d'abord
        foreach (var image in patternToImage.Values)
        {
            //image.SetActive(false);
        }

        // Activer uniquement les GameObjects correspondant aux motifs dans la liste
        foreach (var pattern in patternsKeep)
        {
            if (patternToImage.ContainsKey(pattern))
            {
                //patternToImage[pattern].SetActive(true);
            }
        }


        //list<string> motifsaafficher = new list<string>() { "up", "right" };
        //getcomponent<gestionimages>().afficherimages(motifsaafficher);

    }

    public void DisplayPatternThrow(List<string> patternsThrow)
    {
        patternsThrow = sc_createPattern.throwPattern.ToList();
        // Désactiver tous les GameObjects d'abord
        foreach (var image in patternToImage.Values)
        {
            //image.SetActive(false);
        }

        // Activer uniquement les GameObjects correspondant aux motifs dans la liste
        foreach (var pattern in patternsThrow)
        {
            if (patternToImage.ContainsKey(pattern))
            {
                //patternToImage[pattern].SetActive(true);
            }
        }

    }
    public void DisplayKeep()
    {
        shoutKeep.SetActive(true);
    }

    public void DisplayThrow()
    {
        shoutThrow.SetActive(true);
    }

    public void DisplayYouSuck()
    {
        shoutSuck.SetActive(true);
    }
}
