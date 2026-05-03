using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RESTART : MonoBehaviour
{
    public static int PlayerScoreInitialize = 0;
    //private static float restartTimer;

    //void OnCollisionEnter(Collision collision)
    //{
    //    Debug.Log("START THE GAME");
    //    SceneManager.LoadScene(sceneName: "fooscade_MAIN");
    //}

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("RESTART THE GAME");
        SceneManager.LoadScene(sceneName: "START");
    }
}
