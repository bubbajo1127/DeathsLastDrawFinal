using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenuUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private SettingsMenuUI settingsMenu;

    [Header("Optional Gameplay References")]
    [SerializeField] private RunManager runManager;
    [SerializeField] private SoulBrandShopUI soulBrandShop;
    [SerializeField] private GoldUI goldUI;

    [Header("Scene Management")]
    [SerializeField] private string hubSceneName = "Hub";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private InputManager inputManager;

    private float previousTimeScale;
    private bool previousInputLock;
    private bool isLeaving;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        pausePanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (runManager != null)
            runManager.OnStateChanged += HandleRunStateChanged;
    }

    private void OnDisable()
    {
        if (runManager != null)
            runManager.OnStateChanged -= HandleRunStateChanged;
    }

    private void Update()
    {
        if (isLeaving || Keyboard.current == null)
            return;

        if (!Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (IsPaused)
        {
            if (settingsMenu != null && settingsMenu.IsOpen)
                settingsMenu.Close();
            else
                Resume();

            return;
        }

        Pause();
    }

    // PAUSE AND RESUME

    public void Pause()
    {
        if (IsPaused || !CanPause())
            return;

        inputManager = InputManager.Instance;

        previousTimeScale = Time.timeScale;
        previousInputLock = inputManager != null && inputManager.IsGameplayInputLocked;

        IsPaused = true;

        if (inputManager != null)
            inputManager.SetGameplayInputLocked(true);

        Time.timeScale = 0f;

        if (goldUI != null)
            goldUI.SetPauseMenuOpen(true);

        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (!IsPaused || isLeaving)
            return;

        if (settingsMenu != null && settingsMenu.IsOpen)
            settingsMenu.Close();

        IsPaused = false;

        pausePanel.SetActive(false);

        Time.timeScale = previousTimeScale;

        if (inputManager != null)
            inputManager.SetGameplayInputLocked(previousInputLock);

        if (goldUI != null)
            goldUI.SetPauseMenuOpen(false);
    }

    private bool CanPause()
    {
        if (isLeaving || Time.timeScale <= 0f)
            return false;

        if (InputManager.Instance != null &&
            InputManager.Instance.IsGameplayInputLocked)
            return false;

        if (soulBrandShop != null && soulBrandShop.IsOpen)
            return false;

        return IsValidRunState();
    }

    private bool IsValidRunState()
    {
        if (runManager == null)
            return true;

        return runManager.State == RunState.InRoom ||
               runManager.State == RunState.RoomCleared;
    }

    private void HandleRunStateChanged(RunState state)
    {
        if (IsPaused && !IsValidRunState())
            Resume();
    }

    // SETTINGS

    public void OpenSettings()
    {
        if (IsPaused && settingsMenu != null)
            settingsMenu.Open();
    }

    // SCENE NAVIGATION

    public void ReturnToHub()
    {
        if (runManager == null)
            return;

        LoadScene(hubSceneName);
    }

    public void QuitToMainMenu()
    {
        LoadScene(mainMenuSceneName);
    }

    private void LoadScene(string sceneName)
    {
        if (!IsPaused || isLeaving)
            return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Cannot load scene: {sceneName}");
            return;
        }

        isLeaving = true;

        if (settingsMenu != null && settingsMenu.IsOpen)
            settingsMenu.Close();

        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }
}