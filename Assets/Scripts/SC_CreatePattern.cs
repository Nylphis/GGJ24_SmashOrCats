using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SC_CreatePattern : MonoBehaviour
{

    [SerializeField] SC_UpdateUI sc_updateUI;
    [SerializeField] SC_PlayerManager sc_playerManager;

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
        GetKeepPattern();
        GetThrowPattern();
    }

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
    }
    private void ResetQTE()
    {

        GetKeepPattern();
        GetThrowPattern();
        CheckEqual();
        sc_playerManager.playerKeyPressed.Clear();
    }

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

    private void ClearKeepPattern()
    {
        keepPattern.Clear();
    }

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

    private void ClearThrowPattern()
    {
        throwPattern.Clear();
    }

    private void CheckEqual()
    {
        bool isEqual = CompareList(keepPattern, throwPattern);
        if (isEqual)
        {
            LaunchQTE();
        }
        else
        {
            sc_updateUI.UpdatePatternBox();
        }
    }

    bool CompareList<T>(List<T> liste1, List<T> liste2)
    {
        return Enumerable.SequenceEqual(liste1, liste2);
    }

}
