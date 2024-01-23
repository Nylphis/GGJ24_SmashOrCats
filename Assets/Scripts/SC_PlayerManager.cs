using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class SC_PlayerManager : MonoBehaviour
{
    [SerializeField] SC_CreatePattern sc_createPattern;
    [SerializeField] SC_UpdateUI sc_updateUI;
    public List<String> playerKeyPressed = new List<String>();
    private void Awake()
    {
        sc_createPattern = GetComponent<SC_CreatePattern>();
        sc_updateUI = GetComponent<SC_UpdateUI>();
    }
    private void Start()
    {
        SC_InputManager.instance.upKey.started += Up;
        SC_InputManager.instance.downKey.started += Down;
        SC_InputManager.instance.leftKey.started += Left;
        SC_InputManager.instance.rightKey.started += Right;
    }

    private void Up(InputAction.CallbackContext ctx)
    {
        playerKeyPressed.Add("Up");
        //print("Up");
        CheckList();
    }
    private void Down(InputAction.CallbackContext ctx)
    {
        playerKeyPressed.Add("Down");
        //print("Down");
        CheckList();
    }
    private void Left(InputAction.CallbackContext ctx)
    {
        playerKeyPressed.Add("Left");
        //print("Left");
        CheckList();
    }
    private void Right(InputAction.CallbackContext ctx)
    {
        playerKeyPressed.Add("Right");
        //print("Right");
        CheckList();
    }

    private void CheckList()
    {
        if(playerKeyPressed.Count == sc_createPattern.QTELenght)
        {
            CheckPattern();
            playerKeyPressed.Clear();
        }
    }

    private void CheckPattern()
    {
        bool isKeep = CompareList(playerKeyPressed, sc_createPattern.keepPattern);
        bool isThrow = CompareList(playerKeyPressed, sc_createPattern.throwPattern);
        print(isKeep);
        print(isThrow);

        if (isKeep)
        {
            print("KEEP");
            sc_updateUI.DisplayKeep();
        }

        if (isThrow)
        {
            print("THROW");
            sc_updateUI.DisplayThrow();
        }
        if(!isKeep && !isThrow) 
        {
            print("YOU SUCK");
            sc_updateUI.DisplayYouSuck();
        }

    }

    bool CompareList<T>(List<T> liste1, List<T> liste2)
    {
        return Enumerable.SequenceEqual(liste1, liste2);
    }
}
