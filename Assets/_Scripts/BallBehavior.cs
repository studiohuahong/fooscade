using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallBehavior : MonoBehaviour
{
    private Rigidbody rb;
    AudioSource audioData;

    private TrailRenderer tr;

    public TextMesh gameMessage1;
    public TextMesh gameMessage2;

    public GameObject redGOAL;
    public GameObject blueGOAL;

    public static bool GameStatus;
    public static bool RecGoalCheckRED;

    public float speed = 100f;
    // Start is called before the first frame update
    void Start()
    {
        audioData = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();

        tr = GetComponent<TrailRenderer>();
        tr.material = new Material(Shader.Find("Sprites/Default"));

        redGOAL.SetActive(false);
        blueGOAL.SetActive(false);

        GameStatus = true;
    }


    //when a win condition is met. It stops the ball, and resets its position to the center of the board.
    void ResetBall()
    {
        rb.velocity = Vector3.zero;
        transform.position =new  Vector3(0,0,10);
        tr.Clear();
    }

    //when our restart button is pushed. We’ll add that button later.
    void RestartGame()
    {
        Debug.Log("Restarting");
        //add a count down here

        RecGoalCheckRED = GameManager.GoalCheckRED;

        if (RecGoalCheckRED == true)
        {
            redGOAL.SetActive(true);
            blueGOAL.SetActive(false);
        }
        else
        {
            blueGOAL.SetActive(true);
            redGOAL.SetActive(false);
        }

        /*        gameMessage1.text = "GOAL!!!";
                gameMessage2.text = "GOAL!!!";*/
        GameStatus = false; //prevent duplicate counting
        StartCoroutine(ExecuteAfterTime(4f));

        //ResetBall();
    }

    void GameOver()
    {
        Debug.Log("Game Over");
        blueGOAL.SetActive(false);
        redGOAL.SetActive(false);
        Destroy(gameObject);
    }

    //waits until we collide with a paddle.
    void OnCollisionEnter(Collision coll)
    {
        audioData.Play();
        if (coll.collider.CompareTag("Player"))
        {
            //audioData.Play();
            Vector3 normal = coll.GetContact(0).normal;
            
            //rb.AddForce(-normal * 1f, ForceMode.Acceleration); //add continuous force here
            rb.AddForce(-normal*1f, ForceMode.Impulse); //add force here

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //delay function
    IEnumerator ExecuteAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        // Code to execute after the delay

        redGOAL.SetActive(false);
        blueGOAL.SetActive(false);
        gameMessage1.text = "";
        gameMessage2.text = "";
        ResetBall();
        GameStatus = true;
    }
}
