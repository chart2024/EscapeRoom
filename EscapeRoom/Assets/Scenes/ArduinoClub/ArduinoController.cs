using UnityEngine;
using System.IO.Ports;

public class ArduinoController : MonoBehaviour
{
    SerialPort serial = new SerialPort("COM3", 9600);
    private float rotationtryx;
    private float rotationtryy;
    private float rotationtryz;
    private string xdata;
    private string ydata;
    private string zdata;  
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
        Debug.Log(data);
        string[] dataseparated = data.Split(',');

        if (dataseparated[0] != null)
        {
            xdata = dataseparated[0];
        }
        if (dataseparated[1] != null)
        {
            ydata = dataseparated[1];
        }
        if (dataseparated[2] != null)
        {
            zdata = dataseparated[2];
        }

        if(float.TryParse(xdata, out float xvalue) != false )
        {
            rotationtryx = xvalue;
            Debug.Log("x " + rotationtryx);
        }
        if (float.TryParse(ydata, out float value) != false)
        {
            rotationtryy = value;
            Debug.Log("y " + rotationtryy);
        }
        if (float.TryParse(zdata, out float zvalue) != false)
        {
            rotationtryz = zvalue;
            Debug.Log("z " + rotationtryz);
        }
        //float value = float.Parse(data);
        transform.rotation = Quaternion.Euler(rotationtryx * 360 / 100000, rotationtryy*360/100000, rotationtryz * 360 / 100000);
    }
}
