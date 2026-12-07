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

    [SerializeField]
    private bool EnableInteractOnEnd = true;
    private DialGiver DialGiver;
    private Collider NPCCollider;
    private RoomsController Room;
    private ItemInteract Interact;

    private void Start()
    {
        DialGiver = GetComponent<DialGiver>();
        NPCCollider = GetComponent<Collider>();
        Room = FindAnyObjectByType<RoomsController>();
        Interact = FindAnyObjectByType<ItemInteract>();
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

    public void ManualInteractWithItem(bool EnableInteract = true)
    {
        EnableInteractOnEnd = EnableInteract;
        StartCoroutine(Dialog(EnableInteractOnEnd && EnableInteract));
    }

    public IEnumerator Dialog(bool EnableInteract = true)
    {
        Interact.gameObject.SetActive(false);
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
        if (OnDialogEnd != null)
            OnDialogEnd.Invoke();
        Interact.gameObject.SetActive(EnableInteract);
    }
}
