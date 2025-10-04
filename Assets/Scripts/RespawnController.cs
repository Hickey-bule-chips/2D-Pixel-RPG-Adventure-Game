using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnController : MonoBehaviour
{
    public static RespawnController instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private Vector3 respawnPoiont;
    [SerializeField] private float waitToRespawn;
    private GameObject thePlayer;
    [SerializeField] private GameObject deathEffect;

    // Start is called before the first frame update
    void Start()
    {
        thePlayer = PlayerHealthController.instance.gameObject;
        respawnPoiont=thePlayer.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetSpawn(Vector3 newPosition)
    {
        respawnPoiont = newPosition;
    }

    public void Respawn()
    {
        StartCoroutine(RespawnCo());
    }

   private IEnumerator RespawnCo()
    {
        thePlayer.SetActive(false);
        if (deathEffect!=null)
        {
            Instantiate(deathEffect,thePlayer.transform.position, thePlayer.transform.rotation);
        }
        yield return new WaitForSeconds(waitToRespawn);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        thePlayer.transform.position = respawnPoiont;
        thePlayer.SetActive(true);

        PlayerHealthController.instance.FillHealth();
    }
}
