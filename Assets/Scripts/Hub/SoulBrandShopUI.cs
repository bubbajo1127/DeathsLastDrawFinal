using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SoulBrandShopUI : MonoBehaviour
{
    [Header("Soul Brands")]
    [SerializeField] private SoulBrandCatalog soulBrandCatalog;
    [SerializeField] private SoulBrandCardUI cardPrefab;

    [Header("UI References")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Transform cardContainer;
    [SerializeField] private TMP_Text shopGoldText;
    [SerializeField] private TMP_Text hubGoldText;
    [SerializeField] private TMP_Text statusText;

    [Header("Optional Hub Player")]
    [SerializeField] private PlayerMovement hubPlayerMovement;

    private readonly List<SoulBrandCardUI> activeCards = new List<SoulBrandCardUI>();

    private GoldManager goldManager;
    private InputManager inputManager;

    private bool previousInputLock;
    private bool isOpen;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        shopPanel.SetActive(false);
    }

    private void Start()
    {
        goldManager = GoldManager.Instance;
        inputManager = InputManager.Instance;

        if (goldManager == null)
        {
            Debug.LogError("SoulBrandShopUI cannot find GoldManager.");
            return;
        }

        if (soulBrandCatalog == null)
        {
            Debug.LogError("SoulBrandShopUI is missing its catalog.");
            return;
        }

        goldManager.OnGoldChanged += HandleGoldChanged;

        GenerateCards();
        RefreshShop();
    }

    private void OnDestroy()
    {
        if (goldManager != null)
            goldManager.OnGoldChanged -= HandleGoldChanged;
    }

    // SHOP VISIBILITY

    public void Open()
    {
        if (isOpen || goldManager == null || soulBrandCatalog == null)
            return;

        isOpen = true;

        if (inputManager != null)
        {
            previousInputLock = inputManager.IsGameplayInputLocked;
            inputManager.SetGameplayInputLocked(true);
        }

        if (hubPlayerMovement != null)
            hubPlayerMovement.CancelAllMovement();

        SetStatus("");

        RefreshShop();

        shopPanel.SetActive(true);
    }

    public void Close()
    {
        if (!isOpen)
            return;

        isOpen = false;

        shopPanel.SetActive(false);

        if (inputManager != null)
            inputManager.SetGameplayInputLocked(previousInputLock);
    }

    // CARD GENERATION

    private void GenerateCards()
    {
        if (soulBrandCatalog.Brands == null)
            return;

        HashSet<string> generatedIds = new HashSet<string>();

        foreach (SoulBrandData brand in soulBrandCatalog.Brands)
        {
            if (brand == null || string.IsNullOrWhiteSpace(brand.BrandId))
                continue;

            if (!generatedIds.Add(brand.BrandId))
            {
                Debug.LogWarning($"Duplicate Soul Brand ID: {brand.BrandId}");
                continue;
            }

            SoulBrandCardUI card = Instantiate(cardPrefab, cardContainer);

            card.Setup(brand, PurchaseSoulBrand);

            activeCards.Add(card);
        }
    }

    // PURCHASING

    private void PurchaseSoulBrand(SoulBrandData brand)
    {
        if (!isOpen || goldManager == null || brand == null)
            return;

        if (goldManager.TryPurchaseSoulBrand(brand))
        {
            SetStatus($"{brand.BrandName} unlocked!");
            AudioManager.Play(SFX.Upgrade);
        }
        else
        {
            SetStatus("Unable to purchase Soul Brand.");

            AudioManager.Play(SFX.UIError);

            RefreshShop();
        }
    }

    // UI UPDATES

    private void HandleGoldChanged(int totalGold, int runGoldEarned)
    {
        RefreshShop();
    }

    private void RefreshShop()
    {
        if (goldManager == null)
            return;

        int totalGold = goldManager.TotalGold;

        shopGoldText.text = totalGold.ToString("N0");

        if (hubGoldText != null)
            hubGoldText.text = totalGold.ToString("N0");

        foreach (SoulBrandCardUI card in activeCards)
        {
            if (card != null)
                card.Refresh(totalGold);
        }
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}