using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CharacterStats))]
public class CharacterMovement : MonoBehaviour
{
    private PlayerInputActions _inputActions;
    private Rigidbody2D _myRigidbody;
    private CharacterStats _myStats;
    private Vector2 _movementInput;

    private void Awake()
    {
        _myRigidbody = GetComponent<Rigidbody2D>();
        _myStats = GetComponent<CharacterStats>();

        _inputActions = new PlayerInputActions();

        _inputActions.Player.Move.performed += OnMove;
        _inputActions.Player.Move.canceled += OnMove;
    }
    private void OnEnable() => _inputActions.Player.Enable();
    private void OnDisable() => _inputActions.Player.Disable();

    private void OnDestroy()
    {
        _inputActions.Player.Move.performed -= OnMove;
        _inputActions.Player.Move.canceled -= OnMove;
        _inputActions.Dispose();
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        _movementInput = ctx.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        _myRigidbody.linearVelocity = _movementInput * _myStats.movementSpeed;
    }
}
