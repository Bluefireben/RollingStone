using System.Collections.Generic;
using UnityEngine;

public class CircleController : MonoBehaviour
{
    public ParticleSystem circleParticleSystem;

    public float expandSpeed = 1.5f;
    public float maxRadius = 40.0f;
    public LayerMask platformLayerMask;

    private bool isExpanding = false;
    private bool isCooldown = false;
    private float currentRadius = 0.0f;
    private float originalRadius = 0.0f;
    private float expandTimer = 0.0f;
    private HashSet<GameObject> toggledPlatforms;


    //To change the particle itself, change the lifetime, and the max size. and also change it here
    private void Start()
    {
        originalRadius = 0.0f;
        toggledPlatforms = new HashSet<GameObject>();

    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && !isCooldown)
        {
            if (!isExpanding)
            {
                isExpanding = true;
                isCooldown = true;
                
                circleParticleSystem.Play(); // Start the particle emission

                toggledPlatforms.Clear();

                expandTimer = 0.0f;
                Invoke("ResetCooldown", expandSpeed); // Set the cooldown time to 1 second
            }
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
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, currentRadius, platformLayerMask);

        foreach (Collider2D collider in colliders)
        {
            GameObject platform = collider.gameObject;
            if (!toggledPlatforms.Contains(platform))
            {
                DissolveToggle dissolveToggle = platform.GetComponent<DissolveToggle>();
                if (dissolveToggle != null)
                {
                    dissolveToggle.ToggleDissolve();
                    toggledPlatforms.Add(platform);
                }
            }
        }
    }

    private void ResetCooldown()
    {
        isCooldown = false;
    }
}