using System;
using UnityEngine;
using DG.Tweening;

public class FadeInCanvas : MonoBehaviour
{
    [SerializeField] private bool isFadeOnAwake;
    [SerializeField] private float delay;
    private CanvasGroup _canvasGroup;
    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        AwakeFade();
    }

    private void OnEnable() => AwakeFade();

    private void AwakeFade()
    {
        if (isFadeOnAwake)
        {
            _canvasGroup.alpha = 0;
            Invoke(nameof(UnFade), delay);
        }
    }

    public void Fade() => _canvasGroup.DOFade(0,0.5f).SetEase(Ease.InOutCubic);
    public void UnFade() => _canvasGroup.DOFade(1,0.5f).SetEase(Ease.InOutCubic);
}
