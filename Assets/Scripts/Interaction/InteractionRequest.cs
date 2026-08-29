using UnityEngine;

public class InteractionRequest
{
    public IInteractable Ttager { get; }
    public Transform TargetTransform { get; }

    public InteractionRequest(IInteractable ttager, Transform targetTransform)
    {
        Ttager = ttager;
        TargetTransform = targetTransform;
    }
}
