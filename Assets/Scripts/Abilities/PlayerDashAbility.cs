using UnityEngine;

public class PlayerDashAbility : PlayerAbility
{
    [Header("References")]
    [SerializeField] private DashAbilityData dashData;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerAnimator playerAnimation;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private BasicAttackModifiers basicAttackModifiers;

    public override AbilityData Data => dashData;

    public override bool TryUse()
    {
        if (!IsUnlocked)
            return false;

        if (playerStats.IsDead())
            return false;

        if (playerMovement.IsDashing || playerMovement.IsKnockedBack)
            return false;

        if (IsOnCooldown)
            return false;

        Vector3 mousePosition;

        if (inputManager.HasMouseHit)
        {
            mousePosition = inputManager.MouseWorldPosition;
        }
        else if (!inputManager.TryGetMousePositionOnPlane(transform.position.y, out mousePosition))
        {
            return false;
        }

        Vector3 direction = mousePosition - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
            return false;

        playerAttack.CancelAttackWindup();

        playerAnimation.PlayDash();
        playerMovement.Dash(direction, dashData.DashDistance, dashData.DashDuration);

        AudioManager.Play(SFX.Dash);

        StartCooldown(dashData.Cooldown);

        ApplyDashUpgrade();

        return true;
    }

    private void ApplyDashUpgrade()
    {
        if (Level >= 3)
        {
            basicAttackModifiers.ArmNextAttack(
                dashData.EmpoweredDamageMultiplier,
                dashData.SecondaryDamageMultiplier,
                dashData.SecondaryTargetRadius
            );
        }
        else if (Level >= 2)
        {
            basicAttackModifiers.ArmNextAttack(dashData.EmpoweredDamageMultiplier);
        }
    }
}