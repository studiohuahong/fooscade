using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static int PlayerScore1 = 0;
    public static int PlayerScore2 = 0;
    // Start is called before the first frame update

    GameObject theBall;

    public TextMesh pscore1;
    public TextMesh pscore2;
    public TextMesh pscore11;
    public TextMesh pscore22;

    public TextMesh gameMessage;
    public TextMesh gameMessageRED1;
    public TextMesh gameMessageBLUE2;

    public GameObject restartButton;
    public GameObject restartButton2;

    public GameObject redWIN;
    public GameObject redLOSE;
    public GameObject blueWIN;
    public GameObject blueLOSE;
    public GameObject redTIE;
    public GameObject blueTIE;


    private static bool TimerCheck = false;
    private static bool RestartCheck = false;

    public static bool GoalCheckRED;

    void Start()
    {

        PlayerScore1 = RESTART.PlayerScoreInitialize;
        PlayerScore2 = RESTART.PlayerScoreInitialize;
        RestartCheck = false;
        theBall = GameObject.FindGameObjectWithTag("Ball");

        redTIE.SetActive(false);
        blueTIE.SetActive(false);
        redWIN.SetActive(false);
        redLOSE.SetActive(false);
        blueWIN.SetActive(false);
        blueLOSE.SetActive(false);
    }

    //when the ball hits the side walls.
    public static void Score(string wallID)
    {
        //Debug.Log("I am here");
        if (wallID == "rightWall")
        {
            PlayerScore1++;
            GoalCheckRED = true;
        }
        else
        {
            PlayerScore2++;
            GoalCheckRED = false;
        }
    }

/*    public void resetScore() {
        PlayerScore1 = 0;
        PlayerScore2 = 0;
        theBall.SendMessage("RestartGame", 0.5f, SendMessageOptions.RequireReceiver);
    }*/


    // Update is called once per frame
    void Update()
    {
        pscore1.text = PlayerScore1.ToString();
        pscore2.text = PlayerScore2.ToString();
        pscore11.text = PlayerScore1.ToString();
        pscore22.text = PlayerScore2.ToString();

        TimerCheck = Timer.TimerOn;
        //Debug.Log(TimerCheck);

        if (TimerCheck == false)
        {
            if(RestartCheck == false)
            {
                if (PlayerScore1 == PlayerScore2)
                {
                    //gameMessage.text = "TIE";
                    redTIE.SetActive(true);
                    blueTIE.SetActive(true);
                    gameMessageRED1.text = " ";
                    gameMessageBLUE2.text = " ";
                }
                else if (PlayerScore1 < PlayerScore2)
                {
                    //gameMessage.text = "PLAYER TWO WINS";
                    redLOSE.SetActive(true);
                    blueWIN.SetActive(true);
                    gameMessageRED1.text = " ";
                    gameMessageBLUE2.text = " ";
                }
                else if (PlayerScore1 > PlayerScore2)
                {
                    //gameMessage.text = "PLAYER ONE WINS";
                    redWIN.SetActive(true);
                    blueLOSE.SetActive(true);
                    gameMessageRED1.text = " ";
                    gameMessageBLUE2.text = " ";
                }

                theBall.SendMessage("GameOver", null, SendMessageOptions.RequireReceiver); //ResetBall
                StartCoroutine(ExecuteAfterTime(8f));
                //Instantiate(restartButton, new Vector3(0, 0, 0), Quaternion.identity);
            }
        }
    }

    IEnumerator ExecuteAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        // Code to execute after the delay
        redTIE.SetActive(false);
        blueTIE.SetActive(false);
        redWIN.SetActive(false);
        redLOSE.SetActive(false);
        blueWIN.SetActive(false);
        blueLOSE.SetActive(false);

        Instantiate(restartButton, new Vector3(0, 0, 0), Quaternion.identity);
        Instantiate(restartButton2, new Vector3(0, 0, 0), Quaternion.identity);
        RestartCheck = true;
        gameMessageRED1.text = " ";
        gameMessageBLUE2.text = " ";
    }

}
