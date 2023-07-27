using System;
using System.Collections;
using UnityEngine;

public class Squiggle : MonoBehaviour
{
    public Material material;
    public float interpolationTime = 5.0f;
    public float minScale = 0.0f;
    public float maxScale = 2f;

    private float timer = 0.0f;
    private bool isInterpolating = false;
    private bool isReversing = false;

    private void Awake()
    {
        Renderer renderer = GetComponent<Renderer>();
        material = renderer.material;
    }

    private void Start()
    {
        material.SetFloat("_gradient", minScale);
        StartCoroutine(Squiggling());
    }

    public IEnumerator Squiggling() {
        while(true) {
            if (!isInterpolating)
            {
                isInterpolating = true;
                timer = 0.0f;
            }
            if (isInterpolating)
            {
                timer += Time.deltaTime;
                float t = Mathf.Clamp01(timer / interpolationTime);

                if (t >= 1.0f)
                {
                    if (isReversing)
                    {
                        isInterpolating = false;
                        isReversing = false;
                    }
                    else
                    {
                        isReversing = true;
                        timer = 0.0f;
                    }
                }

                float scale;
                if (isReversing)
                {
                    scale = Mathf.Lerp(maxScale, minScale, t);
                }
                else
                {
                    scale = Mathf.Lerp(minScale, maxScale, t);
                }

                material.SetFloat("_gradient", scale);
            }
            yield return null;
        }
    }

    private void OnDisable() {
        StopCoroutine(Squiggling());
    }
}
