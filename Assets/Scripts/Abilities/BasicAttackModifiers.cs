using UnityEngine;

public readonly struct BasicAttackModifier
{
    public float DamageMultiplier { get; }
    public float SecondaryDamageMultiplier { get; }
    public float SecondaryTargetRadius { get; }

    public bool HasSecondaryShot => SecondaryDamageMultiplier > 0f && SecondaryTargetRadius > 0f;

    public static BasicAttackModifier Normal => new BasicAttackModifier(1f, 0f, 0f);

    public BasicAttackModifier(float damageMultiplier, float secondaryDamageMultiplier, float secondaryTargetRadius)
    {
        DamageMultiplier = damageMultiplier;
        SecondaryDamageMultiplier = secondaryDamageMultiplier;
        SecondaryTargetRadius = secondaryTargetRadius;
    }
}

public class BasicAttackModifiers : MonoBehaviour
{
    private BasicAttackModifier pendingModifier = BasicAttackModifier.Normal;

    public bool HasPendingAttack { get; private set; }

    public void ArmNextAttack(float damageMultiplier, float secondaryDamageMultiplier = 0f, float secondaryTargetRadius = 0f)
    {
        pendingModifier = new BasicAttackModifier(
            Mathf.Max(0f, damageMultiplier),
            Mathf.Max(0f, secondaryDamageMultiplier),
            Mathf.Max(0f, secondaryTargetRadius)
        );

        HasPendingAttack = true;
    }

    public BasicAttackModifier ConsumeNextAttack()
    {
        BasicAttackModifier modifier = pendingModifier;

        Clear();

        return modifier;
    }

    public void Clear()
    {
        pendingModifier = BasicAttackModifier.Normal;
        HasPendingAttack = false;
    }
}