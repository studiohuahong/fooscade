using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float TimeLeft;
    public static bool TimerOn = false;

    public TextMesh TimerTxt;
    public TextMesh TimerTxt1;

    // Start is called before the first frame update
    void Start()
    {
        TimerOn = true;
        //TimeLeft = 15f;
    }

    // Update is called once per frame
    void Update()
    {
        if (TimerOn)
        {
            if (TimeLeft > 0)
            {
                TimeLeft -= Time.deltaTime;
                updateTimer(TimeLeft);
            }
            else
            {
                Debug.Log("Time is UP!");
                TimeLeft = 0;
                TimerOn = false;
            }
        }
    }

    void updateTimer(float currentTime)
    {
        currentTime += 1;

        float minutes = Mathf.FloorToInt(currentTime / 60);
        float seconds = Mathf.FloorToInt(currentTime % 60);

        TimerTxt.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        TimerTxt1.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
