using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoSingleton<InputManager>
{
    private InputSystem_Actions _inputSystem;


    private void Awake()
    {
        _inputSystem = new InputSystem_Actions();
        _inputSystem.UI.Enable();
    }


    public Vector2 GetMouseScreenPosition()
    {
        return _inputSystem.UI.Point.ReadValue<Vector2>();
    }

    public InputAction Click => _inputSystem.UI.Click;
    public InputAction RightClick => _inputSystem.UI.RightClick;

    public bool IsLeftMouseButtonDownThisFrame()
    {
        return _inputSystem.UI.Click.WasPerformedThisFrame();
    }

    public bool IsRightMouseButtonDownThisFrame()
    {
        return _inputSystem.UI.RightClick.WasPerformedThisFrame();
    }
}