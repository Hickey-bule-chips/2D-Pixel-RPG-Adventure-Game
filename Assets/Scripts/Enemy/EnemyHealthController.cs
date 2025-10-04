using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealthController : MonoBehaviour
{
    [SerializeField] private float totalHealth;
    [SerializeField] private GameObject deathEffect;

    public void DamageEnemy(float damageAmount)
    {
        totalHealth-=damageAmount;

        if (totalHealth<=0)
        {
            if (deathEffect!=null)
            {
                Instantiate(deathEffect, transform.position, transform.rotation);
            }
            Destroy(gameObject);
            AudioManager.instance.PlaySFX(4);
        }
    }
}
