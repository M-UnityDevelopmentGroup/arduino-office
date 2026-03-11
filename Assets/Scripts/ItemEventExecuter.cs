using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class ItemEventExecuter : MonoBehaviour, IItem
{
    [SerializeField]
    private DarkDirector Dark;

    [SerializeField]
    private GameObject Camera;

    [SerializeField]
    private string ProximityTag = "ProximityCamera";

    private GameObject ProximityCamera;

    [SerializeField]
    private ProximityPromptDirector ProximityPrompt;

    [SerializeField]
    private UnityEvent A;

    [SerializeField]
    private float EventDuration;

    [SerializeField]
    private float DelayBeforeEvent;

    [SerializeField]
    private bool DoAnimation = true;

    private BoxCollider Collider;
    private bool busy;

    private void Awake()
    {
        ProximityCamera = GameObject.FindWithTag(ProximityTag);
        Collider = GetComponent<BoxCollider>();
    }

    public void InteractWithItem()
    {
        StopAllCoroutines();
        if (!busy)
        {
            busy = true;
            Collider.enabled = false;
            StartCoroutine(
                DoAnimation ? nameof(EventExecutionWithAnimation) : nameof(EventExecution)
            );
        }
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

    private IEnumerator EventExecutionWithAnimation()
    {
        Camera.SetActive(true);
        yield return new WaitForSeconds(DelayBeforeEvent);
        Dark.Dark();
        yield return new WaitForSeconds(0.5f);
        ProximityCamera.SetActive(false);
        A.Invoke();
        yield return new WaitForSeconds(EventDuration);
        Camera.SetActive(false);
        yield return new WaitForSeconds(DelayBeforeEvent - 1);
        Dark.UnDark();
        Collider.enabled = true;
        busy = false;
        yield return new WaitForSeconds(0.5f);
        ProximityCamera.SetActive(true);
    }

    private IEnumerator EventExecution()
    {
        Camera.SetActive(true);
        A.Invoke();
        yield return 1;
        Collider.enabled = true;
        busy = false;
    }
}
