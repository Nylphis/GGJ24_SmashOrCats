using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SC_CreatePattern : MonoBehaviour
{

    [SerializeField] int QTELenght;
    public List<String> possibleKey = new List<String> { "Up", "Down", "Left", "Right"};
    public List<String> sequence = new List<String>();

    private void Start()
    {
        SC_InputManager.instance.test.started += TestQTE;
        SC_InputManager.instance.reset.started += ResetQTE;
        LaunchQTE();
    }

    private void TestQTE(InputAction.CallbackContext ctx)
    {
        LaunchQTE();
    }
    private void ResetQTE(InputAction.CallbackContext ctx)
    {
        ClearQTE();
    }

    private void ClearQTE()
    {
        sequence.Clear();
    }

    private void LaunchQTE()
    {
        for (int i = 0; i < QTELenght; i++)
        {
            /*
            String randomKey = possibleKey[Random.Range(0, possibleKey.Count)];
            sequence.Add(randomKey);
            */
            int randomIndex = UnityEngine.Random.Range(0, possibleKey.Count);
            String randomKey = possibleKey[randomIndex];
            sequence.Add(randomKey);
        }
    }

}
