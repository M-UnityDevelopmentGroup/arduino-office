using UnityEngine;
using UnityEngine.UI;

public class WirePoint : MonoBehaviour
{
    [SerializeField] private GameObject wirePrefab;
    [SerializeField] private Transform wireParent;
    [SerializeField] private Transform secondWireParent;
    private wire wire;

    private void Start()
    {
        foreach (Button point in transform.GetComponentsInChildren<Button>())
        {
            point.onClick.AddListener(() => CreateWire(point.transform));
        }
    }
    public void CreateWire(Transform point)
    {
        print(wireParent.GetComponentInChildren<wire>());
        if (wireParent.GetComponentInChildren<wire>() != null)
        {
            wireParent.GetComponentInChildren<wire>().Enable(false);
            wireParent.GetComponentInChildren<wire>().transform.parent = secondWireParent;
            return;
        }

        wire = Instantiate(wirePrefab,wireParent).GetComponent<wire>();
        wire._firstPoint = point;
        //wire.transform.position = Vector3.forward;
        wire.Init();
        wire.Enable(true);
    }
}
