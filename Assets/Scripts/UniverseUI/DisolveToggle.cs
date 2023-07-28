using UnityEngine;
using System;
using System.Collections;


public class DissolveToggle : MonoBehaviour
{
    private Material dissolveMaterial;
    private Platform platform;

    // so that colliders aren't (de-)activated unnecessarily

    private float startFade = 0.0f;
    private float endFade = 1.0f;

    private void Awake()
    {
        platform = GetComponent<Platform>();
        Renderer renderer = GetComponent<Renderer>();
        dissolveMaterial = renderer.material;
    }

    public void ToggleDissolve(Texture2D startTex, Texture2D endTex)
    {
        StartCoroutine(TogglePlatform(startTex, endTex));
    }

    private IEnumerator TogglePlatform(Texture2D startTex, Texture2D endTex)
    {
        dissolveMaterial.SetTexture("_StartTex", startTex);
        dissolveMaterial.SetTexture("_EndTex", endTex);
        
        float fade = startFade;

        while (fade != endFade)
        {
            fade = Mathf.MoveTowards(fade, endFade, Time.fixedDeltaTime);
            dissolveMaterial.SetFloat("_Fade", fade);
            yield return new WaitForFixedUpdate();
        }

        dissolveMaterial.SetFloat("_Fade", endFade);

        
        gameObject.GetComponent<Collider2D>().enabled = false;
    }
}