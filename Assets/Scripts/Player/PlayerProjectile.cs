using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private float hitDistance = 0.5f;

    private EnemyManager target;
    private float damage;

    public void Initialize(EnemyManager newTarget, float newDamage)
    {
        target = newTarget;
        damage = newDamage;
    }

    private void Update()
    {
        if (target == null || !target.IsAlive)
        {
            Destroy(gameObject);
            return;
        }

        MoveTowardsTarget();
        CheckForHit();
    }

    private void MoveTowardsTarget()
    {
        transform.position = Vector3.MoveTowards(transform.position, target.AimPoint.position, moveSpeed * Time.deltaTime);
        transform.LookAt(target.AimPoint.position);
    }

    private void CheckForHit()
    {
        float distance = Vector3.Distance(transform.position, target.AimPoint.position);

        if (distance <= hitDistance)
        {
            HitTarget();
        }
    }

    private void HitTarget()
    {
        if (target != null && target.IsAlive)
        {
            target.TakeDamage(damage);
        }
        AudioManager.Play(SFX.ArrowHit);
        Destroy(gameObject);
    }
}