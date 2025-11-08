using Game.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D;
public class wire : MonoBehaviour
{
    private Spline _spriteShape;
    private SpriteShapeController _spriteShapeController;
    private SpriteShapeRenderer _spriteShapeRenderer;
    private Vector3 _mousePosition;
    public bool _isDragging;
    [SerializeField] private Camera _currentCamera;
    [SerializeField] private int scale;
    [SerializeField] private float near;
    public Transform _firstPoint;
    Plane plane = new Plane(Vector3.forward, Vector3.zero);
    private void Awake()
    {
        _spriteShapeController = GetComponent<SpriteShapeController>();
        _spriteShapeRenderer = GetComponent<SpriteShapeRenderer>();
        _spriteShape = _spriteShapeController.spline;
        _currentCamera  = Camera.main;
        _spriteShape.SetHeight(0,10);
        _spriteShape.SetHeight(1,10);
        
    }
    public void Init()
    {
        _spriteShape.SetPosition(0,_firstPoint.position*108);
        _spriteShape.SetPosition(1,new Vector2(_firstPoint.position.x,_firstPoint.position.y+1f)*108);
        _spriteShapeController.RefreshSpriteShape();
        _spriteShapeRenderer.color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);
        _spriteShapeRenderer.enabled = true;
    }
    public void Enable(bool enable)
    {
        _isDragging = enable;
    }
    private void Update()
    {
        if (_isDragging)
            Wire();
    }
    private void Wire()
    {
        _mousePosition = Mouse.current.position.ReadValue();
        _mousePosition.z = near;
        _mousePosition = _currentCamera.ScreenToWorldPoint(_mousePosition);
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            _spriteShape.InsertPointAt(_spriteShape.GetPointCount(), _mousePosition*108);
            _spriteShape.SetHeight(_spriteShape.GetPointCount()-1,10);
            _spriteShape.SetTangentMode(_spriteShape.GetPointCount()-1, ShapeTangentMode.Continuous);
        }
        _spriteShape.SetPosition(_spriteShape.GetPointCount()-1, _mousePosition*108);
        _spriteShapeController.RefreshSpriteShape();
    }
}
