using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class CircleController : MonoBehaviour
{
    public ParticleSystem circleParticleSystem;

    public float expandSpeed = 1.5f;
    public float maxRadius = 10000.0f;
    public LayerMask activePlatforms;
    public LayerMask inactivePlatforms;

    private bool isExpanding = false;
    private bool isCooldown = false;
    private float currentRadius = 0.0f;
    private float expandTimer = 0.0f;
    private HashSet<Platform> toggledPlatforms;

    private void Start()
    {
        toggledPlatforms = new HashSet<Platform>();
    }

    private void CheckCollision()
    {
        List<Collider2D> colliders = new List<Collider2D>();
        colliders.AddRange(Physics2D.OverlapCircleAll(transform.position, currentRadius, activePlatforms));
        colliders.AddRange(Physics2D.OverlapCircleAll(transform.position, currentRadius, inactivePlatforms));

        

        foreach (Collider2D collider in colliders)
        {
            Platform platform = collider.gameObject.GetComponent<Platform>();
            if (platform.isToggleable && !toggledPlatforms.Contains(platform))
            {
                platform.Toggle();
                toggledPlatforms.Add(platform);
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

        StartCoroutine(Expanding());
    }

    IEnumerator Expanding() {
        while (isExpanding)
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

            yield return new WaitForFixedUpdate();
        }
    }
}
