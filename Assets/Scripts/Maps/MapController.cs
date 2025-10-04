using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapController : MonoBehaviour
{
    public static MapController instance;

    private void Awake()
    {
        if (instance==null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public GameObject[] maps;
    public GameObject fullMapCam;
    // Start is called before the first frame update
    void Start()
    {
        OnlySeeActive();
    }

    private void OnlySeeActive()
    {
        foreach (GameObject map in maps)
        {
            if (PlayerPrefs.GetInt("Map_" + map.name) == 1)
            {
                map.SetActive(true);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        FullScreenOpen();
    }

    private void FullScreenOpen()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (!UIController.instance.fullScreenMap.activeInHierarchy)
            {
                UIController.instance.fullScreenMap.SetActive(true);
                Time.timeScale = 0f;
                fullMapCam.SetActive(true);
            }
            else
            {
                UIController.instance.fullScreenMap.SetActive(false);
                Time.timeScale = 1f;
                fullMapCam.SetActive(false);
            }
        }
    }

    public void ActivateMap(string mapToActivate)
    {
        foreach (GameObject map in maps)
        {
            if (map.name==mapToActivate)
            {
                map.SetActive(true);
                PlayerPrefs.SetInt("Map_" + mapToActivate, 1);
            }
        }
    }
}
