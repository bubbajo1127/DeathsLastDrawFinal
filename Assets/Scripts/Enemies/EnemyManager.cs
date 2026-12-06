using UnityEngine;
using System;

public class EnemyManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyStats enemyStats;
    [SerializeField] private EnemyMovement enemyMovement;
    [SerializeField] private EnemyCombat enemyCombat;

    [Header("Target")]
    [SerializeField] private PlayerStats playerTarget;

    [Header("AI")]
    [SerializeField] private bool useStandardAI = true;

    [Header("Targeting")]
    [SerializeField] private Transform aimPoint;

    public Transform AimPoint => aimPoint != null ? aimPoint : transform;

    private bool isInvulnerable;

    private EnemyState currentState = EnemyState.Idle;

    private bool isDead;

    public EnemyState CurrentState => currentState;
    public bool IsAlive => !isDead && enemyStats != null && !enemyStats.IsDead();
    public bool IsInvulnerable => isInvulnerable;


    public event Action<EnemyManager> OnDied;

    private void Start()
    {
        if (!useStandardAI)
            return;

        if (playerTarget == null)
            playerTarget = FindFirstObjectByType<PlayerStats>();

        ChangeState(EnemyState.Idle);
    }

    private void Update()
    {
        if (!useStandardAI)
            return;

        if (isDead)
            return;

        if (playerTarget == null)
            return;

        if (playerTarget.IsDead())
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        UpdateState();
        HandleCurrentState();
    }

    private void UpdateState()
    {
        // Don't change states in the middle of an attack.
        if (enemyCombat.IsAttacking)
            return;

        float distance = Vector3.Distance(
            transform.position,
            playerTarget.transform.position
        );

        if (distance <= enemyStats.AttackRange)
        {
            ChangeState(EnemyState.Attack);
            return;
        }

        if (distance <= enemyStats.DetectionRange)
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        ChangeState(EnemyState.Idle);
    }

    private void HandleCurrentState()
    {
        switch (currentState)
        {
            case EnemyState.Idle:
                break;

            case EnemyState.Chase:

                enemyMovement.MoveTo(playerTarget.transform);

                break;

            case EnemyState.Attack:

                if (enemyCombat.ShouldTrackTargetRotation)
                {
                    enemyMovement.FaceTarget(
                        playerTarget.transform
                    );
                }

                enemyCombat.TryAttack(
                    playerTarget
                );

                break;

            case EnemyState.Dead:
                break;
        }
    }

    private void ChangeState(EnemyState newState)
    {
        if (currentState == newState)
            return;

        ExitState(currentState);

        currentState = newState;

        EnterState(currentState);
    }

    private void EnterState(EnemyState state)
    {
        switch (state)
        {
            case EnemyState.Idle:

                enemyMovement.StopMovement();

                break;

            case EnemyState.Chase:

                break;

            case EnemyState.Attack:

                enemyMovement.StopMovement();

                break;

            case EnemyState.Dead:

                enemyMovement.DisableMovement();

                break;
        }
    }

    private void ExitState(EnemyState state)
    {
        // Nothing required yet.
        // Useful later for animations and special attacks.
    }

    public void TakeDamage(float damage)
    {
        if (isDead || isInvulnerable)
            return;

        enemyStats.TakeDamage(damage);

        if (enemyStats.IsDead())
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        AudioManager.Play(SFX.EnemyDeath);

        Debug.Log($"{name} EnemyManager died.");

        OnDied?.Invoke(this);

        if (enemyMovement != null)
            enemyMovement.DisableMovement();

        Destroy(gameObject);
    }

    public void ForceKill()
    {
        if (isDead)
            return;

        enemyStats.TakeDamage(enemyStats.CurrentHealth);
        Die();
    }

    public float GetCurrentHealth()
    {
        return enemyStats.CurrentHealth;
    }

    public float GetMaxHealth()
    {
        return enemyStats.MaxHealth;
    }

    public void SetTarget(PlayerStats target)
    {
        playerTarget = target;
    }

    public void SetInvulnerable(bool value)
    {
        isInvulnerable = value;
    }
}