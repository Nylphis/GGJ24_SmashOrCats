using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GestionValeur : MonoBehaviour
{
    private int valeur = 0;
    public TextMeshProUGUI texteValeur;
    public Slider slider;
    public GameObject WinV;
    public GameObject ObjetNegatif;
    public Button boutonAugmenter; // Faites glisser le bouton d'augmentation ici
    public Button boutonDiminuer;  // Faites glisser le bouton de diminution ici

    private bool desactiverBoutons = false;

    private void Start()
    {
        ActualiserSlider(); // Appeler ActualiserSlider pour initialiser la valeur et le slider
        VerifierVictoire(); // Vérifier si la victoire est déjà atteinte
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
            // Vérifiez si WinV ou ObjetNegatif est actif
            if ((WinV != null && WinV.activeSelf) || (ObjetNegatif != null && ObjetNegatif.activeSelf))
            {
                Debug.Log("DesactiverBoutons appelé depuis ActualiserSlider (condition 1)");
                DesactiverBoutons();
            }
            else
            {
                // Assurez-vous que la valeur reste dans la plage du Slider (0 à 500)
                valeur = Mathf.Clamp(valeur, -100, 500);

                // Définissez la valeur maximale du Slider (correspond à 100%)
                float valeurMaximale = 500f; // Vous pouvez ajuster cela selon vos besoins

                // Calculez le pourcentage en fonction de la valeur actuelle
                float pourcentage = (valeur / valeurMaximale);

                // Mettez à jour la valeur du Slider
                slider.value = pourcentage;

                // Vérifiez si la valeur est négative
                if (valeur < 0 && ObjetNegatif != null)
                {
                    Debug.Log("ObjetNegatif activé depuis ActualiserSlider");
                    // Activez l'objet ObjetNegatif
                    ObjetNegatif.SetActive(true);
                    DesactiverBoutons();
                }
                else
                {
                    ActiverBoutons(); // Activer les boutons si aucune condition n'est remplie
                }
            }
        }
    }



    private void VerifierVictoire()
    {
        // Vérifiez si WinV est actif
        if (WinV != null && WinV.activeSelf)
        {
            DesactiverBoutons();
        }

        // Vérifiez si la valeur atteint 500
        if (valeur == 500 && WinV != null)
        {
            // Activez l'objet WinV
            WinV.SetActive(true);
            DesactiverBoutons();
        }

        // Vérifiez si ObjetNegatif est actif
        if (ObjetNegatif != null && ObjetNegatif.activeSelf)
        {
            DesactiverBoutons();
        }
    }

    private void DesactiverBoutons()
    {
        desactiverBoutons = true;

        // Désactivez les boutons d'augmentation et de diminution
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

        // Activez les boutons d'augmentation et de diminution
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
