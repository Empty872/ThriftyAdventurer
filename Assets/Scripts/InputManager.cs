using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoSingleton<InputManager>
{
    private InputSystem_Actions _inputSystem;


    protected override void Awake()
    {
        base.Awake();
        _inputSystem = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        _inputSystem.UI.Enable();
    }

    private void OnDisable()
    {
        _inputSystem.UI.Disable();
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