using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    public CameraMove cameramove;
    public MapGeneration map;
    public Animator UIanim;
    public CameraSpeedUp camspeed;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            map.BeginGame();
            camspeed.Begin();
            cameramove.speed = cameramove.CameraSpeed;
            UIanim.SetTrigger("Start");
        }
    }
}
