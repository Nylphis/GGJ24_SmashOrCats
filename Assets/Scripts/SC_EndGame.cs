using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SC_EndGame : MonoBehaviour
{

    public GameObject victoryCanva;
    public GameObject defeatCanva;

    public string loadMainMenu;
    public string restartMainScene;

    public void Awake()
    {
        Time.timeScale = 1.0f;
    }
    public void EnableVictory()
    {
        Time.timeScale = 0f;
        victoryCanva.SetActive(true);
    }

    public void EnableDefeat()
    {
        Time.timeScale = 0f;
        defeatCanva.SetActive(true);
    }
    public void Restart()
    {
        SceneManager.LoadScene(restartMainScene);
    }
    public void ReturnToMenu()
    {
        SceneManager.LoadScene(loadMainMenu);
    }
}
