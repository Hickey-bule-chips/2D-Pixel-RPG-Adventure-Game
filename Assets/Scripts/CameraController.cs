using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private PlayerController player;

    [SerializeField] private BoxCollider2D booundsBox;

    private float halfHeight, halfWidth;
    // Start is called before the first frame update
    void Start()
    {
        player = FindObjectOfType<PlayerController>();
        ClampTheCamera();
        AudioManager.instance.PlayLevelMusic();
    }

    // Update is called once per frame
    void Update()
    {
        FindTarget();
    }

    private void FindTarget()
    {
        if (player != null)
        {
            transform.position = new Vector3(
               Mathf.Clamp(player.transform.position.x, booundsBox.bounds.min.x + halfWidth, booundsBox.bounds.max.x - halfWidth),
                Mathf.Clamp(player.transform.position.y, booundsBox.bounds.min.y + halfHeight, booundsBox.bounds.max.y - halfHeight),
                transform.position.z);
        }
        else
        {
            player=FindObjectOfType<PlayerController>();
        }
    }
    private void ClampTheCamera()
    {
        halfHeight = Camera.main.orthographicSize;
        halfWidth = halfHeight * Camera.main.aspect;
    }
}
