using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SoulBrandCardUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text purchaseButtonText;
    [SerializeField] private Button purchaseButton;

    [Header("Appearance")]
    [SerializeField] private Color purchaseColor = Color.white;
    [SerializeField] private Color unlockedColor = new Color(0.55f, 0.8f, 0.55f);

    private SoulBrandData brand;
    private Action<SoulBrandData> onPurchase;

    public void Setup(SoulBrandData data, Action<SoulBrandData> purchaseCallback)
    {
        brand = data;
        onPurchase = purchaseCallback;

        iconImage.sprite = brand.Icon;
        iconImage.enabled = brand.Icon != null;

        nameText.text = brand.BrandName;
        descriptionText.text = brand.Description;

        purchaseButton.onClick.RemoveListener(HandlePurchase);
        purchaseButton.onClick.AddListener(HandlePurchase);
    }

    public void Refresh(int totalGold)
    {
        if (brand == null)
            return;

        bool unlocked = SaveSystem.IsSoulBrandUnlocked(brand.BrandId);
        bool canAfford = totalGold >= brand.GoldCost;

        purchaseButton.interactable = !unlocked && canAfford;

        purchaseButtonText.text = unlocked ? "Unlocked" : $"{brand.GoldCost} - Purchase";
        purchaseButtonText.color = unlocked ? unlockedColor : purchaseColor;
    }

    private void HandlePurchase()
    {
        if (brand != null)
            onPurchase?.Invoke(brand);
    }

    private void OnDestroy()
    {
        purchaseButton.onClick.RemoveListener(HandlePurchase);
    }
}