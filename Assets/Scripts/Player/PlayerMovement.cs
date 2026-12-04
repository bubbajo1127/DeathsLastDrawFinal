using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputManager inputManager;
    [SerializeField] private PlayerStats playerStats;

    private NavMeshAgent navMeshAgent;

    [Header("Movement")]
    [SerializeField] private float stoppingDistance = 0.1f;
    [SerializeField] private float interactionStoppingBuffer = 0.25f;

    [Header("Movement VFX")]
    [SerializeField] private GameObject groundClickVFXPrefab;
    [SerializeField] private float groundClickVFXLifetime = 1f;
    [SerializeField] private float groundClickVFXHeight = 0.05f;

    private Coroutine dashRoutine;
    public bool IsDashing { get; private set; }

    private Coroutine knockbackCoroutine;
    public bool IsKnockedBack { get; private set; }

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();

        navMeshAgent.stoppingDistance = stoppingDistance;
        navMeshAgent.updateRotation = true;
    }

    private void OnEnable()
    {
        playerStats.OnStatsChanged += RefreshMovementSpeed;

        RefreshMovementSpeed();
    }

    private void OnDisable()
    {
        playerStats.OnStatsChanged -= RefreshMovementSpeed;
    }

    private void RefreshMovementSpeed()
    {
        navMeshAgent.speed = playerStats.MovementSpeed;
    }

    private void Update()
    {
        HandleStopInput();
    }

    private void HandleStopInput()
    {
        if (inputManager.StopMovementPressed)
        {
            StopMovement();
        }
    }

    public void MoveToPosition(Vector3 destination)
    {
        MoveToPosition(destination, false);
    }

    public void MoveToPosition(Vector3 destination, bool playClickVFX)
    {
        if (playerStats.IsDead() || IsDashing || IsKnockedBack)
            return;

        if (!navMeshAgent.enabled || !navMeshAgent.isOnNavMesh)
            return;

        if (!NavMesh.SamplePosition(destination, out NavMeshHit navHit, 2f, NavMesh.AllAreas))
            return;

        navMeshAgent.stoppingDistance = stoppingDistance;

        if (!playClickVFX)
        {
            navMeshAgent.SetDestination(navHit.position);
            return;
        }

        NavMeshPath path = new NavMeshPath();

        if (!navMeshAgent.CalculatePath(navHit.position, path))
            return;

        if (path.status != NavMeshPathStatus.PathComplete)
            return;

        if (navMeshAgent.SetPath(path))
            PlayGroundClickVFX(navHit.position);
    }

    public void MoveToTarget(Transform target, float distance)
    {
        if (playerStats.IsDead() || target == null || IsKnockedBack || IsDashing)
            return;

        if (!navMeshAgent.enabled || !navMeshAgent.isOnNavMesh)
            return;

        navMeshAgent.stoppingDistance = Mathf.Max(0f, distance - interactionStoppingBuffer);
        navMeshAgent.SetDestination(target.position);
    }

    public bool IsTargetInRange(Transform target, float range)
    {
        if (target == null) return false;

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        return direction.sqrMagnitude <= range * range;
    }

    public void StopMovement()
    {
        if (!navMeshAgent.enabled || !navMeshAgent.isOnNavMesh)
            return;

        navMeshAgent.ResetPath();
    }

    public void CancelAllMovement()
    {
        if (dashRoutine != null)
        {
            StopCoroutine(dashRoutine);
            dashRoutine = null;
        }

        if (knockbackCoroutine != null)
        {
            StopCoroutine(knockbackCoroutine);
            knockbackCoroutine = null;
        }

        IsDashing = false;
        IsKnockedBack = false;

        StopMovement();
    }

    public bool IsMoving()
    {
        return navMeshAgent.hasPath && navMeshAgent.remainingDistance > navMeshAgent.stoppingDistance;
    }

    //PLAYER KNOCKBACK
    public void ApplyKnockback(Vector3 direction, float distance, float duration)
    {
        if (playerStats.IsDead())
            return;

        if (knockbackCoroutine != null)
            StopCoroutine(knockbackCoroutine);

        knockbackCoroutine = StartCoroutine(KnockbackRoutine(direction, distance, duration));
    }

    private IEnumerator KnockbackRoutine(Vector3 direction,float distance,float duration)
    {
        IsKnockedBack = true;

        navMeshAgent.ResetPath();

        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
        {
            IsKnockedBack = false;
            yield break;
        }

        direction.Normalize();

        duration = Mathf.Max(duration, 0.01f);

        float knockbackSpeed = distance / duration;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            navMeshAgent.Move(
                direction *
                knockbackSpeed *
                Time.deltaTime
            );

            elapsedTime += Time.deltaTime;

            yield return null;
        }

        IsKnockedBack = false;
        knockbackCoroutine = null;
    }

    public void Dash(Vector3 direction, float distance, float duration)
    {
        if (playerStats.IsDead() || IsDashing || IsKnockedBack)
            return;

        if (dashRoutine != null)
            StopCoroutine(dashRoutine);

        dashRoutine = StartCoroutine(DashRoutine(direction, distance, duration));
    }

    private IEnumerator DashRoutine(Vector3 direction, float distance, float duration)
    {
        IsDashing = true;

        StopMovement();

        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
        {
            IsDashing = false;
            yield break;
        }

        direction.Normalize();

        transform.rotation = Quaternion.LookRotation(direction);

        float speed = distance / Mathf.Max(duration, 0.01f);
        float timer = 0f;

        while (timer < duration)
        {
            navMeshAgent.Move(direction * speed * Time.deltaTime);

            timer += Time.deltaTime;
            yield return null;
        }

        IsDashing = false;
        dashRoutine = null;
    }

    private void PlayGroundClickVFX(Vector3 position)
    {
        if (groundClickVFXPrefab == null)
            return;

        position += Vector3.up * groundClickVFXHeight;

        GameObject effect = Instantiate(
            groundClickVFXPrefab,
            position,
            groundClickVFXPrefab.transform.rotation
        );

        Destroy(effect, groundClickVFXLifetime);
    }
}