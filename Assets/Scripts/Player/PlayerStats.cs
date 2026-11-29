using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : Stats
{
    [Header("Player Combat")]
    [SerializeField] private float attackRange = 8f;
    [SerializeField] private float attackSpeed = 1f;
    [SerializeField, Range(0f, 1f)] private float damageReduction = 0f;

    [Header("Player Resources")]
    [SerializeField] private float mana = 100f;
    [SerializeField] private int coins = 0;

    private const float MaxDamageReduction = 0.75f;

    private readonly PowerUpgradeModifiers runModifiers = new PowerUpgradeModifiers();

    private float additionalAttackRange;
    private float additionalAttackSpeed;
    private float additionalDamageReduction;

    // EFFECTIVE BASE STATS

    public override float MaxHealth => Mathf.Max(1f, base.MaxHealth + runModifiers.MaxHealthFlat);
    public override float AttackDamage => Mathf.Max(0f, base.AttackDamage * (1f + runModifiers.AttackDamagePercent / 100f));
    public override float MovementSpeed => Mathf.Max(0f, base.MovementSpeed * (1f + runModifiers.MovementSpeedPercent / 100f));

    // EFFECTIVE PLAYER STATS

    public float AttackRange => Mathf.Max(0f, attackRange + additionalAttackRange + runModifiers.AttackRangeFlat);
    public float AttackSpeed => Mathf.Max(0.01f, attackSpeed * (1f + runModifiers.AttackSpeedPercent / 100f) + additionalAttackSpeed);
    public float DamageReduction => Mathf.Clamp(damageReduction + additionalDamageReduction + runModifiers.DamageReductionPercent / 100f, 0f, MaxDamageReduction);

    public float Mana => mana;
    public int Coins => coins;

    public event Action OnStatsChanged;

    // POWER UPGRADES

    public void ApplyPowerUpgrades(IEnumerable<PowerUpgradeData> upgrades)
    {
        float previousMaxHealth = MaxHealth;

        runModifiers.Rebuild(upgrades);

        AdjustHealthForMaxHealthChange(previousMaxHealth);

        OnStatsChanged?.Invoke();
    }

    public void ResetRunUpgrades()
    {
        additionalAttackRange = 0f;
        additionalAttackSpeed = 0f;
        additionalDamageReduction = 0f;

        ApplyPowerUpgrades(Array.Empty<PowerUpgradeData>());
    }

    // PLAYER RESOURCES

    public void UseMana(float amount)
    {
        if (amount <= 0f) return;

        mana = Mathf.Max(mana - amount, 0f);
    }

    public void RestoreMana(float amount)
    {
        if (amount <= 0f) return;

        mana += amount;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        coins += amount;
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0 || coins < amount) return false;

        coins -= amount;
        return true;
    }

    // ADDITIONAL RUNTIME MODIFIERS

    public void IncreaseAttackRange(float amount)
    {
        if (amount <= 0f) return;

        additionalAttackRange += amount;

        OnStatsChanged?.Invoke();
    }

    public void IncreaseAttackSpeed(float amount)
    {
        if (amount <= 0f) return;

        additionalAttackSpeed += amount;

        OnStatsChanged?.Invoke();
    }

    public void IncreaseDamageReduction(float amount)
    {
        if (amount <= 0f) return;

        additionalDamageReduction += amount;

        OnStatsChanged?.Invoke();
    }

    // DAMAGE

    public override void TakeDamage(float damage)
    {
        if (damage <= 0f || IsDead())
            return;

        float finalDamage = damage * (1f - DamageReduction);

        base.TakeDamage(finalDamage);

        if (IsDead())
        {
            Debug.Log("Player died!");
        }
    }

    [ContextMenu("Print Effective Stats")]
    private void PrintEffectiveStats()
    {
        Debug.Log(
            $"PLAYER STATS\n" +
            $"Health: {CurrentHealth}/{MaxHealth}\n" +
            $"Attack Damage: {AttackDamage:F2}\n" +
            $"Attack Speed: {AttackSpeed:F2}\n" +
            $"Attack Range: {AttackRange:F2}\n" +
            $"Movement Speed: {MovementSpeed:F2}\n" +
            $"Damage Reduction: {DamageReduction:P0}"
        );
    }
}