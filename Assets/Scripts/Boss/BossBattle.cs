using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBattle : MonoBehaviour
{
   private CameraController theCam;
    [SerializeField] private Transform camPosition;
    [SerializeField] private float camSpeed;

    [SerializeField] private int threshold1, threshold2;
    [SerializeField] private float activeTime, fadeoutTime, inactiveTime;
    private float activeCounter, fadeCounter, inactiveCounter;
    [SerializeField] private Transform[] spawnPoints;
    private Transform targetPoint;
    [SerializeField] private float moveSpeed;

    [SerializeField] private Animator animator;
    [SerializeField] private Transform theBoss;
    [SerializeField] private float timeBetweenShots1, timeBetweenShots2;
    private float shotCounter;
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform shotPoint;
    [SerializeField] private GameObject winObjects;
    [SerializeField] private string bossRef;
    private bool battleEnded;

    // Start is called before the first frame update
    void Start()
    {
        theCam = FindObjectOfType<CameraController>();
        theCam.enabled= false;

        activeCounter = activeTime;
        shotCounter = timeBetweenShots1;

        AudioManager.instance.PlayBossMusic();
    }

    // Update is called once per frame
    void Update()
    {
        theCam.transform.position = Vector3.MoveTowards(theCam.transform.position, camPosition.position, camSpeed * Time.deltaTime);

        if (!battleEnded)
        {
            BossDisplayAndMove1();
        }
        else
        {
            fadeCounter -= Time.deltaTime;
            if (fadeCounter < 0)
            {
                if (winObjects != null)
                {
                    winObjects.SetActive(true);
                    winObjects.transform.SetParent(null);
                }

                theCam.enabled = true;

                gameObject.SetActive(false);

                AudioManager.instance.PlayLevelMusic();

                PlayerPrefs.SetInt(bossRef, 1);
            }
        }
    }

    private void BossDisplayAndMove1()
    {
        if (BossHealthController.instance.currentHealth > threshold1)
        {
            if (activeCounter > 0)
            {
                activeCounter -= Time.deltaTime;
                if (activeCounter <= 0)
                {
                    fadeCounter = fadeoutTime;
                    animator.SetTrigger("vanish");
                }

                shotCounter -= Time.deltaTime;
                if (shotCounter <= 0)
                {
                    shotCounter = timeBetweenShots1;

                    Instantiate(bullet, shotPoint.position, Quaternion.identity);
                }
            }
            else if (fadeCounter > 0)
            {
                fadeCounter -= Time.deltaTime;
                if (fadeCounter <= 0)
                {
                    theBoss.gameObject.SetActive(false);
                    inactiveCounter = inactiveTime;
                }
            }
            else if (inactiveCounter > 0)
            {
                inactiveCounter -= Time.deltaTime;
                if (inactiveCounter <= 0)
                {
                    theBoss.position = spawnPoints[Random.Range(0, spawnPoints.Length)].position;
                    theBoss.gameObject.SetActive(true);

                    activeCounter = activeTime;

                    shotCounter = timeBetweenShots1;
                }
            }
        }
        else
        {
            if (targetPoint == null)
            {
                targetPoint = theBoss;
                fadeCounter = fadeoutTime;
                animator.SetTrigger("vanish");
            }
            else
            {
                BossDisplayAndMove_2();
            }
        }
    }

    private void BossDisplayAndMove_2()
    {
        if (Vector3.Distance(theBoss.position, targetPoint.position) > .02f)
        {
            theBoss.position = Vector3.MoveTowards(theBoss.position, targetPoint.position, moveSpeed * Time.deltaTime);


            if (Vector3.Distance(theBoss.position, targetPoint.position) <= .02f)
            {
                fadeCounter = fadeoutTime;
                animator.SetTrigger("vanish");
            }

            shotCounter -= Time.deltaTime;
            if (shotCounter <= 0)
            {
                if (PlayerHealthController.instance.currentHealth > threshold2)
                {
                    shotCounter = timeBetweenShots1;
                }
                else
                {
                    shotCounter = timeBetweenShots2;
                }

                Instantiate(bullet, shotPoint.position, Quaternion.identity);
            }
        }
        else if (fadeCounter > 0)
        {
            fadeCounter -= Time.deltaTime;
            if (fadeCounter <= 0)
            {
                theBoss.gameObject.SetActive(false);
                inactiveCounter = inactiveTime;
            }
        }
        else if (inactiveCounter > 0)
        {
            inactiveCounter -= Time.deltaTime;
            if (inactiveCounter <= 0)
            {
                theBoss.position = spawnPoints[Random.Range(0, spawnPoints.Length)].position;

                targetPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
                int whileBreaker = 0;
                while (targetPoint.position == theBoss.position && whileBreaker < 100)
                {
                    targetPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

                    whileBreaker++;
                }

                theBoss.gameObject.SetActive(true);

                if (PlayerHealthController.instance.currentHealth > threshold2)
                {
                    shotCounter = timeBetweenShots1;
                }
                else
                {
                    shotCounter = timeBetweenShots2;
                }
            }
        }
    }

    public void EndBattle()
    {
        battleEnded = true;

        fadeCounter = fadeoutTime;
        animator.SetTrigger("vanish");
        theBoss.GetComponent<Collider2D>().enabled = false;

        BossBullet[] bullets = FindObjectsOfType<BossBullet>();
        if (bullets.Length > 0)
        {
            foreach (BossBullet bb in bullets)
            {
                Destroy(bb.gameObject);
            }
        }

    }
}