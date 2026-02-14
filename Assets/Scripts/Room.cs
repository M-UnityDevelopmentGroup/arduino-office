using DG.Tweening;
using UnityEngine;

public class Room : MonoBehaviour, ITextPackClient
{
    [SerializeField]
    private string RoomID;

    [SerializeField]
    private float Duration;
    public string FRoomID => RoomID;

    [SerializeField]
    private GameObject Walls1;

    [SerializeField]
    private GameObject Walls2;
    private bool Direction;
    private int DirectionAngle;

    [SerializeField]
    private float MoveIn = 0;

    [SerializeField]
    private float MoveOut = -4;

    public string[] GetKeys() => new string[] { RoomID };

    public void TextPackUpdate() { }

    public void ToogleRotateRoom()
    {
        Direction = !Direction;
        RotateRoom(Direction);
    }

    public void RotateRoom(bool direction)
    {
        DirectionAngle = !direction ? 0 : 180;
        Walls1.transform.DOLocalMoveZ(!direction ? MoveIn : MoveOut, Duration);
        Walls2.transform.DOLocalMoveZ(direction ? MoveIn : MoveOut, Duration);
        transform.DOLocalRotate(Vector3.up * DirectionAngle, Duration);
    }
}
