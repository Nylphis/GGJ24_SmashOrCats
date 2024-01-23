using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SC_PlayerManager : MonoBehaviour
{
    private void Start()
    {
        SC_InputManager.instance.upKey.started += Up;
        SC_InputManager.instance.downKey.started += Down;
        SC_InputManager.instance.leftKey.started += Left;
        SC_InputManager.instance.rightKey.started += Right;
    }

    private void Up(InputAction.CallbackContext ctx)
    {
        print("Up");
    }
    private void Down(InputAction.CallbackContext ctx)
    {
        print("Down");

    }
    private void Left(InputAction.CallbackContext ctx)
    {
        print("Left");

    }
    private void Right(InputAction.CallbackContext ctx)
    {
        print("Right");

    }
}
