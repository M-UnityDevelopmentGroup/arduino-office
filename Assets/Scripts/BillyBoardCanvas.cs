using UnityEngine; using Unity.Burst; 
[BurstCompile] public class BillyBoardCanvas : MonoBehaviour
{
	private Transform camTransform;
	private Quaternion originalRotation;
    private void Awake() 
    {
        camTransform = Camera.main.transform;
        originalRotation = transform.localRotation;
    }
    private void Update() => transform.rotation = camTransform.rotation * originalRotation;   
}