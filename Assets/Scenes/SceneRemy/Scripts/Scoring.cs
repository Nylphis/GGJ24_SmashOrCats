using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GestionValeur : MonoBehaviour
{
    private int valeur = 250; 
    public TextMeshProUGUI texteValeur;
    public Slider slider;
    public GameObject PanelVictoire;
    public GameObject PanelDefaite;
    public Button boutonAugmenter;
    public Button boutonDiminuer;

    private bool desactiverBoutons = false;

    private void Start()
    {
        ActualiserSlider();
        VerifierVictoire();
    }

    public void AugmenterValeur()
    {
        if (!desactiverBoutons)
        {
            valeur += 50;
            ActualiserTexte();
            ActualiserSlider();
            VerifierVictoire();
        }
    }

    public void DiminuerValeur(int diminution)
    {
        if (!desactiverBoutons)
        {
            valeur -= diminution;
            ActualiserTexte();
            ActualiserSlider();
            VerifierVictoire();
        }
    }

    private void ActualiserTexte()
    {
        if (texteValeur != null)
        {
            texteValeur.text = "Valeur : " + valeur.ToString();
        }
    }

    private void ActualiserSlider()
    {
        if (slider != null)
        {
 
            if ((PanelVictoire != null && PanelVictoire.activeSelf) || (PanelDefaite != null && PanelDefaite.activeSelf))
            {
                DesactiverBoutons();
            }
            else
            {

                valeur = Mathf.Clamp(valeur, 0, 500);

                float valeurMaximale = 500f;

                float pourcentage = (valeur / valeurMaximale);

          
                slider.value = pourcentage;

                if (valeur <= 0 && PanelDefaite != null)
                {
                    PanelDefaite.SetActive(true);
                    DesactiverBoutons();
                }
                else if (valeur == 500 && PanelVictoire != null)
                {
                    PanelVictoire.SetActive(true);
                    DesactiverBoutons();
                }
                else
                {
                    ActiverBoutons();
                }
            }
        }
    }

    private void VerifierVictoire()
    {
   
        if (PanelVictoire != null && PanelVictoire.activeSelf)
        {
            DesactiverBoutons();
        }

  
        if (PanelDefaite != null && PanelDefaite.activeSelf)
        {
            DesactiverBoutons();
        }
    }

    private void DesactiverBoutons()
    {
        desactiverBoutons = true;

        if (boutonAugmenter != null)
        {
            boutonAugmenter.interactable = false;
        }

        if (boutonDiminuer != null)
        {
            boutonDiminuer.interactable = false;
        }
    }

    private void ActiverBoutons()
    {
        desactiverBoutons = false;


        if (boutonAugmenter != null)
        {
            boutonAugmenter.interactable = true;
        }

        if (boutonDiminuer != null)
        {
            boutonDiminuer.interactable = true;
        }
    }
}
