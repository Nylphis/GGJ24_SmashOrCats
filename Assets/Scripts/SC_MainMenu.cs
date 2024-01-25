using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;

public class SC_MainMenu : MonoBehaviour
{
    public string levelToLoad;
    public GameObject creditsWindow;
    public GameObject Tuto1;
    public GameObject Tuto2;
    public GameObject Tuto3;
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

    private int currentTutoStep = 0; // 0: Aucun tutoriel, 1: Tuto1, 2: Tuto2, 3: Tuto3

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

    public void OpenTuto()
    {
        buttonClick.Play();

        // Vérifie l'étape actuelle du tutoriel
        switch (currentTutoStep)
        {
            case 0:
                Tuto1.SetActive(true);
                currentTutoStep = 1;
                break;
            case 1:
                Tuto1.SetActive(false);
                Tuto2.SetActive(true);
                currentTutoStep = 2;
                break;
            case 2:
                Tuto2.SetActive(false);
                Tuto3.SetActive(true);
                currentTutoStep = 3;
                break;
            case 3:
                Tuto3.SetActive(false);
                // Démarre le jeu
                StartGame();
                break;
            default:
                break;
        }
    }
}
