using System.Collections;
using Game.Input;
using Unity.Burst;
using UnityEngine;
using UnityEngine.Events;

[BurstCompile]
public class NPCDirector : MonoBehaviour, IItem
{
    [SerializeField]
    private GameObject Camera;

    [SerializeField]
    private ProximityPromptDirector ProximityPrompt;

    [SerializeField]
    private UnityEvent OnDialogEnd;

    [SerializeField]
    private bool TriggerOnClick = true;
    private DialGiver DialGiver;
    private Collider NPCCollider;
    private RoomsController Room;
    private ItemInteract Interact;

    private void Start()
    {
        DialGiver = GetComponent<DialGiver>();
        NPCCollider = GetComponent<Collider>();
        Room = FindFirstObjectByType<RoomsController>();
        Interact = FindFirstObjectByType<ItemInteract>();
    }

    public void ClearEvent()
    {
        OnDialogEnd.RemoveAllListeners();
        OnDialogEnd = null;
    }

    public void InteractWithItem()
    {
        if (TriggerOnClick)
            StartCoroutine(Dialog());
    }

    public void EncounterWithItem()
    {
        if (ProximityPrompt != null)
            ProximityPrompt.Enable();
    }

    public void BreakUpWithItem()
    {
        if (ProximityPrompt != null)
            ProximityPrompt.Disable();
    }

    public void ManualInteractWithItem() => StartCoroutine(Dialog());

    public IEnumerator Dialog()
    {
        Interact.enabled = false;
        Room.SetRoomRotation(false);
        Camera.SetActive(true);
        if (NPCCollider != null)
            NPCCollider.enabled = false;
        InputHandler.ToggleActionMap(InputHandler.Dialog);
        yield return new WaitForSeconds(1);
        yield return StartCoroutine(DialGiver.StartDialAndWaitUntilEnd());
        Camera.SetActive(false);
        if (NPCCollider != null)
            NPCCollider.enabled = true;
        InputHandler.ToggleActionMap(InputHandler.Player);
        OnDialogEnd.Invoke();
        Interact.enabled = true;
    }
}
