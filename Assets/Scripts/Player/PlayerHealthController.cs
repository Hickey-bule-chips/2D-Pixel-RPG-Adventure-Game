using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealthController : MonoBehaviour
{
    public static PlayerHealthController instance;

    private void Awake()
    {
        if (instance==null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }

    //[HideInInspector]
    [SerializeField] public float currentHealth;
    [SerializeField] public float maxHealth;
    [SerializeField] private float invincibilityLength; //无敌状态
    private float invinCounter;
    [SerializeField] float flashLength;
    private float flashCounter;
    [SerializeField] private SpriteRenderer[] playerSprites;
    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;

        
    }

    // Update is called once per frame
    void Update()
    {
        CalmDown();
    }

    private void CalmDown()
    {
        if (invinCounter > 0)
        {
            invinCounter -= Time.deltaTime;

            flashCounter -= Time.deltaTime;

            if (flashCounter<=0)
            {
                foreach (SpriteRenderer sr in playerSprites)
                {
                    sr.enabled = !sr.enabled;
                }
                flashCounter = flashLength;
            }

            if (invinCounter<=0)
            {
                foreach (SpriteRenderer sr in playerSprites)
                {
                    sr.enabled = true;
                }
                flashCounter = 0f;
            }
        }
    }

    public void DamagePlayer(float damageAmount)
    {
        if (invinCounter <= 0)
        {
            currentHealth -= damageAmount;

            if (currentHealth <= 0)
            {
                currentHealth = 0;
                //gameObject.SetActive(false);
                RespawnController.instance.Respawn();
                AudioManager.instance.PlaySFX(8);
            }
            else
            {
                invinCounter = invincibilityLength;
                AudioManager.instance.PlaySFXAdjusted(11);
            }
            UIController.instance.UpdateHealth(currentHealth, maxHealth);
        }
    }

    public void FillHealth()
    {
        currentHealth = maxHealth;
        UIController.instance.UpdateHealth(currentHealth, maxHealth);
    }

    public void HealPlayer(float healAmount)
    {
        currentHealth += healAmount;
        if (currentHealth>maxHealth)
        {
            currentHealth = maxHealth;
        }
        UIController.instance.UpdateHealth(currentHealth, maxHealth);
    }
}
