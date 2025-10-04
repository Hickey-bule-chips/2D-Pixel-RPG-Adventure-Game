using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatroller : MonoBehaviour
{
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float movespeed, waitAtPoints;
    [SerializeField] private float jumpForce;
    [SerializeField] private Rigidbody2D theRB;
    [SerializeField] private Animator animator;

    private int currentPoint;
    private float waitCounter;

    // Start is called before the first frame update
    void Start()
    {
        waitCounter = waitAtPoints;

        PatrolPointNoMove();
    }

    // Update is called once per frame
    void Update()
    {
        CheckDistanceToMove();
        UpdateAnimator();
    }

    private void CheckDistanceToMove()
    {
        if (Mathf.Abs(transform.position.x - patrolPoints[currentPoint].position.x)>0.2f)
        {
            if (transform.position.x < patrolPoints[currentPoint].position.x)
            {
                theRB.velocity = new Vector2(movespeed, theRB.velocity.y);
                //翻转
                transform.localScale = new Vector3(-1f, 1f, 1f);
            }
            else
            {
                theRB.velocity = new Vector2(-movespeed, theRB.velocity.y);
                //翻转
                transform.localScale = Vector3.one;
            }
            Jump();
        }
        else
        {
            MoveToNext();
        }
    }

    private void Jump()
    {
        if (transform.position.y < patrolPoints[currentPoint].position.y - 0.5f && theRB.velocity.y < 0.1f)
        {
            theRB.velocity = new Vector2(theRB.velocity.x, jumpForce);
        }
    }

    private void MoveToNext()
    {
        theRB.velocity = new Vector2(0f, theRB.velocity.y);
        waitCounter -= Time.deltaTime;
        if (waitCounter <= 0)
        {
            waitCounter = waitAtPoints;
            currentPoint++;

            if (currentPoint >= patrolPoints.Length)
            {
                currentPoint = 0;
            }
        }
    }
    private void UpdateAnimator()
    {
       animator.SetFloat("CarbMoveSpeed",Mathf.Abs(theRB.velocity.x));
    }


    private void PatrolPointNoMove()
    {
        foreach (Transform pPoint in patrolPoints)
        {
            pPoint.SetParent(null);
        }
    }

}
