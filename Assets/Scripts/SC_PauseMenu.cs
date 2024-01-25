using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SC_PauseMenu : MonoBehaviour
{
    public GameObject pauseCanva;
    public GameObject mainCanva;

    public string levelToLoad;

    public void Awake()
    {
        Time.timeScale = 1.0f;
    }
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

    public void ReturnToMenu()
    {
        SceneManager.LoadScene(levelToLoad);
    }
}
