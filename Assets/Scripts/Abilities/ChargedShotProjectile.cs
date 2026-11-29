using System.Collections.Generic;
using UnityEngine;

public class ChargedShotProjectile : MonoBehaviour
{
    [Header("VFX")]
    [SerializeField] private GameObject impactVFXPrefab;
    [SerializeField] private float impactVFXLifetime = 2f;

    private Vector3 moveDirection;
    private float damage;
    private float moveSpeed;
    private float maxDistance;
    private float hitRadius;
    private float distanceTraveled;
    private LayerMask enemyLayer;

    private bool initialized;
    private bool canPierce;

    private readonly HashSet<EnemyManager> hitEnemies = new HashSet<EnemyManager>();

    public void Initialize(
        Vector3 direction,
        float projectileDamage,
        float speed,
        float distance,
        float radius,
        LayerMask layer,
        bool pierceEnemies = false)
    {
        moveDirection = direction.normalized;
        damage = projectileDamage;
        moveSpeed = speed;
        maxDistance = distance;
        hitRadius = radius;
        enemyLayer = layer;
        canPierce = pierceEnemies;

        distanceTraveled = 0f;
        hitEnemies.Clear();

        initialized = true;

        transform.rotation = Quaternion.LookRotation(moveDirection);
    }

    private void Update()
    {
        if (!initialized)
            return;

        float remainingDistance = maxDistance - distanceTraveled;

        if (remainingDistance <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        float moveDistance = Mathf.Min(moveSpeed * Time.deltaTime, remainingDistance);

        if (moveDistance <= 0f)
            return;

        // Check enemies already overlapping the projectile.
        Collider[] overlaps = Physics.OverlapSphere(
            transform.position,
            hitRadius,
            enemyLayer,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider overlap in overlaps)
        {
            if (TryHitEnemy(overlap, overlap.ClosestPoint(transform.position)))
                return;
        }

        // Check enemies along the projectile's movement path.
        RaycastHit[] hits = Physics.SphereCastAll(
            transform.position,
            hitRadius,
            moveDirection,
            moveDistance,
            enemyLayer,
            QueryTriggerInteraction.Collide
        );

        // Process enemies in order of distance.
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            Vector3 impactPosition = hit.distance > 0f ? hit.point : hit.collider.ClosestPoint(transform.position);

            if (TryHitEnemy(hit.collider, impactPosition))
                return;
        }

        transform.position += moveDirection * moveDistance;
        distanceTraveled += moveDistance;

        if (distanceTraveled >= maxDistance)
            Destroy(gameObject);
    }

    private bool TryHitEnemy(Collider hitCollider, Vector3 impactPosition)
    {
        EnemyManager enemy = hitCollider.GetComponentInParent<EnemyManager>();

        if (enemy == null || !enemy.IsAlive)
            return false;

        if (!hitEnemies.Add(enemy))
            return false;

        enemy.TakeDamage(damage);

        PlayImpactVFX(impactPosition);

        if (!canPierce)
        {
            Destroy(gameObject);
            return true;
        }

        return false;
    }

    private void PlayImpactVFX(Vector3 position)
    {
        if (impactVFXPrefab == null)
            return;

        GameObject vfx = Instantiate(
            impactVFXPrefab,
            position,
            transform.rotation
        );

        Destroy(vfx, impactVFXLifetime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}