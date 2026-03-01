using UnityEngine;

public class RoomRotation : MonoBehaviour
{
    private void Update() => transform.Rotate(Vector3.up * (Time.deltaTime * 10));
}
