using UnityEngine;

public class KeyboardInputDirection : IInputDirection
{
    private const string HorizontalAxis = "Horizontal";
    private const string VerticalAxis = "Vertical";

    private float _horizontalInputAxis;
    private float _verticalInputAxis;

    public Vector3 Direction => new Vector3(_horizontalInputAxis, 0, _verticalInputAxis);

    public void Update()
    {
        _horizontalInputAxis = Input.GetAxisRaw(HorizontalAxis);
        _verticalInputAxis = Input.GetAxisRaw(VerticalAxis);
    }
}
