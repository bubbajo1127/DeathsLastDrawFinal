using TMPro;
using UnityEngine;

public class GoldUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private GameObject goldDisplay;

    [Header("Settings")]
    [SerializeField] private bool displayRunGold = true;
    [SerializeField] private bool autoHide = true;
    [SerializeField, Min(0f)] private float displayDuration = 3f;

    private GoldManager goldManager;

    private int previousGold;
    private float displayTimer;
    private bool pauseMenuOpen;

    private void OnEnable()
    {
        BindGoldManager();
        RefreshVisibility();
    }

    private void Start()
    {
        BindGoldManager();

        if (goldManager == null)
            Debug.LogError("GoldUI cannot find GoldManager.", this);
    }

    private void OnDisable()
    {
        if (goldManager != null)
            goldManager.OnGoldChanged -= UpdateGoldDisplay;

        goldManager = null;
        displayTimer = 0f;
    }

    private void Update()
    {
        if (!autoHide || pauseMenuOpen || displayTimer <= 0f)
            return;

        displayTimer = Mathf.Max(0f, displayTimer - Time.deltaTime);

        if (displayTimer <= 0f)
            RefreshVisibility();
    }

    private void BindGoldManager()
    {
        if (goldManager != null)
            return;

        goldManager = GoldManager.Instance;

        if (goldManager == null)
            return;

        previousGold = displayRunGold ? goldManager.RunGoldEarned : goldManager.TotalGold;

        goldManager.OnGoldChanged += UpdateGoldDisplay;

        UpdateGoldDisplay(goldManager.TotalGold, goldManager.RunGoldEarned);
    }

    private void UpdateGoldDisplay(int totalGold, int runGoldEarned)
    {
        int displayedGold = displayRunGold ? runGoldEarned : totalGold;

        if (goldText != null)
            goldText.text = displayedGold.ToString("N0");

        if (displayedGold > previousGold)
        {
            displayTimer = displayDuration;
        }
        else if (displayedGold < previousGold)
        {
            displayTimer = 0f;
        }

        previousGold = displayedGold;

        RefreshVisibility();
    }

    private void RefreshVisibility()
    {
        if (goldDisplay == null)
            return;

        bool shouldDisplay = !autoHide || pauseMenuOpen || displayTimer > 0f;

        goldDisplay.SetActive(shouldDisplay);
    }

    public void SetPauseMenuOpen(bool isOpen)
    {
        pauseMenuOpen = isOpen;

        RefreshVisibility();
    }
}