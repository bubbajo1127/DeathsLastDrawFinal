using UnityEngine;

[CreateAssetMenu(fileName = "BlastAbilityData", menuName = "Death's Last Draw/Abilities/Blast")]
public class BlastAbilityData : AbilityData
{
    [Header("Level 1")]
    [SerializeField] private float cooldown = 5f;
    [SerializeField] private float castRange = 7f;
    [SerializeField] private float blastLength = 10f;
    [SerializeField] private float blastWidth = 2f;
    [SerializeField] private float hitHeight = 2f;
    [SerializeField] private float damageMultiplier = 1.5f;

    [Header("Level 2")]
    [SerializeField, Range(0f, 1f)] private float cooldownReduction = 0.25f;

    [Header("Level 3")]
    [SerializeField, Min(1f)] private float upgradedWidthMultiplier = 1.5f;
    [SerializeField, Min(1f)] private float upgradedDamageMultiplier = 1.25f;
    [SerializeField, Min(1f)] private float upgradedVFXScaleMultiplier = 1.5f;

    public override AbilityType Type => AbilityType.Blast;

    public float Cooldown => cooldown;
    public float CastRange => castRange;
    public float BlastLength => blastLength;
    public float BlastWidth => blastWidth;
    public float HitHeight => hitHeight;
    public float DamageMultiplier => damageMultiplier;

    public float CooldownReduction => cooldownReduction;
    public float UpgradedWidthMultiplier => upgradedWidthMultiplier;
    public float UpgradedDamageMultiplier => upgradedDamageMultiplier;
    public float UpgradedVFXScaleMultiplier => upgradedVFXScaleMultiplier;

    public float GetCooldown(int level)
    {
        return level >= 2 ? cooldown * (1f - cooldownReduction) : cooldown;
    }

    public float GetBlastWidth(int level)
    {
        return level >= 3 ? blastWidth * upgradedWidthMultiplier : blastWidth;
    }

    public float GetDamageMultiplier(int level)
    {
        return level >= 3 ? damageMultiplier * upgradedDamageMultiplier : damageMultiplier;
    }

    public float GetVFXScaleMultiplier(int level)
    {
        return level >= 3 ? upgradedVFXScaleMultiplier : 1f;
    }
}