using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SC_PauseMenu : MonoBehaviour
{
    public GameObject pauseCanva;
    public GameObject mainCanva;
    public void EnablePauseMenu()
    {
        Time.timeScale = 0f;
        pauseCanva.SetActive(true);
        mainCanva.SetActive(false);
    }

    public void DisablePauseMenu()
    {
        Time.timeScale = 1f;
        pauseCanva.SetActive(false);
        mainCanva.SetActive(true);
    }
}
