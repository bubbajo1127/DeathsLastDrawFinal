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

    private const float MaxDamageReduction = 0.75f;

    private readonly PowerUpgradeModifiers runModifiers = new PowerUpgradeModifiers();

    private float additionalAttackRange;
    private float additionalAttackSpeed;
    private float additionalDamageReduction;

    // PERMANENT SOUL BRAND MODIFIERS

    private float soulBrandMaxHealth;
    private float soulBrandAttackDamage;
    private float soulBrandAttackSpeed;
    private float soulBrandMovementSpeed;
    private float soulBrandDamageReduction;
    private float soulBrandRoomClearHealing;

    // EFFECTIVE BASE STATS

    public override float MaxHealth => Mathf.Max(1f, base.MaxHealth + soulBrandMaxHealth + runModifiers.MaxHealthFlat);

    public override float AttackDamage => Mathf.Max(0f, (base.AttackDamage + soulBrandAttackDamage) * (1f + runModifiers.AttackDamagePercent / 100f));

    public override float MovementSpeed => Mathf.Max(0f, base.MovementSpeed * (1f + (soulBrandMovementSpeed + runModifiers.MovementSpeedPercent) / 100f));

    // EFFECTIVE PLAYER STATS

    public float AttackRange => Mathf.Max(0f, attackRange + additionalAttackRange + runModifiers.AttackRangeFlat);

    public float AttackSpeed => Mathf.Max(0.01f, attackSpeed * (1f + (soulBrandAttackSpeed + runModifiers.AttackSpeedPercent) / 100f) + additionalAttackSpeed);

    public float DamageReduction => Mathf.Clamp(damageReduction + additionalDamageReduction + (soulBrandDamageReduction + runModifiers.DamageReductionPercent) / 100f, 0f, MaxDamageReduction);

    public float Mana => mana;

    public event Action<float> OnDamageTaken;

    public event Action OnDied;

    public event Action OnStatsChanged;


    // SOUL BRANDS

    public void ApplySoulBrands(IEnumerable<SoulBrandData> brands)
    {
        float previousMaxHealth = MaxHealth;

        soulBrandMaxHealth = 0f;
        soulBrandAttackDamage = 0f;
        soulBrandAttackSpeed = 0f;
        soulBrandMovementSpeed = 0f;
        soulBrandDamageReduction = 0f;
        soulBrandRoomClearHealing = 0f;

        HashSet<string> appliedBrands = new HashSet<string>();

        if (brands != null)
        {
            foreach (SoulBrandData brand in brands)
            {
                if (brand == null || !SaveSystem.IsSoulBrandUnlocked(brand.BrandId))
                    continue;

                if (!appliedBrands.Add(brand.BrandId))
                    continue;

                switch (brand.Effect)
                {
                    case SoulBrandEffect.MaxHealth:
                        soulBrandMaxHealth += brand.EffectAmount;
                        break;

                    case SoulBrandEffect.AttackDamage:
                        soulBrandAttackDamage += brand.EffectAmount;
                        break;

                    case SoulBrandEffect.AttackSpeed:
                        soulBrandAttackSpeed += brand.EffectAmount;
                        break;

                    case SoulBrandEffect.MovementSpeed:
                        soulBrandMovementSpeed += brand.EffectAmount;
                        break;

                    case SoulBrandEffect.DamageReduction:
                        soulBrandDamageReduction += brand.EffectAmount;
                        break;

                    case SoulBrandEffect.RoomClearHealing:
                        soulBrandRoomClearHealing += brand.EffectAmount;
                        break;
                }
            }
        }

        AdjustHealthForMaxHealthChange(previousMaxHealth);

        OnStatsChanged?.Invoke();
    }

    public void HealAfterRoomClear()
    {
        if (soulBrandRoomClearHealing <= 0f || IsDead())
            return;

        float healAmount = MaxHealth * soulBrandRoomClearHealing / 100f;

        Heal(healAmount);
    }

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

        float previousHealth = CurrentHealth;
        float finalDamage = damage * (1f - DamageReduction);

        base.TakeDamage(finalDamage);

        float actualDamage = previousHealth - CurrentHealth;

        if (actualDamage > 0f)
        {
            AudioManager.Play(SFX.PlayerDamage);
            OnDamageTaken?.Invoke(actualDamage);
        }
            

        if (IsDead())
        {
            Debug.Log("Player died!");

            OnDied?.Invoke();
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