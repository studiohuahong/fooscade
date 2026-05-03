using UnityEngine;
using System.Collections;

public class sideWalls: MonoBehaviour
{
    AudioSource GOALsound;
    public static bool GameStatusCheck = true;

    void Start()
    {
        GOALsound = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider hitInfo)
    {
        GameStatusCheck = BallBehavior.GameStatus;

        if(GameStatusCheck == true)
        {
            if (hitInfo.name == "Ball")
            {
                string wallName = transform.name;
                GameManager.Score(wallName);
                hitInfo.gameObject.SendMessage("RestartGame", 1.0f, SendMessageOptions.RequireReceiver);

                GOALsound.Play();

                Debug.Log("OUT");
            }
        }

    }
}