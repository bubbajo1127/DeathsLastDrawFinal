using System;
using UnityEngine;

public class GoldManager : MonoBehaviour
{
    public static GoldManager Instance { get; private set; }

    [Header("Configuration")]
    [SerializeField] private GoldRewardData rewardData;

    [Header("Starting Balance")]
    [SerializeField, Min(0)] private int startingGold = 0;

    public int TotalGold { get; private set; }
    public int RunGoldEarned { get; private set; }

    public event Action<int, int> OnGoldChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        TotalGold = SaveSystem.Initialize(startingGold);
        RunGoldEarned = 0;
    }

    public void BeginRun()
    {
        RunGoldEarned = 0;

        NotifyGoldChanged();
    }

    public void AwardRunGold(int amount)
    {
        if (amount <= 0)
            return;

        TotalGold += amount;
        RunGoldEarned += amount;

        SaveSystem.SaveGold(TotalGold);

        NotifyGoldChanged();

        AudioManager.Play(SFX.CoinCollect);

        Debug.Log($"Earned {amount} gold. Total: {TotalGold}. Run: {RunGoldEarned}");
    }

    public int AwardRoomGold(RunRoomType roomType, bool hitless)
    {
        if (rewardData == null)
        {
            Debug.LogError("GoldManager is missing GoldRewardData.");
            return 0;
        }

        int reward = rewardData.GetTotalReward(roomType, hitless);

        AwardRunGold(reward);

        return reward;
    }

    public bool CanAfford(int amount)
    {
        return amount >= 0 && TotalGold >= amount;
    }

    public bool TrySpendGold(int amount)
    {
        if (!CanAfford(amount))
            return false;

        if (amount == 0)
            return true;

        TotalGold -= amount;

        SaveSystem.SaveGold(TotalGold);

        NotifyGoldChanged();

        Debug.Log($"Spent {amount} gold. Remaining: {TotalGold}");

        return true;
    }

    public bool TryPurchaseSoulBrand(SoulBrandData brand)
    {
        if (brand == null || brand.GoldCost <= 0)
            return false;

        if (!CanAfford(brand.GoldCost))
            return false;

        if (SaveSystem.IsSoulBrandUnlocked(brand.BrandId))
            return false;

        if (!SaveSystem.TryPurchaseSoulBrand(brand.BrandId, brand.GoldCost))
            return false;

        TotalGold -= brand.GoldCost;

        NotifyGoldChanged();

        Debug.Log($"Purchased {brand.BrandName} for {brand.GoldCost} gold. Remaining: {TotalGold}");

        return true;
    }

    public bool TryResetProgression()
    {
        if (!SaveSystem.TryResetSave())
            return false;

        TotalGold = 0;
        RunGoldEarned = 0;

        NotifyGoldChanged();

        return true;
    }

    private void NotifyGoldChanged()
    {
        OnGoldChanged?.Invoke(TotalGold, RunGoldEarned);
    }

    [ContextMenu("Test/Award 100 Gold")]
    private void TestAwardGold()
    {
        if (Application.isPlaying)
            AwardRunGold(100);
    }

    [ContextMenu("Test/Spend 50 Gold")]
    private void TestSpendGold()
    {
        if (Application.isPlaying)
            Debug.Log($"Purchase successful: {TrySpendGold(50)}");
    }

    [ContextMenu("Test/Begin New Run")]
    private void TestBeginRun()
    {
        if (Application.isPlaying)
        {
            BeginRun();

            Debug.Log($"Total: {TotalGold}. Run: {RunGoldEarned}");
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}