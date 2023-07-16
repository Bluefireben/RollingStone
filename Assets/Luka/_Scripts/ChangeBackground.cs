using System;
using UnityEngine;

public class ChangeBackground : MonoBehaviour
{
    public float interpolationTime = .5f;

    private float initialRadius = -0.1f;
    private float targetRadius = 2.0f;
    private float currentRadius = 0.0f;
    private bool isInterpolating = false;
    private bool isIncreasing = true;
    private float timer = 0.0f;

    public Material material;

    private void Awake()
    {
        Renderer renderer = GetComponent<Renderer>();
        material = renderer.material;
        material.SetFloat("_Radius_X", 0.0f);
        material.SetFloat("_Radius_Y", 0.0f);
    }

    private void Update()
    {
        if (isInterpolating)
        {
           
                timer += Time.deltaTime;
                currentRadius = Mathf.Lerp(initialRadius, targetRadius, timer / interpolationTime);

                if (timer >= interpolationTime)
                {
                    isInterpolating = false;
                }
            }

        material.SetFloat("_Radius_X", currentRadius);
        material.SetFloat("_Radius_Y", currentRadius);
        
    }

    public void StartInterpolation()
    {
        if (!isInterpolating)
        {
            Debug.Log("Interpolate is called");
            isInterpolating = true;
            timer = 0.0f;
        }
    }
}