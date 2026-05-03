using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class START : MonoBehaviour
{
    public TextMesh gameMessage1;
    public TextMesh gameMessage2;

    public GameObject HIT1;
    public GameObject HIT2;
    //void OnCollisionEnter(Collision collision)
    //{
    //    Debug.Log("START THE GAME");
    //    SceneManager.LoadScene(sceneName: "fooscade_MAIN");
    //}

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("START THE GAME");

        StartCoroutine(ExecuteAfterTime(3));
        gameMessage1.text = "GET READY!";
        gameMessage2.text = "GET READY!";

        HIT1.SetActive(false);
        HIT2.SetActive(false);
    }

    //delay function
    IEnumerator ExecuteAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        // Code to execute after the delay
        SceneManager.LoadScene(sceneName: "fooscade_MAIN");
    }
}
