using UnityEngine;

// cơ sở
public abstract class InteractableBase : MonoBehaviour, IInteractable
{
    public abstract void Interact(PlayerController player);
}
