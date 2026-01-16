using System.Collections;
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

    private void Start()
    {
        _serialController = GetComponent<SerialController>();
        _serialController.enabled = false;
        _com = new SerialPort();
        _com.BaudRate = 9600;
        StartCoroutine(nameof(WaitUntilDevice));
    }

    private IEnumerator WaitUntilDevice()
    {
        while (availablePorts.Count.Equals(0))
        {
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
                availablePorts.Remove("/dev/ttyS0");
                availablePorts.Remove("COM1");
            }
            if (availablePorts.Count.Equals(0))
                yield return new WaitForSeconds(1);
            else
                break;
        }
        _serialController.portName = availablePorts[0];
        _serialController.enabled = true;
        portDropdown.AddOptions(availablePorts);
        portDropdown = null;
    }
}
