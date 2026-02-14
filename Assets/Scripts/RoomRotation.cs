using UnityEngine;

public class RoomRotation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    private void Update() => transform.Rotate(Vector3.up * (Time.deltaTime * 10));
}
