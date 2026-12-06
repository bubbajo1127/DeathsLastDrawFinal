using UnityEngine;

public class PlayerSpiritBallAbility : PlayerAbility
{
    [Header("References")]
    [SerializeField] private SpiritBallAbilityData spiritBallData;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerAnimator playerAnimator;
    [SerializeField] private Transform projectileOrigin;

    [Header("Projectile")]
    [SerializeField] private SpiritBallProjectile projectilePrefab;
    [SerializeField] private LayerMask enemyLayer;

    private bool throwPending;
    private Vector3 pendingTargetPosition;
    private Vector3 pendingDirection;

    public override AbilityData Data => spiritBallData;

    private void Update()
    {
        if (throwPending)
            FaceThrowDirection();
    }

    public override bool TryUse()
    {
        if (!IsUnlocked)
            return false;

        if (playerStats.IsDead())
            return false;

        if (IsOnCooldown)
            return false;

        if (throwPending)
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

        float distance = Mathf.Min(
            direction.magnitude,
            spiritBallData.MaxThrowDistance
        );

        pendingDirection = direction.normalized;
        pendingTargetPosition = transform.position + pendingDirection * distance;
        pendingTargetPosition.y = mousePosition.y;

        throwPending = true;

        playerMovement.StopMovement();
        FaceThrowDirection();

        playerAnimator.PlaySpiritBall();

        StartCooldown(spiritBallData.Cooldown);

        return true;
    }

    private void FaceThrowDirection()
    {
        if (pendingDirection.sqrMagnitude <= 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation(pendingDirection);
    }

    public void ThrowSpiritBall()
    {
        if (!throwPending)
            return;

        throwPending = false;

        AudioManager.Play(SFX.SpiritBallThrow);

        float damage = playerStats.AttackDamage * spiritBallData.DamageMultiplier;
        float knockbackDistance = spiritBallData.GetKnockbackDistance(Level);
        float explosionDelay = spiritBallData.GetExplosionDelay(Level);

        SpiritBallProjectile projectile = Instantiate(
            projectilePrefab,
            projectileOrigin.position,
            Quaternion.LookRotation(pendingDirection)
        );

        projectile.Initialize(
            pendingTargetPosition,
            spiritBallData.ProjectileSpeed,
            spiritBallData.ArcHeight,
            damage,
            spiritBallData.ExplosionRadius,
            knockbackDistance,
            spiritBallData.KnockbackDuration,
            enemyLayer,
            explosionDelay
        );
    }

    public override void CancelPendingCast()
    {
        throwPending = false;
    }
}