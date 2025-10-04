using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AbilityUnlock : MonoBehaviour
{
    public bool unlockDoubleJump, unlockDash, unlockBecomeBall, unlockDropBomb;
    [SerializeField] private GameObject pickupEffect;
    [SerializeField] private string unlockMessage;
    [SerializeField] private TMP_Text unlockText;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag=="Player")
        {
            PlayerAbilityTracker player = other.GetComponentInParent<PlayerAbilityTracker>();
            if (unlockDoubleJump)
            {
                player.canDoubleJump = true;
                PlayerPrefs.SetInt("DoubleJumpUnlocked", 1);
            }
            if (unlockDash)
            {
                player.canDash = true;
                PlayerPrefs.SetInt("DashUnlocked", 1);
            }
            if (unlockBecomeBall)
            {
                player.canBecomeBall = true;
                PlayerPrefs.SetInt("BallUnlocked", 1);
            }
            if (unlockDropBomb)
            {
                player.canDropBomb = true;
                PlayerPrefs.SetInt("BombUnlocked", 1);
            }
            Instantiate(pickupEffect, transform.position, transform.rotation);
            ShowUnlockText();
            Destroy(unlockText.transform.parent.gameObject, 3f);
            Destroy(gameObject);
            AudioManager.instance.PlaySFX(5);
        }
    }

    private void ShowUnlockText()
    {
        unlockText.transform.parent.SetParent(null);
        unlockText.transform.parent.position = transform.position;
        unlockText.text = unlockMessage;
        unlockText.gameObject.SetActive(true);
    }
}
