using System.Collections;
using MTPS;
using TMPro;
using UnityEngine;

public class ConnectAlert : MonoBehaviour, ITextPackClient
{
    [SerializeField]
    bool WaitStatusOnAwake;

    [SerializeField]
    private string ConnectMessage;

    [SerializeField]
    private string DisconnectMessage;

    [SerializeField]
    private TMP_Text MessageText;

    private SerialController Serial;
    private bool currentstatus;
    private bool isready;
    private FadeInCanvas fade;
    private TextPackDirector textdirector;

    public string[] GetKeys() => new string[] { ConnectMessage, DisconnectMessage };

    private void Start()
    {
        textdirector = FindFirstObjectByType<TextPackDirector>();
        fade = GetComponent<FadeInCanvas>();
        Serial = FindFirstObjectByType<SerialController>();
        Serial.messageListener = gameObject;
        currentstatus = !WaitStatusOnAwake;
        StartCoroutine(WaitUntilConnectionChange(WaitStatusOnAwake, false));
    }

    public void TextPackUpdate() { }

    public IEnumerator WaitUntilConnectionChange(bool status, bool waituntilready)
    {
        MessageText.text = textdirector.GetKeyFromTextPack(
            status ? ConnectMessage : DisconnectMessage
        );
        yield return new WaitWhile(() => !status.Equals(currentstatus));
        yield return new WaitWhile(() => !isready.Equals(waituntilready));
        currentstatus = false;
        Serial.messageListener = null;
        fade.Fade();
    }

    void OnMessageArrived(string msg)
    {
        if (msg.Equals("READY"))
            isready = true;
    }

    void OnConnectionEvent(bool success)
    {
        currentstatus = success;
        if (isready && !success)
            isready = false;
    }
}
