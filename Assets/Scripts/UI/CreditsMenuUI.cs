using UnityEngine;
using UnityEngine.UI;

public class CreditsMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private ScrollRect creditsScrollRect;

    public void Open()
    {
        creditsPanel.SetActive(true);

        Canvas.ForceUpdateCanvases();
        creditsScrollRect.verticalNormalizedPosition = 1f;
    }

    public void Close()
    {
        creditsPanel.SetActive(false);
    }
}