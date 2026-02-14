using DG.Tweening;
using MTPS;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MorseCodePuzzle : MonoBehaviour, ITextPackClient
{
    [SerializeField]
    private TMP_Text inputText;

    [SerializeField]
    private TMP_Text resultText;

    [SerializeField]
    private string EnterSequenceMessage;

    [SerializeField]
    private string CorrectSequenceMessage;

    [SerializeField]
    private string IncorrectSequenceMessage;

    [SerializeField]
    private InputAction morseInput;

    [SerializeField]
    private string correctSequence;

    private SerialController Arduino;
    private bool isHolding = false;
    private float pressTime = 0f;
    private const float holdThreshold = 0.5f;
    private string inputSequence;
    private MiniGameHandler GameHandler;
    private TextPackDirector textdirector;
    private bool gameActive = false;

    public string[] GetKeys() =>
        new string[] { CorrectSequenceMessage, IncorrectSequenceMessage, EnterSequenceMessage };

    private void Awake()
    {
        textdirector = FindFirstObjectByType<TextPackDirector>();
        GameHandler = FindFirstObjectByType<MiniGameHandler>();
        Arduino = FindFirstObjectByType<SerialController>();
        morseInput = new InputAction("MorsePress", InputActionType.Button);
        morseInput.AddBinding("<Keyboard>/space");
        morseInput.performed += ctx => StartPress();
        morseInput.canceled += ctx => EndPress();
        morseInput.Enable();
        //StartGame();
    }

    public void TextPackUpdate() { }

    public void Start()
    {
        gameActive = true;
        inputSequence = null;
        inputText.text = null;
        resultText.text = textdirector.GetKeyFromTextPack(EnterSequenceMessage);
        Arduino.SendSerialMessage($"M:{correctSequence}");
    }

    private void Update()
    {
        if (isHolding)
        {
            pressTime += Time.deltaTime;
        }
    }

    private void StartPress()
    {
        if (!isHolding && gameActive)
        {
            isHolding = true;
            pressTime = 0f;
        }
    }

    private void EndPress()
    {
        if (gameActive)
        {
            isHolding = false;
            if (pressTime >= holdThreshold)
            {
                inputSequence += "-";
            }
            else
            {
                inputSequence += ".";
            }
            inputText.text = inputSequence;
            if (inputSequence.Length >= correctSequence.Length)
            {
                CheckSequence();
            }
        }
    }

    private void CheckSequence()
    {
        if (inputSequence.Equals(correctSequence))
        {
            resultText.text = textdirector.GetKeyFromTextPack(CorrectSequenceMessage);
            gameActive = false;
            GameHandler.IsEnded = true;
        }
        else
        {
            resultText.text = textdirector.GetKeyFromTextPack(IncorrectSequenceMessage);
            resultText.transform.DOShakePosition(2, 5, 10);
            inputSequence = "";
            inputText.text = "";
        }
    }
}
