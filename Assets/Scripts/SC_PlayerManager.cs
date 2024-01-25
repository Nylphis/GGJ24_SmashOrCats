using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class SC_PlayerManager : MonoBehaviour
{
    [HideInInspector] public SC_CreatePattern sc_createPattern;
    [HideInInspector] public SC_UpdateUI sc_updateUI;
    [HideInInspector] public SC_CatManager sc_catManager;
    [HideInInspector] public SC_LaunchFX sc_launchFX;
    [HideInInspector] public SC_PauseMenu sc_pauseMenu;

    private bool isPaused = false;

    public List<String> playerKeyPressed = new List<String>();
    private void Awake()
    {
        sc_createPattern = GetComponent<SC_CreatePattern>();
        sc_updateUI = GetComponent<SC_UpdateUI>();
        sc_catManager = GetComponent<SC_CatManager>();
        sc_launchFX = GetComponent<SC_LaunchFX>();
        sc_pauseMenu = GetComponent<SC_PauseMenu>();
    }
    private void Start()
    {
        SC_InputManager.instance.upKey.started += Up;
        SC_InputManager.instance.downKey.started += Down;
        SC_InputManager.instance.leftKey.started += Left;
        SC_InputManager.instance.rightKey.started += Right;
        SC_InputManager.instance.pause.started += Pause;
    }

    #region input detection
    private void Up(InputAction.CallbackContext ctx)
    {
        if (isPaused)
        {

        }
        else
        {
            playerKeyPressed.Add("Up");
            sc_launchFX.PlayUpArrowFX();
            CheckList();
        }
    }
    private void Down(InputAction.CallbackContext ctx)
    {
        if (isPaused)
        {

        }
        else
        {
            playerKeyPressed.Add("Down");
            sc_launchFX.PlayDownArrowFX();
            CheckList();
        }
    }
    private void Left(InputAction.CallbackContext ctx)
    {
        if (isPaused)
        {

        }
        else
        {
            playerKeyPressed.Add("Left");
            sc_launchFX.PlayLeftArrowFX();
            CheckList();
        }
    }
    private void Right(InputAction.CallbackContext ctx)
    {
        if (isPaused)
        {

        }
        else
        {
            playerKeyPressed.Add("Right");
            sc_launchFX.PlayRightArrowFX();
            CheckList();
        }
    }
    private void Pause(InputAction.CallbackContext ctx)
    {
        if (!isPaused)
        {
            isPaused = true;
            sc_pauseMenu.EnablePauseMenu();
        }
        else
        {
            isPaused = false;
            sc_pauseMenu.DisablePauseMenu();
        }
    }
    #endregion

    /// <summary>
    /// Se lance à chaque pression sur un touche.
    /// Ajoute la touche pressée à une liste d'input + regarde au bout "QTELenght" inputs si la list correspond à un des patterns possible
    /// </summary>
    private void CheckList()
    {
        if(playerKeyPressed.Count == sc_createPattern.QTELenght)
        {
            CheckPattern();
            playerKeyPressed.Clear();
        }
    }
    /// <summary>
    /// Check les inputs joueurs et agit en fonction (est-ce que le joueur keep, throw, ou fail son QTE).
    /// Envoi toutes ces informations vers le script "SC_CatManager".
    /// </summary>
    public void CheckPattern()
    {
        bool isKeep = CompareList(playerKeyPressed, sc_createPattern.keepPattern);
        bool isThrow = CompareList(playerKeyPressed, sc_createPattern.throwPattern);
        print(isKeep);
        print(isThrow);

        if (isKeep)
        {
            sc_catManager.KeepCat();
        }

        if (isThrow)
        {
            sc_catManager.ThrowCat();
        }

        if(!isKeep && !isThrow) 
        {
            sc_catManager.QTEFailed();
        }

    }

    bool CompareList<T>(List<T> liste1, List<T> liste2)
    {
        return Enumerable.SequenceEqual(liste1, liste2);
    }
}
