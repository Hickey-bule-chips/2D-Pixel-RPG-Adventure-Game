using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFlyingController : MonoBehaviour
{
    [SerializeField] private float rangeToStartChase;
    private bool isChasing;
    [SerializeField] private float moveSpeed, turnSpeed;
    private Transform player;
    [SerializeField] private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        player = PlayerHealthController.instance.transform;
    }

    // Update is called once per frame
    void Update()
    {
        ChashBehaviour();
    }

    private void ChashBehaviour()
    {
        if (!isChasing)
        {
            if (Vector3.Distance(transform.position,player.position)<rangeToStartChase)
            {
                isChasing = true;
                animator.SetBool("isChasing", isChasing);
            }
        }
        else
        {
            ChashRotDirWithPlayer();
        }
    }
    /// <summary>
    /// 追逐旋转方向跟随玩家移动
    /// </summary>
    private void ChashRotDirWithPlayer()
    {
        if (player.gameObject.activeSelf)
        {
            Vector3 direction = transform.position - player.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion targetRot = Quaternion.AngleAxis(angle, Vector3.forward);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
            //transform.position = Vector3.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
            transform.position += -transform.right * moveSpeed * Time.deltaTime;
        }
    }
}
