using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthController : MonoBehaviour
{
    public static BossHealthController instance;

    private void Awake()
    {
        instance = this;
    }

    [SerializeField] private Slider bossHealthSlider;
    public float currentHealth;
    [SerializeField] private BossBattle theBoss;

    // Start is called before the first frame update
    void Start()
    {
        bossHealthSlider.maxValue= currentHealth;
        bossHealthSlider.value= currentHealth;
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth-=damageAmount;
        if (currentHealth<=0)
        {
            currentHealth = 0;

            theBoss.EndBattle();
            AudioManager.instance.PlaySFX(0);
        }
        else
        {
            AudioManager.instance.PlaySFX(1);
        }

        bossHealthSlider.value= currentHealth;
    }
}
