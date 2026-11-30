using UnityEngine;
using UnityEngine.SceneManagement;

public class HubRunLauncher : MonoBehaviour
{
    [Header("Scene Management")]
    [SerializeField] private string dungeonSceneName = "Dungeon";

    private bool isStartingRun;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    public void EnterDungeon()
    {
        if (isStartingRun)
            return;

        if (!Application.CanStreamedLevelBeLoaded(dungeonSceneName))
        {
            Debug.LogError($"Cannot load dungeon scene: {dungeonSceneName}");
            return;
        }

        isStartingRun = true;

        SceneManager.LoadScene(dungeonSceneName, LoadSceneMode.Single);
    }
}