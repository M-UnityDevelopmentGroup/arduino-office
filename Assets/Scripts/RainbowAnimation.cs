using DG.Tweening;
using UnityEngine;

public class RainbowAnimation : MonoBehaviour
{
    [SerializeField]
    private float Amplitude = 0.1f;

    [SerializeField]
    private float Speed = 2f;

    [SerializeField]
    private Ease CloseEase = Ease.InOutCubic;

    [SerializeField]
    private float CloseDuration = 3f;

    private float pos;
    private float elptim;
    private Vector3 poscng;
    private bool run = true;

    private void Awake() => pos = transform.localPosition.y;

    private void FixedUpdate()
    {
        if (run)
            Animate();
    }

    private void Animate()
    {
        poscng.Set(
            transform.localPosition.x,
            Amplitude * Mathf.Sin(Speed * elptim) + pos,
            transform.localPosition.z
        );
        transform.localPosition = poscng;
        elptim += Time.deltaTime;
    }

    public void Remove()
    {
        run = false;
        transform
            .DOMoveY(-5, CloseDuration)
            .SetEase(CloseEase)
            .OnComplete(() => Destroy(gameObject));
    }
}
