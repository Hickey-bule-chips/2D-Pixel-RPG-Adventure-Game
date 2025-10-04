using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] private float bulletSpeed;
    [SerializeField] private Rigidbody2D theRB;
    [SerializeField] private GameObject impactEffect;
    [SerializeField] private float damageAmount;
    public Vector2 moveDir;



   private void Update()
    {
        BulletMove();
    }

    private void BulletMove()
    {
        theRB.velocity = moveDir * bulletSpeed;
    }

    //碰到tilemap时自动销毁
    private void CheckTagToDamage(Collider2D other)
    {
        if (other.tag == "Enemy")
        {
            other.GetComponent<EnemyHealthController>().DamageEnemy(damageAmount);
        }
        if (other.tag=="Boss")
        {
            BossHealthController.instance.TakeDamage(damageAmount);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        //检查是否是enmey的tag来执行伤害
        CheckTagToDamage(other);
        if (impactEffect != null)
        {
            Instantiate(impactEffect, transform.position, Quaternion.identity);
        }
        AudioManager.instance.PlaySFXAdjusted(3);
        Destroy(gameObject);
    }


    //没有遇到collider时如何销毁
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
