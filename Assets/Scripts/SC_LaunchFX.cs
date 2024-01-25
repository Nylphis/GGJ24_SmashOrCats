using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SC_LaunchFX : MonoBehaviour
{
    [HideInInspector] public SC_CatManager sc_catManager;
    [HideInInspector] public SC_PlayerManager sc_playerManager;
    [HideInInspector] public SC_PublicInteraction sc_publicInteraction;

    public ParticleSystem laughParticule;
    public ParticleSystem confettisParticule;
    public ParticleSystem dustBurstParticule;
    public GameObject cadeauAnimation;

    public ParticleSystem upArrow;
    public ParticleSystem downArrow;
    public ParticleSystem leftArrow;
    public ParticleSystem rightArrow;

    private void Awake()
    {
        sc_catManager = GetComponent<SC_CatManager>();
        sc_playerManager = GetComponent<SC_PlayerManager>();
        sc_publicInteraction = GetComponent<SC_PublicInteraction>();
        laughParticule.Stop();
        confettisParticule.Stop();
        dustBurstParticule.Stop();
        cadeauAnimation.SetActive(false);
        upArrow.Stop();
        downArrow.Stop();
        leftArrow.Stop();
        rightArrow.Stop();
    }

    public void PlayLaughParticule()
    {
        laughParticule.Play();
    }
    public void StopLaughParticule()
    {
        laughParticule.Stop();
    }

    public void PlayConfettisParticule()
    {
        confettisParticule.Play();
    }

    public void PlayDustBurstParticule()
    {
        dustBurstParticule.Play();
    }

    public void PlayCadeauAnimation()
    {
        cadeauAnimation.SetActive(true);
        Invoke("StopCadeauAnimation", 1f);
    }
    public void StopCadeauAnimation()
    {
        cadeauAnimation.SetActive(false);
    }
    public void PlayUpArrowFX()
    {
        upArrow.Play();
    }
    public void PlayDownArrowFX()
    {
        downArrow.Play();
    }
    public void PlayLeftArrowFX()
    {
        leftArrow.Play();
    }
    public void PlayRightArrowFX()
    {
        rightArrow.Play();
    }
}
