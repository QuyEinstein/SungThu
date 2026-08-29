using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance { get; private set; }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Execute(PlayerController playerController, IInteractable interactable)
    {
        interactable.Interact(playerController);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
