using UnityEngine;
using UnityEngine.U2D;

public class WireDirector : MonoBehaviour
{
    [SerializeField] private int wireWidth = 10;
    private void Awake()
    {
        foreach (SpriteShapeController wire in transform.GetComponentsInChildren<SpriteShapeController>())
        {
            for (int i = 0; i < wire.spline.GetPointCount()-1; i++)
            {
                wire.spline.SetHeight(i, wireWidth);
            }
            wire.spline.SetHeight(wire.spline.GetPointCount()-1, wireWidth);
        }
    }
}
