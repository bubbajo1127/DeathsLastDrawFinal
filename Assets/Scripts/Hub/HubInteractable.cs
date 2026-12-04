using UnityEngine;
using UnityEngine.Events;

public class HubInteractable : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Transform interactionPoint;
    [SerializeField, Min(0.3f)] private float interactionRange = 1.5f;

    [Header("Events")]
    [SerializeField] private UnityEvent onInteract = new UnityEvent();

    public Transform InteractionPoint => interactionPoint;
    public float InteractionRange => interactionRange;

    public bool CanInteract => isActiveAndEnabled && interactionPoint != null;

    public void Interact()
    {
        if (!CanInteract)
            return;

        onInteract.Invoke();
    }
}