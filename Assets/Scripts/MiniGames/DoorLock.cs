using MTPS;
using TMPro;
using UnityEngine;

public class DoorLock : MonoBehaviour, ITextPackClient
{
    [SerializeField]
    private TMP_Text infoText;

    [SerializeField]
    private string DoorUnlockedMessage;

    [SerializeField]
    private string UnlockDoorMessage;

    private MiniGameHandler GameHandler;
    private SerialController Arduino;
    private TextPackDirector textdirector;

    public string[] GetKeys() => new string[] { UnlockDoorMessage, DoorUnlockedMessage };

    public void TextPackUpdate() { }

    private void Awake()
    {
        textdirector = FindFirstObjectByType<TextPackDirector>();
        infoText.text = textdirector.GetKeyFromTextPack(UnlockDoorMessage);
        GameHandler = FindFirstObjectByType<MiniGameHandler>();
        Arduino = FindFirstObjectByType<SerialController>();
        Arduino.SetTearDownFunction(ArduinoShutdown);
    }

    private void Update()
    {
        if (GameHandler.IsEnded)
        {
            ArduinoShutdown();
            return;
        }
        Arduino.SendSerialMessage("K:0");
        if (int.TryParse(Arduino.ReadSerialMessage(), out int result))
        {
            CheckStep(result);
        }
    }

    public void CheckStep(int result)
    {
        if (result.Equals(1))
        {
            infoText.text = textdirector.GetKeyFromTextPack(DoorUnlockedMessage);
            GameHandler.IsEnded = true;
        }
    }

    public void ArduinoShutdown() => Arduino.ClearQueue();
}
