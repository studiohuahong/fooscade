using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.IO.Ports;
using System.Threading;


public class SimpleSerial : MonoBehaviour
{

    public String portName = "COM7";  // use the port name for your Arduino, such as /dev/tty.usbmodem1411 for Mac or COM3 for PC
    public GameObject PLAYER1;
    public GameObject leftPaddle;
    public GameObject leftPaddle2;
    public GameObject PLAYER2;
    public GameObject rightPaddle;
    public GameObject rightPaddle2;

    private SerialPort serialPort = null; 
    private int baudRate = 115200;  // match your rate from your serial in Arduino
    private int readTimeOut = 500;

    private string serialInput;

    bool programActive = true;
    Thread thread;

    void Start()
    {
        try
        {
            serialPort = new SerialPort();
            serialPort.PortName = portName;
            serialPort.BaudRate = baudRate;
            serialPort.ReadTimeout = readTimeOut;
            serialPort.Open();
        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
        }
        thread = new Thread(new ThreadStart(ProcessData));  // serial events are now handled in a separate thread
        thread.Start();
    }

    void ProcessData()
    {
        Debug.Log("Thread: Start");
        while (programActive)
        {
            try
            {
                serialInput = serialPort.ReadLine();
            }
            catch (TimeoutException)
            {

            }
        }
        Debug.Log("Thread: Stop");
    }

    void Update()
    {
        if (serialInput != null)
        {
            string[] strEul = serialInput.Split(';');  // parses using semicolon ; into a string array called strEul. I originally was sending Euler angles for gyroscopes
            if (strEul.Length == 6) // only uses the parsed data if every input expected has been received. In this case, 2 inputs consisting of a button (0 or 1) and an analog values between 0 and 1023
            {
                //PLAYER 1 ****************************************************
                float readout1A = float.Parse(strEul[0]);
                readout1A = Mathf.Clamp(readout1A, 200f, 824f);
                readout1A = map(readout1A, 200f, 824f, 0.8f, 3.6f);
                //flip y
                //readout *= -1f;

                float readout1B = float.Parse(strEul[1]);
                readout1B = Mathf.Clamp(readout1B, 200f, 824f);
                readout1B = map(readout1B, 200f, 824f, 0.8f, 3.6f);


                //move by the value from slider
                Vector3 cPos = leftPaddle.transform.localPosition;
                Vector3 cPos2 = leftPaddle2.transform.localPosition;
                cPos = new Vector3(cPos.x, readout1B, cPos.z);
                cPos2 = new Vector3(cPos.x, -readout1A, cPos.z);
                leftPaddle.transform.localPosition = cPos;
                leftPaddle2.transform.localPosition = cPos2;

                //rotate father object by the value from potentiometer
                float readoutRotate1 = float.Parse(strEul[2]);
                readoutRotate1 = Mathf.Clamp(readoutRotate1, 200f, 824f);
                readoutRotate1 = map(readoutRotate1, 200f, 824f, 0f, 360f);

                //PLAYER 2 ****************************************************
                float readout2A = float.Parse(strEul[3]);
                readout2A = Mathf.Clamp(readout2A, 200f, 824f);
                readout2A = map(readout2A, 200f, 824f, 0.8f, 3.6f);

                float readout2B = float.Parse(strEul[4]);
                readout2B = Mathf.Clamp(readout2B, 200f, 824f);
                readout2B = map(readout2B, 200f, 824f, 0.8f, 3.6f);

                Vector3 cPos3 = rightPaddle.transform.localPosition;
                Vector3 cPos4 = rightPaddle2.transform.localPosition;
                cPos3 = new Vector3(cPos3.x, readout2B, cPos3.z);
                cPos4 = new Vector3(cPos3.x, -readout2A, cPos3.z);
                rightPaddle.transform.localPosition = cPos3;
                rightPaddle2.transform.localPosition = cPos4;

                //rotate father object by the value from potentiometer
                float readoutRotate2 = float.Parse(strEul[5]);
                readoutRotate2 = Mathf.Clamp(readoutRotate2, 200f, 824f);
                readoutRotate2 = map(readoutRotate2, 200f, 824f, 0f, 360f);


                //ROTATE!
/*                PLAYER1.transform.transform.rotation = Quaternion.Euler(0, 0, readoutRotate1);
                PLAYER2.transform.transform.rotation = Quaternion.Euler(0, 0, readoutRotate2);*/

                PLAYER1.transform.rotation = Quaternion.Euler(0, 0, readoutRotate1);
                PLAYER2.transform.rotation = Quaternion.Euler(0, 0, readoutRotate2);

            }
        }
    }


    public static float map(float value, float leftMin, float leftMax, float rightMin, float rightMax)
    {
        return rightMin + (value - leftMin) * (rightMax - rightMin) / (leftMax - leftMin);
    }

    public void OnDisable()  // attempts to closes serial port when the gameobject script is on goes away
    {
        programActive = false;
        if (serialPort != null && serialPort.IsOpen)
            serialPort.Close();
    }
}