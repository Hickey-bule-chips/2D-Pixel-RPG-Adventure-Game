using System;
using System.Collections;
using System.Collections.Generic;
using System.Timers;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D theRB;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private Transform groundPoint;
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] public Animator animator;
    [SerializeField] private BulletController shotToFire;
    [SerializeField] private Transform shotPoint;
    [SerializeField] private float dashSpeed, dashTime;
    [SerializeField] private SpriteRenderer theSR, afterImage;
    [SerializeField] private float afterImageLifetime, timeBetweenAfterImage;
    [SerializeField] private Color afterImageColor;
    [SerializeField] private float waitAfterDashing;
    [SerializeField] private GameObject standing, ball;
    [SerializeField] private float waitToBall;
    [SerializeField] private Animator ballAnim;
    [SerializeField] private Transform bombPoint;
    [SerializeField] private GameObject bomb;
    [SerializeField] public bool canMove;


    private bool canDoubleJump;
    private bool isOnGround;
    private float dashCounter;
    private float afterImageCounter;
    private float dashRechargeCounter;
    private float ballCounter;
    private PlayerAbilityTracker abilities;

    // Start is called before the first frame update
    void Start()
    {
        abilities = GetComponent<PlayerAbilityTracker>();
        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        Jump();
        CheckIsGround();
        UpdateAnimation();
        ShotFire();
        BallMode();
    }

    private void Movement()
    {
        if (canMove && Time.timeScale!=0f)
        {
            //冲刺移动和滚动
            if (dashRechargeCounter > 0)
            {
                dashRechargeCounter -= Time.deltaTime;
            }
            else
            {

                if (Input.GetButtonDown("Fire2") && standing.activeSelf && abilities.canDash)
                {
                    dashCounter = dashTime;
                    ShowAfterImage();
                    AudioManager.instance.PlaySFXAdjusted(7);
                }
            }
            if (dashCounter > 0)
            {
                dashCounter = dashCounter - Time.deltaTime;

                theRB.velocity = new Vector2(dashSpeed * transform.localScale.x, theRB.velocity.y);

                afterImageCounter -= Time.deltaTime;
                if (afterImageCounter <= 0)
                {
                    ShowAfterImage();
                }
                dashRechargeCounter = waitAfterDashing;
            }
            else
            {
                //正常移动
                theRB.velocity = new Vector2(Input.GetAxisRaw("Horizontal") * moveSpeed, theRB.velocity.y);
                //转身
                if (theRB.velocity.x < 0)
                {
                    transform.localScale = new Vector3(-1f, 1f, 1f);
                }
                else if (theRB.velocity.x > 0)
                {
                    transform.localScale = Vector3.one;
                }

            }
        }
        else
        {
            theRB.velocity = Vector2.zero;
        }
    }

    private void Jump()
    {
        if (canMove)
        {

            if (Input.GetButtonDown("Jump") && (isOnGround || (canDoubleJump && abilities.canDoubleJump)))
            {
                if (isOnGround)
                {
                    canDoubleJump = true;
                    AudioManager.instance.PlaySFXAdjusted(12);
                }
                else
                {
                    canDoubleJump = false;

                    animator.SetTrigger("doubleJump");
                    AudioManager.instance.PlaySFXAdjusted(9);
                }

                theRB.velocity = new Vector2(theRB.velocity.x, jumpForce);
            }
        }
        else
        {
            theRB.velocity = Vector2.zero;
        }
    }
    private void ShotFire()
    {
        if (canMove)
        {
            if (Input.GetButtonDown("Fire1"))
            {
                if (standing.activeSelf)
                {
                    Instantiate(shotToFire, shotPoint.position, shotPoint.rotation).moveDir = new Vector2(transform.localScale.x, 0f);
                    animator.SetTrigger("shotFired");
                    AudioManager.instance.PlaySFXAdjusted(14);
                }
                else if (ball.activeSelf && abilities.canDropBomb)
                {
                    Instantiate(bomb, bombPoint.position, bombPoint.rotation);
                    AudioManager.instance.PlaySFXAdjusted(13);
                }

            }
        }
        else
        {
            theRB.velocity = Vector2.zero;
        }
    }
    private void BallMode()
    {
        if (canMove)
        {
            if (!ball.activeSelf)
            {
                if (Input.GetAxisRaw("Vertical") < -0.9f && abilities.canBecomeBall)
                {
                    ballCounter -= Time.deltaTime;
                    if (ballCounter <= 0)
                    {
                        ball.SetActive(true);
                        standing.SetActive(false);

                        AudioManager.instance.PlaySFX(6);
                    }
                }
                else
                {
                    ballCounter = waitToBall;
                }
            }
            else
            {
                if (Input.GetAxisRaw("Vertical") > 0.9f)
                {
                    ballCounter -= Time.deltaTime;
                    if (ballCounter <= 0)
                    {
                        ball.SetActive(false);
                        standing.SetActive(true);
                        AudioManager.instance.PlaySFX(10);
                    }
                }
                else
                {
                    ballCounter = waitToBall;
                }
            }
        }
        else
        {
            theRB.velocity = Vector2.zero;
        }
    }

    private void CheckIsGround()
    {
        if (canMove)
        {
            isOnGround = Physics2D.OverlapCircle(groundPoint.position, 0.2f, whatIsGround);
        }
        else
        {
            theRB.velocity = Vector2.zero;
        }
    }
    private void UpdateAnimation()
    {
        if (standing.activeSelf)
        {
            animator.SetBool("isOnGround", isOnGround);
            animator.SetFloat("moveSpeed", Mathf.Abs(theRB.velocity.x));
        }

        if (ball.activeSelf)
        {
            ballAnim.SetFloat("ballSpeed", Mathf.Abs(theRB.velocity.x));
        }


    }

    public void ShowAfterImage()
    {
        SpriteRenderer image = Instantiate(afterImage, transform.position, transform.rotation);
        image.sprite = theSR.sprite;
        image.transform.localScale = transform.localScale;
        image.color = afterImageColor;

        Destroy(image.gameObject, afterImageLifetime);

        afterImageCounter = timeBetweenAfterImage;
    }
}
