using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SC_MainMenu : MonoBehaviour
{
    public string levelToLoad;

    public GameObject creditsWindow;
    [SerializeField] private AudioSource buttonClick;

    public void StartGame()
    {
        buttonClick.Play();
        SceneManager.LoadScene(levelToLoad);
    }

    public void OpenCreditsWindow()
    {
        buttonClick.Play();
        creditsWindow.SetActive(true);
    }

    public void CloseCreditsWindow()
    {
        buttonClick.Play();
        creditsWindow.SetActive(false);
    }
    public void QuitGame()
    {
        buttonClick.Play();
        Application.Quit();
    }
}
