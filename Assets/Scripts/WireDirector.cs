using DG.Tweening;
using UnityEngine;
using UnityEngine.U2D;

public class WireDirector : MonoBehaviour
{
    [SerializeField]
    private int wireWidth = 10;
    private float _tempValue;
    private SpriteShapeController[] wires;

    private void Awake()
    {
        wires = transform.GetComponentsInChildren<SpriteShapeController>();
        foreach (SpriteShapeController wire in wires)
        {
            for (int i = 0; i < wire.spline.GetPointCount(); i++)
                wire.spline.SetHeight(i, 0);
        }
        DOTween
            .To(() => _tempValue, x => _tempValue = x, wireWidth, 1)
            .OnUpdate(() =>
            {
                foreach (SpriteShapeController wire in wires)
                {
                    for (int i = 0; i < wire.spline.GetPointCount(); i++)
                        wire.spline.SetHeight(i, _tempValue);
                }
            })
            .SetDelay(0.5f);
    }
}
