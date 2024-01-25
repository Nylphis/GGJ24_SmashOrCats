using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SC_EndGame : MonoBehaviour
{

    public GameObject endGameCanva;
    public GameObject victoryObj;
    public GameObject defeatObj;

    public string levelToLoad;

    public void Awake()
    {
        Time.timeScale = 1.0f;
    }
    public void EnableVictory()
    {
        Time.timeScale = 0f;
        endGameCanva.SetActive(true);
        victoryObj.SetActive(true);
    }

    public void EnableDefeat()
    {
        Time.timeScale = 0f;
        endGameCanva.SetActive(true);
        defeatObj.SetActive(true);
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene(levelToLoad);
    }
}
