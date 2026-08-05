using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerController))]
public class PlayerMotor : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 7f;
    [SerializeField] private float rotationSpeed = 10f;

    private PlayerController playerController;
    private PlayerInput input;
    private Rigidbody rb;
    private bool canMove = true;
    private Vector3 direction;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        rb = playerController.ribody;
        input = playerController.playerInput;
    }

    private void FixedUpdate()
    {
        if (!canMove) return;
        Move();
        Rotate();
    }
    private void Move()
    {
        Vector2 movement = input.MovementInput;

        float speed = playerController.playerInput.RunPressed ? runSpeed : walkSpeed;

        direction = new Vector3(movement.x, 0f, movement.y).normalized;
        Vector3 targetPosition = rb.position + direction * speed * Time.fixedDeltaTime;

        rb.MovePosition(targetPosition);
    }

    private void Rotate()
    {
        if (direction.sqrMagnitude < 0.0001f) return;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));

    }

    public void EnableMovement()
    {
        canMove = true;
    }

    public void DisableMovement()
    {
        canMove = false;
        direction = Vector3.zero;
        rb.linearVelocity = Vector3.zero;
    }
    public void SetWalkSpeed(float newWalkSpeed)
    {
        walkSpeed = newWalkSpeed;
    }
    public void SetRunSpeed(float newRunSpeed)
    {
        runSpeed = newRunSpeed;
    }

}
