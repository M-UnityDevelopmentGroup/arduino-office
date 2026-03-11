using DG.Tweening;
using Unity.Burst;
using UnityEngine;

[BurstCompile]
public class ProximityPromptDirector : MonoBehaviour
{
    private RectTransform ProximityPanel;

    [SerializeField]
    private float AnimationDuration = 1;

    private Canvas Canvas;
    private bool IsRunning = false;
    public bool IsRunningF
    {
        get => IsRunning;
    }

    private void Awake()
    {
        ProximityPanel = transform.GetChild(0).gameObject.GetComponent<RectTransform>();
        Canvas = GetComponent<Canvas>();
    }

    public void Enable()
    {
        if (IsRunning)
            return;
        IsRunning = true;
        ProximityPanel
            .DOScale(1, AnimationDuration)
            .OnComplete(() =>
            {
                IsRunning = false;
            })
            .SetEase(Ease.InOutCubic);
    }

    public void Disable()
    {
        ProximityPanel.DOScale(0, AnimationDuration).SetEase(Ease.InOutCubic);
        IsRunning = false;
    }
}
