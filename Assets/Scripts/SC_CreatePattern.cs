using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SC_CreatePattern : MonoBehaviour
{
    [HideInInspector] public SC_UpdateUI sc_updateUI;
    [HideInInspector] public SC_PlayerManager sc_playerManager;

    public int QTELenght;
    public List<String> possibleKey = new List<String> { "Up", "Down", "Left", "Right"};
    public List<String> keepPattern = new List<String>();
    public List<String> throwPattern = new List<String>();

    private void Awake()
    {
        sc_updateUI = GetComponent<SC_UpdateUI>();
        sc_playerManager = GetComponent<SC_PlayerManager>();
    }

    private void Start()
    {
        SC_InputManager.instance.test.started += LaunchQTEInput;
        SC_InputManager.instance.reset.started += ResetQTEInput;
        //GetKeepPattern();
        //GetThrowPattern();
        LaunchQTE();
    }



    #region QTE management
    private void LaunchQTEInput(InputAction.CallbackContext ctx)
    {
        LaunchQTE();
    }
    private void ResetQTEInput(InputAction.CallbackContext ctx)
    {
        ResetQTE();
    }

    private void LaunchQTE()
    {
        GetKeepPattern();
        GetThrowPattern();
        CheckEqual();
        SendToUI();
    }
    private void ResetQTE()
    {

        GetKeepPattern();
        GetThrowPattern();
        CheckEqual();
        SendToUI();
        sc_playerManager.playerKeyPressed.Clear();
    }

    /// <summary>
    /// Génère un pattern de taille "QTELenght", en suivant les possibilités listées dans la liste "possibleKey".
    /// Ce pattern est associé à la fonction "Keep" du jeu
    /// </summary>
    private void GetKeepPattern()
    {
        List<String> sequence = new List<String>();
        for (int i = 0; i < QTELenght; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, possibleKey.Count);
            String randomKey = possibleKey[randomIndex];
            sequence.Add(randomKey);
        }
        keepPattern = sequence.ToList();
        sequence.Clear();
    }

    /// <summary>
    /// Clear de la liste keepPattern
    /// </summary>
    private void ClearKeepPattern()
    {
        keepPattern.Clear();
    }

    /// <summary>
    /// Génère un pattern de taille "QTELenght", en suivant les possibilités listées dans la liste "possibleKey".
    /// Ce pattern est associé à la fonction "Throw" du jeu
    /// </summary>
    private void GetThrowPattern()
    {
        List<String> sequence = new List<String>();
        for (int i = 0; i < QTELenght; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, possibleKey.Count);
            String randomKey = possibleKey[randomIndex];
            sequence.Add(randomKey);
        }
        throwPattern = sequence.ToList();
        sequence.Clear();
    }

    /// <summary>
    /// Clear de la liste throwPattern
    /// </summary>
    private void ClearThrowPattern()
    {
        throwPattern.Clear();
    }

    /// <summary>
    /// On compare si les deux liste générées pour garder ou jeter le chat sont identique.
    /// Pour ça on utilise la méthode CompareList<T> au dessous.
    /// Si les listes sont identiques, on relance l'aléatoire pour les liste.
    /// Sinon on lance la méthode "SendToUi"
    /// </summary>
    private void CheckEqual()
    {
        bool isEqual = CompareList(keepPattern, throwPattern);
        if (isEqual)
        {
            LaunchQTE();
        }
    }
    bool CompareList<T>(List<T> liste1, List<T> liste2)
    {
        return Enumerable.SequenceEqual(liste1, liste2);
    }

    #endregion

    /// <summary>
    /// Envoie les informations liées aux listes générées par ce script au script d'update de l'UI.
    /// </summary>
    private void SendToUI()
    {
        sc_updateUI.DisplayPatternKeep();
        sc_updateUI.DisplayPatternThrow();
    }

}
