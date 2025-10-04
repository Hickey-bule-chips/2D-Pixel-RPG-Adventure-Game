using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePlayer : MonoBehaviour
{
    [SerializeField] private float damageAmount;
    [SerializeField] private bool destroyOnDamage;
    [SerializeField] private GameObject destroyEffect;
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag=="Player")
        {
            DealDamage();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag=="Player")
        {
            DealDamage();
        }
    }

    private void DealDamage()
    {
        PlayerHealthController.instance.DamagePlayer(damageAmount);
        if (destroyOnDamage)
        {
            if (destroyEffect!=null)
            {
                Instantiate(destroyEffect, transform.position, transform.rotation);
            }
            Destroy(gameObject);
        }
    }
}
