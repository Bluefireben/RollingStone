using UnityEngine;
using System;


public class DissolveToggle : MonoBehaviour
{
    private Material dissolveMaterial;
    private bool isDissolved = false;

    private void Awake()
    {
        Renderer renderer = GetComponent<Renderer>();
        dissolveMaterial = renderer.material;
    }

    public void ToggleDissolve(Texture2D startTex, Texture2D endTex)
    {
        StartCoroutine(TogglePlatform(startTex, endTex));
    }

    private System.Collections.IEnumerator TogglePlatform(Texture2D startTex, Texture2D endTex)
    {
        dissolveMaterial.SetTexture("_StartTex", startTex);
        dissolveMaterial.SetTexture("_EndTex", endTex);
        
        if (!isDissolved)
        {
            gameObject.GetComponent<Collider2D>().enabled = false;
        }
        
        float startFade = isDissolved ? 0.0f : 1.0f;
        float endFade = isDissolved ? 1.0f : 0.0f;
        float fade = startFade;

        while (fade != endFade)
        {
            fade = Mathf.MoveTowards(fade, endFade, Time.deltaTime);
            dissolveMaterial.SetFloat("_Fade", fade);
            yield return null;
        }

        dissolveMaterial.SetFloat("_Fade", endFade);
        isDissolved = !isDissolved;
        
        gameObject.GetComponent<DissolveToggle>().enabled = false;
    }
}