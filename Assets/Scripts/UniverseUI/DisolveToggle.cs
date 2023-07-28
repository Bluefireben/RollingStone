using UnityEngine;
using System;
using System.Collections;


public class DissolveToggle : MonoBehaviour
{
    private Material dissolveMaterial;
    private Platform platform;

    // so that colliders aren't (de-)activated unnecessarily
    public bool isActive = true;

    private float startFade = 0.0f;
    private float endFade = 1.0f;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        platform = GetComponent<Platform>();
        Renderer renderer = GetComponent<Renderer>();
        dissolveMaterial = renderer.material;
        spriteRenderer = GetComponent<SpriteRenderer>();

    }

    public void ToggleDissolve(Sprite startTex, Sprite endTex)
    {
        StartCoroutine(TogglePlatform(startTex, endTex));
    }

    private IEnumerator TogglePlatform(Sprite startTex, Sprite endTex)
    {
        dissolveMaterial.SetTexture("_MainTex", startTex.texture);
        dissolveMaterial.SetTexture("_EndTex", endTex.texture);
        
        float fade = startFade;

        while (fade != endFade)
        {
            fade = Mathf.MoveTowards(fade, endFade, Time.fixedDeltaTime);
            dissolveMaterial.SetFloat("_Fade", fade);
            yield return new WaitForFixedUpdate();
        }

        dissolveMaterial.SetFloat("_Fade", endFade);

        
        if(isActive) {
            gameObject.layer = LayerMask.NameToLayer("Ground");
        } else {
            gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
        }

        spriteRenderer.sprite = endTex;
    }
}