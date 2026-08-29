using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private PlayerInputActions playerInputActions;
    public Vector2 MovementInput { get; private set; }
    public Vector2 MousePosition { get; private set; }
    public bool RunPressed { get; private set; }
    public bool ClickPressed { get; private set; }
    private void Awake()
    {
        playerInputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        playerInputActions.Enable();

        playerInputActions.Player.Move.performed += OnMove;
        playerInputActions.Player.Move.canceled += OnMove;

        playerInputActions.Player.Point.performed += OnPoint;

        playerInputActions.Player.Run.performed += OnRun;
        playerInputActions.Player.Run.canceled += OnRun;

        playerInputActions.Player.Click.performed += OnClick;
        playerInputActions.Player.Click.canceled += OnClick;

    }

    private void OnDisable()
    {
        playerInputActions.Player.Move.performed -= OnMove;
        playerInputActions.Player.Move.canceled -= OnMove;

        playerInputActions.Player.Point.performed -= OnPoint;

        playerInputActions.Player.Run.performed -= OnRun;
        playerInputActions.Player.Run.canceled -= OnRun;

        playerInputActions.Player.Click.performed -= OnClick;
        playerInputActions.Player.Click.canceled -= OnClick;

        playerInputActions.Disable();
    }

    private void OnClick(InputAction.CallbackContext context)
    {
        ClickPressed = context.ReadValueAsButton();
    }

    private void OnRun(InputAction.CallbackContext context)
    {
        RunPressed = context.ReadValueAsButton();
    }

    private void OnPoint(InputAction.CallbackContext context)
    {
        MousePosition = context.ReadValue<Vector2>();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        MovementInput = context.ReadValue<Vector2>();
    }
}
