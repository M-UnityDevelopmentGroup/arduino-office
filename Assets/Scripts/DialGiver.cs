using System.Collections;
using Game.Input;
using Unity.Burst;
using UnityEngine;

[BurstCompile]
public class DialGiver : MonoBehaviour
{
    [SerializeField]
    private Dial DialogPanel;

    [SerializeField]
    private TextAsset JsonToUse;

    [SerializeField]
    private float PitchMax = 1.2f;

    [SerializeField]
    private float PitchMin = 0.8f;

    [SerializeField]
    private AudioClip[] TextSoundsToUse;

    private void Start()
    {
        //DialogPanel = //GameObject.Find("Systems").GetComponent<GameObjectFinder>().FoundDisabledObjectsF[0];
    }

    public void SetDial(TextAsset Json)
    {
        JsonToUse = Json;
    }

    public void GiveDial()
    {
        InputHandler.ToggleActionMap(InputHandler.Dialog);
        DialogPanel.JsonFileF = JsonToUse;
        DialogPanel.TextSoundF = TextSoundsToUse;
        DialogPanel.PitchMinF = PitchMin;
        DialogPanel.PitchMaxF = PitchMax;
        DialogPanel.gameObject.SetActive(true);
        StartCoroutine(DialogPanel.Dialog());
    }

    public IEnumerator StartDialAndWaitUntilEnd()
    {
        GiveDial();
        yield return new WaitUntil(() => DialogPanel.IsEndedF);
        DialogPanel.IsEndedF = false;
        InputHandler.ToggleActionMap(InputHandler.Dialog);
        yield return true;
    }
}
