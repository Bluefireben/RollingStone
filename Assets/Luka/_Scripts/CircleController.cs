using System.Collections.Generic;
using UnityEngine;

public class CircleController : MonoBehaviour
{
    public ParticleSystem circleParticleSystem;

    public float expandSpeed = 1.5f;
    public float maxRadius = 10000.0f;
    public LayerMask platformLayerMask;

    private bool isExpanding = false;
    private bool isCooldown = false;
    private float currentRadius = 0.0f;
    private float originalRadius = 0.0f;
    private float expandTimer = 0.0f;
    private HashSet<GameObject> toggledPlatforms;

    private void Start()
    {
        originalRadius = 0.0f;
        toggledPlatforms = new HashSet<GameObject>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && !isCooldown)
        {
            StartExpanding();
        }
    }

    private void FixedUpdate()
    {
        if (isExpanding)
        {
            expandTimer += Time.fixedDeltaTime;
            if (expandTimer >= expandSpeed)
            {
                isExpanding = false;
                currentRadius = maxRadius;
            }
            else
            {
                currentRadius = Mathf.Lerp(0.0f, maxRadius, expandTimer / expandSpeed);
            }

            CheckCollision();
        }
    }

    private void CheckCollision()
    {
        
        Debug.Log("here");

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, currentRadius, platformLayerMask);

        foreach (Collider2D collider in colliders)
        {
            Debug.Log("Helpp");

            GameObject platform = collider.gameObject;
            if (!toggledPlatforms.Contains(platform))
            {
                DissolveToggle dissolveToggle = platform.GetComponent<DissolveToggle>();
                if (dissolveToggle != null)
                {
                    Debug.Log("Toggle dissolve");
                    if (dissolveToggle.enabled)
                    {
                        dissolveToggle.ToggleDissolve();
                    }
                    toggledPlatforms.Add(platform);
                }
            }
        }
    }

    private void ResetCooldown()
    {
        isCooldown = false;
    }

    public void StartExpanding()
    {
        if (!isExpanding && !isCooldown)
        {
            isExpanding = true;
            isCooldown = true;

            circleParticleSystem.Play();

            toggledPlatforms.Clear();

            expandTimer = 0.0f;
            Invoke("ResetCooldown", expandSpeed);
        }
    }
}
