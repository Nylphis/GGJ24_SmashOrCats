using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;

public class SC_MainMenu : MonoBehaviour
{
    public string levelToLoad;
    public GameObject creditsWindow;
    [SerializeField] private AudioSource buttonClick;

    // Liste des liens que vous souhaitez ouvrir
    private List<string> links = new List<string>
    {
        "https://www.artstation.com/sal_swanii",
        "https://www.artstation.com/nihlll",
        "https://www.artstation.com/pepp3rmint",
        "https://nylphis.itch.io/",
        "https://arthus-fare.itch.io/",
        "https://yuma2.itch.io/",
        "https://zectaria.itch.io/",
        "https://danlikesdelion.itch.io/",
        "https://jadgib.itch.io/",
        "https://marxan.itch.io/",

        // ... Ajoutez les liens restants ici
    };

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

    // Fonction pour ouvrir un lien spécifique en fonction de l'index
    public void OpenLink(int index)
    {
        if (index >= 0 && index < links.Count)
        {
            buttonClick.Play();
            OpenURL(links[index]);
        }
        else
        {
  
        }
    }

    public void QuitGame()
    {
        buttonClick.Play();
        Application.Quit();
    }

    private void OpenURL(string url)
    {
        // Utilisation de Process.Start pour ouvrir l'URL
        Process.Start(url);
    }
}
