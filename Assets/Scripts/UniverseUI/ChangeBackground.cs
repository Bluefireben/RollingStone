using System;
using System.Collections;
using UnityEngine;

public class ChangeBackground : MonoBehaviour
{
    public float interpolationTime = .5f;

    private float initialRadius = -0.1f;
    private float targetRadius = 2.0f;
    private float currentRadius = 0.0f;
    public bool isInterpolating = false;
    private float timer = 0.0f;

    public Material material;

    private void Awake()
    {
        Renderer renderer = GetComponent<Renderer>();
        material = renderer.material;
        material.SetFloat("_Radius_X", 0.0f);
        material.SetFloat("_Radius_Y", 0.0f);
    }

    public void StartInterpolation() { 
        isInterpolating = true;
        timer = 0.0f;
        StartCoroutine(Interpolate());
    }

    IEnumerator Interpolate() {
        while (isInterpolating)
        {
            timer += Time.fixedDeltaTime;
            currentRadius = Mathf.Lerp(initialRadius, targetRadius, timer / interpolationTime);

            if (timer >= interpolationTime)
            {
                isInterpolating = false;
            }
            material.SetFloat("_Radius_X", (currentRadius/16.0f)*9.0f); 
            material.SetFloat("_Radius_Y", currentRadius);
            yield return new WaitForFixedUpdate();
        }
    }
}