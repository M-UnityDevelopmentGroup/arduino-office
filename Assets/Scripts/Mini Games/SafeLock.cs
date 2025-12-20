using DG.Tweening;
using TMPro;
using UnityEngine;

public class SafeLock : MonoBehaviour
{
    [SerializeField]
    private Transform safeLock;

    [SerializeField]
    private TMP_Text infoText;

    [SerializeField]
    private AudioClip Click;

    [SerializeField]
    private int[] Combination;

    private float CurrentRotation;
    private int CurrentStep;
    private int Step;
    private MiniGameHandler GameHandler;
    private SerialController Arduino;
    private AudioSource Source;

    private void Awake()
    {
        GameHandler = FindFirstObjectByType<MiniGameHandler>();
        Arduino = FindFirstObjectByType<SerialController>();
        Source = FindFirstObjectByType<AudioSource>();
        Arduino.SetTearDownFunction(ArduinoShutdown);
    }

    private void Update()
    {
        Arduino.SendSerialMessage("P:20");
        if (int.TryParse(Arduino.ReadSerialMessage(), out int result))
        {
            CurrentStep = result;
            Rotate(CurrentStep);
            CheckStep();
        }
    }

    private void CheckStep()
    {
        if (Step < Combination.Length && Combination[Step].Equals(CurrentStep))
        {
            Source.PlayOneShot(Click);
            Step++;
            if (Step >= Combination.Length)
            {
                GameHandler.IsEnded = true;
                ArduinoShutdown();
            }
        }
    }

    private void Rotate(float angle)
    {
        if (GameHandler.IsEnded || angle.Equals(CurrentRotation))
            return;
        UpdateInfoText();
        CurrentRotation = Mathf.Round(angle * 18);
        safeLock.DOLocalRotate(new Vector3(0, 0, CurrentRotation), 0.1f);
        UpdateInfoText();
    }

    private void UpdateInfoText()
    {
        infoText.text = $"Steps Completed: {Step}";
    }

    private void ArduinoShutdown() => Arduino.ClearQueue();
}
