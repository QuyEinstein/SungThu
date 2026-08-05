using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header(" Interaction")]
    [SerializeField] private LayerMask interactLayer;
    [SerializeField] private float maxDistance = 3f;


    private PlayerController playerController;
    private Camera mainCamera;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerController.playerInput.ClickPressed) return;
        TryInteract();
    }

    private void TryInteract()
    {

        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (!Physics.Raycast(ray, out RaycastHit hit, 100f, interactLayer))
            return;

        IInteractable interactable = hit.collider.GetComponent<IInteractable>();

        if (interactable == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            hit.collider.transform.position);

        if (distance > maxDistance)
            return;

        InteractionManager.Instance.Execute(playerController, interactable);
    }
}
