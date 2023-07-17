using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    [SerializeField] Image[] heartContainers;
    [SerializeField] Sprite fullHeart;
    [SerializeField] Sprite emptyHeart;
    [SerializeField] public int currentHealth;
    private int maxHealth;
    private GameManager gameManager;

    private void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    private void Start()
    {
        maxHealth = heartContainers.Length;
    }

    
    public int PlayerHealth
    {
        get { return currentHealth; }
        set
        {
            currentHealth = Mathf.Clamp (value, 0, maxHealth);
            SetHealth(currentHealth); 
            if (currentHealth == 0)
            {
                AudioManager.audioManager.PlaySound(AudioManager.SoundType.Lose);
                gameManager.LoseScreen();
                Debug.Log("u are dead :))))))");
                //TODO: Add correct scene
            }
        }
    }

    private void SetHealth(int health)
    {
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
 
        for (int i = 0; i < heartContainers.Length; i++)
        {
            if (i < currentHealth)
            {
                heartContainers[i].sprite = fullHeart;
            }
            else
            {
                heartContainers[i].sprite = emptyHeart;

            }

            if (i < maxHealth)
            {
                heartContainers[i].enabled = true;
            }
            else
            {
                heartContainers[i].enabled = false;
            }
        }
    }

  

}
