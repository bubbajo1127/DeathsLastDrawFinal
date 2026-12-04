using UnityEngine;
using UnityEngine.EventSystems;

public class HubPlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputManager inputManager;
    [SerializeField] private PlayerMovement playerMovement;

    private HubInteractable currentInteractable;

    private void LateUpdate()
    {
        if (Time.timeScale <= 0f)
            return;

        if (inputManager.IsGameplayInputLocked)
        {
            CancelInteraction();
            return;
        }

        if (inputManager.StopMovementPressed)
        {
            CancelInteraction();
            playerMovement.StopMovement();
            return;
        }

        if (inputManager.RightClickPressed)
        {
            if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject())
                HandleRightClick();
        }

        HandleInteraction();
    }

    // INPUT

    private void HandleRightClick()
    {
        if (!inputManager.HasMouseHit)
            return;

        HubInteractable interactable =
            inputManager.MouseHit.collider.GetComponentInParent<HubInteractable>();

        if (interactable != null)
        {
            SetInteractionTarget(interactable);
            return;
        }

        CancelInteraction();

        playerMovement.MoveToPosition(inputManager.MouseWorldPosition, true);
    }

    // INTERACTION

    private void SetInteractionTarget(HubInteractable interactable)
    {
        CancelInteraction();

        if (!interactable.CanInteract)
        {
            playerMovement.StopMovement();
            return;
        }

        currentInteractable = interactable;

        playerMovement.MoveToTarget(
            currentInteractable.InteractionPoint,
            currentInteractable.InteractionRange
        );
    }

    private void HandleInteraction()
    {
        if (currentInteractable == null)
            return;

        if (!currentInteractable.CanInteract)
        {
            CancelInteraction();
            playerMovement.StopMovement();
            return;
        }

        if (playerMovement.IsTargetInRange(currentInteractable.InteractionPoint, currentInteractable.InteractionRange))
        {
            Interact();
        }
    }

    private void Interact()
    {
        playerMovement.StopMovement();

        HubInteractable selectedInteractable = currentInteractable;

        currentInteractable = null;

        selectedInteractable.Interact();
    }

    public void CancelInteraction()
    {
        currentInteractable = null;
    }
}