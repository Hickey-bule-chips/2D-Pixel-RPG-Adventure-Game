using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float distanceToOpen;
    [SerializeField] private Transform exitPoint;
    [SerializeField] private float movePlayerSpeed;
    [SerializeField] private string levelToLoad;

    private PlayerController thePlayer;
    private bool playerExiting;
    // Start is called before the first frame update
    void Start()
    {
        thePlayer=PlayerHealthController.instance.GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        DoorOpenAndClose();
        PlayerExitPosition();
    }

    private void PlayerExitPosition()
    {
        if (playerExiting)
        {
            thePlayer.transform.position = Vector3.MoveTowards(thePlayer.transform.position, exitPoint.position, movePlayerSpeed * Time.deltaTime);
        }
    }

   private void DoorOpenAndClose()
    {
        if (Vector3.Distance(transform.position, thePlayer.transform.position) < distanceToOpen)
        {
            animator.SetBool("doorOpen", true);
        }
        else
        {
            animator.SetBool("doorOpen", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag=="Player")
        {
            if (!playerExiting)
            {
                thePlayer.canMove = false;
                StartCoroutine(UseDoorCo());
            }
        }
    }
    private IEnumerator UseDoorCo()
    {
        playerExiting= true;

        thePlayer.animator.enabled = false;

        UIController.instance.StartFadeToBlacke();

        yield return new WaitForSeconds(1.5f);

        RespawnController.instance.SetSpawn(exitPoint.position);
        thePlayer.canMove = true;
        thePlayer.animator.enabled=true;

        UIController.instance.StartFadeFromBlacke();

        PlayerPrefs.SetString("ContinueLevel", levelToLoad);
        PlayerPrefs.SetFloat("PosX",exitPoint.position.x);
        PlayerPrefs.SetFloat("PosY", exitPoint.position.y);
        PlayerPrefs.SetFloat("PosZ", exitPoint.position.z);

        SceneManager.LoadScene(levelToLoad);

    }
}
