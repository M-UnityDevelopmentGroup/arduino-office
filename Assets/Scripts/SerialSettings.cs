using System.Collections.Generic;
using System.IO.Ports;
using TMPro;
using UnityEngine;

public class SerialSettings : MonoBehaviour
{
    [SerializeField]
    private List<string> availablePorts;

    [SerializeField]
    private TMP_Dropdown portDropdown;
    private SerialController _serialController;
    private SerialPort _com;

    public void SetPortName(int portName)
    {
        _serialController.enabled = false;
        _serialController.portName = availablePorts[portName];
        _serialController.enabled = true;
    }

    void Start()
    {
        _serialController = GetComponent<SerialController>();
        _serialController.enabled = false;
        _com = new SerialPort();
        _com.BaudRate = 9600;
        foreach (string s in SerialPort.GetPortNames())
        {
            _com.Close();
            _com.PortName = s;
            try
            {
                _com.Open();
                availablePorts.Add(s);
            }
            catch { }
        }

        if (availablePorts.Count.Equals(0))
        {
            availablePorts.Add("NONE");
        }
        else
        {
            availablePorts.Remove("/dev/ttyS0");
            availablePorts.Remove("COM1");
            _serialController.portName = availablePorts[0];
            _serialController.enabled = true;
        }

        portDropdown.AddOptions(availablePorts);
        portDropdown = null;
    }
}
