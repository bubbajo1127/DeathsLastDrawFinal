using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RunResultsUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RunManager runManager;

    [Header("UI")]
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text roomsCompletedText;
    [SerializeField] private TMP_Text goldEarnedText;
    [SerializeField] private Button returnToHubButton;

    [Header("Appearance")]
    [SerializeField] private Color victoryColor = new Color(1f, 0.8f, 0.3f);
    [SerializeField] private Color defeatColor = new Color(0.85f, 0.25f, 0.25f);

    private void Awake()
    {
        resultsPanel.SetActive(false);

        returnToHubButton.interactable = false;
    }

    private void OnEnable()
    {
        runManager.OnRunVictory += ShowVictory;
        runManager.OnRunDefeat += ShowDefeat;
    }

    private void OnDisable()
    {
        runManager.OnRunVictory -= ShowVictory;
        runManager.OnRunDefeat -= ShowDefeat;
    }

    private void ShowVictory()
    {
        ShowResults(true);
    }

    private void ShowDefeat()
    {
        ShowResults(false);
    }

    private void ShowResults(bool victory)
    {
        titleText.text = victory ? "Dungeon Cleansed" : "DEATH";
        titleText.color = victory ? victoryColor : defeatColor;

        roomsCompletedText.text = runManager.RoomsCompleted.ToString();
        goldEarnedText.text = GoldManager.Instance.RunGoldEarned.ToString("N0");

        returnToHubButton.interactable = true;
        resultsPanel.SetActive(true);
    }

    public void Hide()
    {
        resultsPanel.SetActive(false);
    }
}