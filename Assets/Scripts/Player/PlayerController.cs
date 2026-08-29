using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(PlayerMotor))]
public class PlayerController : MonoBehaviour
{
    public PlayerInput playerInput { get; private set; }
    public PlayerMotor playerMovement { get; private set; }
    public Rigidbody ribody { get; private set; }
    public InteractionRequest CurrentInteraction { get; private set; }

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        playerMovement = GetComponent<PlayerMotor>();
        ribody = GetComponent<Rigidbody>();
    }
    public void SetInteraction(InteractionRequest request)
    {
        CurrentInteraction = request;
    }

    public void ClearInteraction()
    {
        CurrentInteraction = null;
    }

}
