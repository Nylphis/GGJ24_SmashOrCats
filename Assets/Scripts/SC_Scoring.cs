using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SC_Scoring : MonoBehaviour
{
    public SC_LaunchFX sc_launchFX;

    public float startingValue = 250f; 
    public float maxValue = 500f;
    public float loosePoint = 50f;
    public float gainingPoint = 50f;

    public Slider slider;
    public Image scoreBar;
    public GameObject panelVictoire;
    public GameObject backGroundPanel;
    public GameObject panelDefaite;

    private void Awake()
    {
        sc_launchFX = GetComponent<SC_LaunchFX>();
    }
    private void Start()
    {
        startingValue = 250f;
        UpdateSlider();
    }

    public void ScoreUP()
    {
        startingValue += gainingPoint;
        UpdateSlider();
    }

    public void ScoreDown()
    {
        startingValue -= loosePoint;
        UpdateSlider();
    }

    private void UpdateSlider()
    {
        if (slider != null)
        {
            startingValue = Mathf.Clamp(startingValue, 0f, maxValue);
            float pourcentage = (startingValue / maxValue);
            slider.value = pourcentage;
            scoreBar.fillAmount = slider.value;
            CheckScore();

            if (startingValue <= 0f && panelDefaite != null)
            {
                backGroundPanel.SetActive(true);
                panelDefaite.SetActive(true);
            }
            else if (startingValue == maxValue && panelVictoire != null)
            {
                backGroundPanel.SetActive(true);
                panelVictoire.SetActive(true);
            }
        }
    }

    private void CheckScore()
    {
        if(slider.value >= 0.5)
        {
            sc_launchFX.PlayLaughParticule();
        }
        else
        {
            sc_launchFX.StopLaughParticule();
        }
    }
}
