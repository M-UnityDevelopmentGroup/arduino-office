using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CameraBootStrap : MonoBehaviour
{
    private void Start()
    {
        transform.position = Vector3.zero;
        transform.eulerAngles = Vector3.zero;
        GetComponent<UniversalAdditionalCameraData>().renderType = CameraRenderType.Overlay;
        Camera
            .main.GetComponent<UniversalAdditionalCameraData>()
            .cameraStack.Add(gameObject.GetComponent<Camera>());
    }
}
