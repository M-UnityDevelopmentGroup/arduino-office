using System.Collections;
using Game.Input;
using Unity.Burst;
using UnityEngine;

[BurstCompile]
public class DialGiver : MonoBehaviour
{
    [SerializeField]
    private GameObject DialogPanel;

    [SerializeField]
    private TextAsset JsonToUse;

    [SerializeField]
    private AudioClip[] TextSoundsToUse;

    private void Start()
    {
        //DialogPanel = //GameObject.Find("Systems").GetComponent<GameObjectFinder>().FoundDisabledObjectsF[0];
    }

    public void GiveDial()
    {
        InputHandler.ToggleActionMap(InputHandler.Dialog);
        DialogPanel.GetComponent<Dial>().JsonFileF = JsonToUse;
        DialogPanel.GetComponent<Dial>().TextSoundF = TextSoundsToUse;
        DialogPanel.SetActive(true);
        StartCoroutine(DialogPanel.GetComponent<Dial>().Dialog());
    }

    public IEnumerator StartDialAndWaitUntilEnd()
    {
        GiveDial();
        yield return new WaitUntil(() => DialogPanel.GetComponent<Dial>().IsEndedF);
        DialogPanel.GetComponent<Dial>().IsEndedF = false;
        InputHandler.ToggleActionMap(InputHandler.Dialog);
        yield return true;
    }
}
