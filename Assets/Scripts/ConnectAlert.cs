using System.Collections;
using UnityEngine;

public class ConnectAlert : MonoBehaviour
{
    private SerialController Serial;
    private bool currentstatus;
    private FadeInCanvas fade;

    [SerializeField]
    bool WaitStatusOnAwake;

    private void Awake()
    {
        fade = GetComponent<FadeInCanvas>();
        Serial = FindFirstObjectByType<SerialController>();
        Serial.messageListener = gameObject;
        currentstatus = !WaitStatusOnAwake;
        StartCoroutine(WaitUntilConnectionChange(WaitStatusOnAwake));
    }

    private IEnumerator WaitUntilConnectionChange(bool status)
    {
        //fade.UnFade();
        yield return new WaitWhile(() => !status.Equals(currentstatus));
        currentstatus = false;
        fade.Fade();
    }

    void OnMessageArrived(string msg)
    {
        Debug.Log("Message arrived: " + msg);
    }

    void OnConnectionEvent(bool success)
    {
        currentstatus = success;
    }
}
