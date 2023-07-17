using UnityEngine;
using System;


public class DissolveToggle : MonoBehaviour
{
    private Material dissolveMaterial;
    private bool isDissolved = false;
    private bool isCoroutineRunning = false;

    private void Awake()
    {
        Renderer renderer = GetComponent<Renderer>();
        dissolveMaterial = renderer.material;
    }

    private void Update()
    {   //if (Input.GetKeyDown(KeyCode.F) && !isCoroutineRunning)
        //{
        //    ToggleDissolve();
        //}
    }

    public void ToggleDissolve()
    {
        StartCoroutine(TogglePlatform());
    }

    private System.Collections.IEnumerator TogglePlatform()
    {
        isCoroutineRunning = true;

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
<<<<<<< HEAD

        if (isDissolved)
        {
            gameObject.GetComponent<Collider2D>().enabled = false;
        }
=======
        gameObject.GetComponent<Collider>().enabled = !isDissolved;
>>>>>>> 80ed256774e87c9282d8a2f19952bf891a55f205
        isCoroutineRunning = false;
        gameObject.GetComponent<DissolveToggle>().enabled = false;
    }
}