using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Scene Management")]
    [SerializeField] private string hubSceneName = "Hub";

    private bool isLoading;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    public void Play()
    {
        if (isLoading)
            return;

        if (!Application.CanStreamedLevelBeLoaded(hubSceneName))
        {
            Debug.LogError($"Cannot load hub scene: {hubSceneName}");
            return;
        }

        isLoading = true;

        SceneManager.LoadScene(hubSceneName, LoadSceneMode.Single);
    }

    public void Quit()
    {
        Debug.Log("Quitting Death's Last Draw.");

        Application.Quit();
    }

    public void ResetSave()
    {
        bool success = GoldManager.Instance != null
            ? GoldManager.Instance.TryResetProgression()
            : SaveSystem.TryResetSave();

        if (success)
            Debug.Log("Save successfully reset.");
        else
            Debug.LogError("Failed to reset save.");
    }
}