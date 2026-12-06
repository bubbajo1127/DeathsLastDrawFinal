using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private BasicAttackModifiers basicAttackModifiers;

    [Header("Projectile")]
    [SerializeField] private PlayerProjectile projectilePrefab;
    [SerializeField] private Transform projectileSpawnPoint;
    [SerializeField] private PlayerAnimator playerAnimator;

    [Header("Targeting")]
    [SerializeField] private LayerMask enemyLayer;

    private EnemyManager currentEnemy;

    private bool isAttacking;
    private float nextAttackTime;

    private void Update()
    {
        HandleCurrentEnemy();
    }

    public void SetAttackTarget(EnemyManager enemy)
    {
        if (playerStats.IsDead() || enemy == null || !enemy.IsAlive)
            return;

        if (currentEnemy != enemy)
        {
            CancelAttackWindup();
            currentEnemy = enemy;
        }

        TryAttackingEnemy();
    }

    private void HandleCurrentEnemy()
    {
        if (playerStats.IsDead() || currentEnemy == null || !currentEnemy.IsAlive)
        {
            CancelAttack();
            return;
        }

        TryAttackingEnemy();
    }

    private void TryAttackingEnemy()
    {
        if (currentEnemy == null || !currentEnemy.IsAlive || playerStats.IsDead())
            return;

        if (movement.IsKnockedBack || movement.IsDashing)
            return;

        // Enemy is outside attack range.
        if (!IsTargetInRange())
        {
            if (!isAttacking)
            {
                movement.MoveToTarget(currentEnemy.transform, playerStats.AttackRange);
            }

            return;
        }

        movement.StopMovement();

        if (isAttacking)
            return;

        if (Time.time < nextAttackTime)
            return;

        BeginAttack();
    }

    private void BeginAttack()
    {
        isAttacking = true;

        nextAttackTime = Time.time + GetAttackCooldown();

        transform.LookAt(currentEnemy.transform);

        playerAnimator.PlayShoot();
    }

    public void FireProjectile()
    {
        if (!isAttacking)
            return;

        if (currentEnemy == null || !currentEnemy.IsAlive || playerStats.IsDead())
        {
            FinishAttack();
            return;
        }

        if (movement.IsDashing || movement.IsKnockedBack)
        {
            FinishAttack();
            return;
        }

        BasicAttackModifier modifier = basicAttackModifiers.ConsumeNextAttack();

        float baseDamage = playerStats.AttackDamage;

        float primaryDamage = baseDamage * modifier.DamageMultiplier;

        EnemyManager primaryTarget = currentEnemy;

        SpawnProjectile(primaryTarget, primaryDamage);

        if (modifier.HasSecondaryShot)
        {
            EnemyManager secondaryTarget = FindSecondaryTarget(primaryTarget, modifier.SecondaryTargetRadius);

            if (secondaryTarget != null)
            {
                float secondaryDamage = baseDamage * modifier.SecondaryDamageMultiplier;

                SpawnProjectile(secondaryTarget, secondaryDamage);
            }
        }

        FinishAttack();
    }

    private void SpawnProjectile(EnemyManager target, float damage)
    {
        Vector3 direction = target.AimPoint.position - projectileSpawnPoint.position;

        Quaternion rotation = direction.sqrMagnitude > 0.001f ? Quaternion.LookRotation(direction) : projectileSpawnPoint.rotation;

        PlayerProjectile projectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, rotation);

        projectile.Initialize(target, damage);

        AudioManager.Play(SFX.ArrowShot);
    }

    private EnemyManager FindSecondaryTarget(EnemyManager primaryTarget, float radius)
    {
        Vector3 searchPosition = primaryTarget.transform.position;

        Collider[] hits = Physics.OverlapSphere(searchPosition, radius, enemyLayer, QueryTriggerInteraction.Collide);

        EnemyManager closestEnemy = null;

        float closestDistanceSqr = radius * radius;

        foreach (Collider hit in hits)
        {
            EnemyManager candidate = hit.GetComponentInParent<EnemyManager>();

            if (candidate == null || candidate == primaryTarget)
                continue;

            if (!candidate.IsAlive || candidate.IsInvulnerable)
                continue;

            float distanceSqr = (candidate.transform.position - searchPosition).sqrMagnitude;

            if (distanceSqr <= closestDistanceSqr)
            {
                closestDistanceSqr = distanceSqr;
                closestEnemy = candidate;
            }
        }

        return closestEnemy;
    }

    private void FinishAttack()
    {
        isAttacking = false;
    }

    private float GetAttackCooldown()
    {
        return 1f / Mathf.Max(playerStats.AttackSpeed, 0.01f);
    }

    public void CancelAttackWindup()
    {
        if (!isAttacking)
            return;

        isAttacking = false;

        playerAnimator.CancelShoot();
    }

    public void CancelAttack()
    {
        CancelAttackWindup();

        currentEnemy = null;
    }

    public EnemyManager GetCurrentEnemy()
    {
        return currentEnemy;
    }

    public bool IsAttacking()
    {
        return isAttacking;
    }

    public bool IsTargetInRange()
    {
        return movement.IsTargetInRange(currentEnemy != null ? currentEnemy.transform : null, playerStats.AttackRange);
    }
}