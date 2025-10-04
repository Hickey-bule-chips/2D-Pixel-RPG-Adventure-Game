using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombController : MonoBehaviour
{
    [SerializeField] private float timeToExplode;
    [SerializeField] private GameObject explosion;

    [SerializeField] private float blastRange;
    [SerializeField] private LayerMask whatIsDestructible;

    [SerializeField] private float damageAmount;
    [SerializeField] private LayerMask whatIsDamageable;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ExplosionMovement();
    }

    private void ExplosionMovement()
    {
        timeToExplode -= Time.deltaTime;
        if (timeToExplode<=0)
        {
            if (explosion!=null)
            {
                Instantiate(explosion, transform.position, transform.rotation);
            }
            Destroy(gameObject);
            DestructibleObjects();
        }
    }
    private void DestructibleObjects()
    {
        Collider2D[] objectsToRemove = Physics2D.OverlapCircleAll(transform.position, blastRange, whatIsDestructible);
        if (objectsToRemove.Length > 0)
        {
            foreach (Collider2D col in objectsToRemove)
            {
                Destroy(col.gameObject);
            }
        }

        Damage();
    }

    private void Damage()
    {
        Collider2D[] objectsToDamage = Physics2D.OverlapCircleAll(transform.position, blastRange, whatIsDamageable);

        foreach (Collider2D col in objectsToDamage)
        {
            EnemyHealthController enemyHealth = col.GetComponent<EnemyHealthController>();
            if (enemyHealth != null)
            {
                enemyHealth.DamageEnemy(damageAmount);
            }
        }
        AudioManager.instance.PlaySFXAdjusted(4);
    }
}
