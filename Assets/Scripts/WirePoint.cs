using UnityEngine;
using UnityEngine.UI;

public class WirePoint : MonoBehaviour
{
    [SerializeField] private GameObject wirePrefab;
    [SerializeField] private Transform wireParent;
    [SerializeField] private Transform secondWireParent;
    private Wire wire;

    private void Start()
    {
        foreach (Button point in transform.GetComponentsInChildren<Button>())
        {
            point.onClick.AddListener(() => CreateWire(point.transform));
        }
    }
    public void CreateWire(Transform point)
    {
        if (wireParent.GetComponentInChildren<Wire>() != null)
        {
            wireParent.GetComponentInChildren<Wire>().Enable(false);
            wireParent.GetComponentInChildren<Wire>().transform.SetParent(secondWireParent);
            return;
        }
        wire = Instantiate(wirePrefab, wireParent).GetComponent<Wire>();
        wire.firstPoint = point;
        wire.transform.position = Vector3.forward;
        wire.Init();
        wire.Enable(true);
    }
}
