using DG.Tweening;
using TMPro;
using UnityEngine;

public class ScaleFade : MonoBehaviour
{
    [SerializeField] private bool isFadeOnAwake;
    [SerializeField] private float delay;
    private Transform _transform;
    private Vector3 _currentScale;
    private void Awake()
    {
        _transform = transform;
        _currentScale = _transform.localScale;
        AwakeFade();
    }
    private void OnEnable() => AwakeFade();
    private void AwakeFade()
    {
        if (isFadeOnAwake)
        {
            _transform.localScale = Vector3.zero;
            Invoke(nameof(UnFade), delay);
        }
    }
    public void Fade() => _transform.DOScale(0,0.5f).SetEase(Ease.InOutCubic);
    public void UnFade() => _transform.DOScale(_currentScale,0.5f).SetEase(Ease.InOutCubic);
}
