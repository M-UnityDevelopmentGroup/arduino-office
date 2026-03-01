using UnityEngine;
using UnityEngine.InputSystem;

public class ItemInteract : MonoBehaviour
{
    [SerializeField]
    private LayerMask ItemsLayer;

    [SerializeField]
    private Camera CameraForInteract;

    private RaycastHit hit;
    private Vector3 MousePosition;
    private IItem currentItem;

    private void Update()
    {
        MousePosition = CameraForInteract.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Debug.DrawRay(
            MousePosition,
            transform.TransformDirection(Vector3.forward),
            Color.green,
            10000
        );
        if (
            Physics.Raycast(
                MousePosition,
                transform.TransformDirection(Vector3.forward),
                out hit,
                Mathf.Infinity
            ) && hit.collider.TryGetComponent(out IItem It)
        )
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                It.InteractWithItem();
                It.BreakUpWithItem();
            }
            else if (It != currentItem)
            {
                if (currentItem != null)
                    currentItem.BreakUpWithItem();
                currentItem = It;
                print("Encounter");
                It.EncounterWithItem();
            }
        }
        else if (currentItem != null)
        {
            currentItem.BreakUpWithItem();
            currentItem = null;
        }
    }
}
