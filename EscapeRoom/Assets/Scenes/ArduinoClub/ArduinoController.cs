using UnityEngine;
using System.IO.Ports;

public class ArduinoController : MonoBehaviour
{
    SerialPort serial = new SerialPort("COM3", 9600);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        serial.Open();
        serial.ReadTimeout = 1000;
    }

    // Update is called once per frame
    void Update()
    {
        string data = serial.ReadLine();
        int value = int.Parse(data);
        transform.rotation = Quaternion.Euler(0, value*360/1023, 0);
    }
}
