using System.Collections.Generic;
using UnityEngine;

public class SpiritBallProjectile : MonoBehaviour
{
    [Header("VFX")]
    [SerializeField] private GameObject explosionVFXPrefab;
    [SerializeField] private float explosionVFXLifetime = 2f;

    private Vector3 startPosition;
    private Vector3 targetPosition;

    private float moveSpeed;
    private float arcHeight;
    private float damage;
    private float explosionRadius;
    private float knockbackDistance;
    private float knockbackDuration;
    private float travelProgress;

    private float explosionDelay;
    private float explosionTime;

    private LayerMask enemyLayer;

    private bool initialized;
    private bool hasLanded;

    public void Initialize(
        Vector3 target,
        float speed,
        float height,
        float projectileDamage,
        float radius,
        float knockback,
        float knockbackTime,
        LayerMask layer,
        float delay)
    {
        startPosition = transform.position;
        targetPosition = target;

        moveSpeed = speed;
        arcHeight = height;
        damage = projectileDamage;
        explosionRadius = radius;
        knockbackDistance = knockback;
        knockbackDuration = knockbackTime;
        enemyLayer = layer;

        explosionDelay = Mathf.Max(0f, delay);

        travelProgress = 0f;
        hasLanded = false;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized)
            return;

        if (hasLanded)
        {
            HandleExplosionDelay();
            return;
        }

        HandleTravel();
    }

    private void HandleTravel()
    {
        float distance = Vector3.Distance(startPosition, targetPosition);

        if (distance <= 0.01f)
        {
            Land();
            return;
        }

        travelProgress += (moveSpeed / distance) * Time.deltaTime;
        travelProgress = Mathf.Clamp01(travelProgress);

        Vector3 position = Vector3.Lerp(startPosition, targetPosition, travelProgress);

        float arc = 4f * arcHeight * travelProgress * (1f - travelProgress);

        position.y += arc;

        transform.position = position;

        if (travelProgress >= 1f)
            Land();
    }

    private void Land()
    {
        hasLanded = true;

        transform.position = targetPosition;

        if (explosionDelay <= 0f)
        {
            Explode();
            return;
        }

        explosionTime = Time.time + explosionDelay;
    }

    private void HandleExplosionDelay()
    {
        if (Time.time >= explosionTime)
            Explode();
    }

    private void Explode()
    {
        if (!initialized)
            return;

        initialized = false;

        AudioManager.Play(SFX.SpiritBallExplosion);

        if (explosionVFXPrefab != null)
        {
            GameObject vfx = Instantiate(
                explosionVFXPrefab,
                targetPosition,
                Quaternion.identity
            );

            Destroy(vfx, explosionVFXLifetime);
        }

        Collider[] hits = Physics.OverlapSphere(
            targetPosition,
            explosionRadius,
            enemyLayer
        );

        HashSet<EnemyManager> hitEnemies = new HashSet<EnemyManager>();

        foreach (Collider hit in hits)
        {
            EnemyManager enemy = hit.GetComponentInParent<EnemyManager>();

            if (enemy == null || !enemy.IsAlive)
                continue;

            if (!hitEnemies.Add(enemy))
                continue;

            enemy.TakeDamage(damage);

            if (!enemy.IsAlive)
                continue;

            EnemyMovement enemyMovement = enemy.GetComponent<EnemyMovement>();

            if (enemyMovement != null)
            {
                Vector3 knockbackDirection = enemy.transform.position - targetPosition;
                knockbackDirection.y = 0f;

                enemyMovement.ApplyKnockback(
                    knockbackDirection,
                    knockbackDistance,
                    knockbackDuration
                );
            }
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}