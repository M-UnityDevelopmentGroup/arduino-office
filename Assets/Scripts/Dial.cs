using System.Collections;
using DG.Tweening;
using Game.Input;
using MTPS;
using TMPro;
using Unity.Burst;
using UnityEngine;
using UnityEngine.UI;

[BurstCompile]
public class Dial : MonoBehaviour
{
    [SerializeField]
    private TMP_Text DialogText;

    [SerializeField]
    private TMP_Text LabelText;

    [SerializeField]
    private AudioClip ButtonSound;

    [SerializeField]
    private AudioSource AudioSource;

    [SerializeField]
    private float PitchMax = 1.2f;
    public float PitchMaxF
    {
        set => PitchMax = value;
    }

    [SerializeField]
    private float PitchMin = 0.8f;
    public float PitchMinF
    {
        set => PitchMin = value;
    }

    [SerializeField]
    private Button RotateButton;

    [SerializeField]
    private TextAsset JsonFile;
    public TextAsset JsonFileF
    {
        set => JsonFile = value;
    }
    private Dialogs.Part DialogPart;

    [SerializeField]
    private AudioClip[] TextSound;
    public AudioClip[] TextSoundF
    {
        set => TextSound = value;
    }
    private bool IsEnded;
    public bool IsEndedF
    {
        get => IsEnded;
        set => IsEnded = value;
    }
    private TextPackDirector textDirector;

    private void Awake() => textDirector = GameObject.FindFirstObjectByType<TextPackDirector>();

    public IEnumerator Dialog()
    {
        DialogPart = Dialogs.CreateFromJSON(JsonFile.text);
        DialogText.text = null;
        LabelText.text = textDirector.GetKeyFromTextPack(DialogPart.Label);
        RotateButton.interactable = false;
        yield return new WaitForSeconds(0.5f);
        foreach (string TextPart in DialogPart.Texts)
        {
            DialogText.text = null;
            foreach (char a in textDirector.GetKeyFromTextPack(TextPart))
            {
                AudioSource.pitch = Random.Range(PitchMin, PitchMax);
                AudioSource.PlayOneShot(TextSound[Random.Range(0, TextSound.Length - 1)]);
                DialogText.text += a;
                yield return new WaitForSeconds(0.06f);
            }
            yield return new WaitUntil(() => InputHandler.DialogNextPhrase.WasReleasedThisFrame());
            AudioSource.PlayOneShot(ButtonSound);
        }
        IsEnded = true;
        RotateButton.interactable = true;
        DialogText.text = null;
        GetComponent<RectTransform>()
            .DOSizeDelta(new Vector2(GetComponent<RectTransform>().sizeDelta.x, -5), 0.75f)
            .SetEase(Ease.InOutCubic)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
    }
}
