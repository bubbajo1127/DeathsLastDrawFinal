using System;
using System.Collections;
using UnityEngine;

public class RoomTransitionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private PlayerAnimator playerAnimator;

    [Header("Transition Settings")]
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.4f;
    [SerializeField, Min(0f)] private float blackScreenDuration = 0.2f;
    [SerializeField, Min(0f)] private float fadeInDuration = 0.4f;

    private float previousTimeScale;
    private bool previousInputLock;

    public bool IsTransitioning { get; private set; }

    public bool IsPlayerInForcedMovement => playerMovement != null && (playerMovement.IsDashing || playerMovement.IsKnockedBack);

    private void Awake()
    {
        if (fadeCanvasGroup == null)
            return;

        fadeCanvasGroup.alpha = 0f;
        fadeCanvasGroup.interactable = false;
        fadeCanvasGroup.blocksRaycasts = false;
    }

    public bool TryBegin(
        Func<bool> loadRoom,
        Action<bool> onFinished,
        bool startBlack = false)
    {
        if (IsTransitioning || !isActiveAndEnabled)
            return false;

        if (loadRoom == null || onFinished == null)
            return false;

        if (fadeCanvasGroup == null || inputManager == null ||
            playerMovement == null || playerAttack == null)
        {
            Debug.LogError("RoomTransitionManager is missing references.");
            return false;
        }

        if (IsPlayerInForcedMovement)
            return false;

        IsTransitioning = true;

        previousTimeScale = Time.timeScale;
        previousInputLock = inputManager.IsGameplayInputLocked;

        inputManager.SetGameplayInputLocked(true);

        playerAttack.CancelAttack();
        playerMovement.StopMovement();

        playerAnimator.ResetToIdle();

        Time.timeScale = 0f;

        fadeCanvasGroup.blocksRaycasts = true;

        StartCoroutine(TransitionRoutine(loadRoom, onFinished, startBlack));

        return true;
    }

    private IEnumerator TransitionRoutine(Func<bool> loadRoom, Action<bool> onFinished, bool startBlack)
    {
        if (startBlack)
            fadeCanvasGroup.alpha = 1f;
        else
            yield return FadeTo(1f, fadeOutDuration);

        // Ensure the screen is black before replacing the room.
        yield return null;

        bool success = false;

        try
        {
            success = loadRoom.Invoke();

            if (success)
                playerAnimator.ResetToIdle();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }

        // Allow deferred destruction and room initialization.
        yield return null;

        if (blackScreenDuration > 0f)
            yield return new WaitForSecondsRealtime(blackScreenDuration);

        yield return FadeTo(0f, fadeInDuration);

        RestoreGameplay();

        onFinished.Invoke(success);
    }

    private IEnumerator FadeTo(float targetAlpha, float duration)
    {
        float startAlpha = fadeCanvasGroup.alpha;

        if (duration <= 0f)
        {
            fadeCanvasGroup.alpha = targetAlpha;
            yield break;
        }

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsedTime / duration);

            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);

            yield return null;
        }

        fadeCanvasGroup.alpha = targetAlpha;
    }

    private void RestoreGameplay()
    {
        Time.timeScale = previousTimeScale;

        if (inputManager != null)
            inputManager.SetGameplayInputLocked(previousInputLock);

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.blocksRaycasts = false;
        }

        IsTransitioning = false;
    }

    private void OnDisable()
    {
        if (!IsTransitioning)
            return;

        StopAllCoroutines();

        RestoreGameplay();
    }
}