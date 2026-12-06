using UnityEngine;
using UnityEngine.AI;

public class PlayerAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private PlayerStats playerStats;

    [Header("Animation Settings")]
    [SerializeField] private float animationDampTime = 0.1f;
    [SerializeField] private string idleStateName = "Base Layer.Locomotion";

    [Header("Animation Speed Scaling")]
    [SerializeField] private float referenceAttackSpeed = 1f;
    [SerializeField] private float referenceMovementSpeed = 5f;

    [SerializeField, Range(0f, 1f)]
    private float movementAnimationScaling = 0.5f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int ShootHash = Animator.StringToHash("Shoot");
    private static readonly int DashHash = Animator.StringToHash("Dash");
    private static readonly int BlastHash = Animator.StringToHash("Blast");
    private static readonly int ChargedHash = Animator.StringToHash("Charged Blast");
    private static readonly int SpiritHash = Animator.StringToHash("Spirit");

    private static readonly int AttackAnimationSpeedHash = Animator.StringToHash("AttackAnimationSpeed");
    private static readonly int MovementAnimationSpeedHash = Animator.StringToHash("MovementAnimationSpeed");

    private void OnEnable()
    {
        playerStats.OnStatsChanged += RefreshAnimationSpeeds;

        RefreshAnimationSpeeds();
    }

    private void OnDisable()
    {
        playerStats.OnStatsChanged -= RefreshAnimationSpeeds;
    }

    private void Update()
    {
        UpdateMovementAnimation();
    }

    private void RefreshAnimationSpeeds()
    {
        float attackMultiplier = playerStats.AttackSpeed / Mathf.Max(referenceAttackSpeed, 0.01f);
        float movementMultiplier = playerStats.MovementSpeed / Mathf.Max(referenceMovementSpeed, 0.01f);

        float movementAnimationSpeed = 1f + (movementMultiplier - 1f) * movementAnimationScaling;

        animator.SetFloat(AttackAnimationSpeedHash, Mathf.Max(0.01f, attackMultiplier));
        animator.SetFloat(MovementAnimationSpeedHash, Mathf.Max(0.01f, movementAnimationSpeed));
    }

    private void UpdateMovementAnimation()
    {
        float normalizedSpeed = 0f;

        if (navMeshAgent.enabled && navMeshAgent.speed > 0f)
        {
            normalizedSpeed = navMeshAgent.velocity.magnitude / navMeshAgent.speed;
        }

        animator.SetFloat(SpeedHash, normalizedSpeed, animationDampTime, Time.deltaTime);
    }

    public void ResetToIdle()
    {
        int idleStateHash = Animator.StringToHash(idleStateName);

        if (!animator.HasState(0, idleStateHash))
        {
            Debug.LogWarning($"Animator state '{idleStateName}' was not found.");
            return;
        }

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.type == AnimatorControllerParameterType.Trigger)
                animator.ResetTrigger(parameter.nameHash);
        }

        animator.SetFloat("Speed", 0f);

        animator.Play(idleStateHash, 0, 0f);
        animator.Update(0f);
    }

    public void PlayShoot()
    {
        animator.SetTrigger(ShootHash);
    }

    public void CancelShoot()
    {
        animator.ResetTrigger(ShootHash);
    }

    public void PlayDash()
    {
        animator.SetTrigger(DashHash);
    }

    public void PlayBlast()
    {
        animator.SetTrigger(BlastHash);
    }

    public void PlayChargedShot()
    {
        animator.SetTrigger(ChargedHash);
    }

    public void PlaySpiritBall()
    {
        animator.SetTrigger(SpiritHash);
    }

    public void PlayFootstep()
    {
        if (Time.timeScale > 0f && navMeshAgent.velocity.sqrMagnitude > 0.01f)
            AudioManager.Play(SFX.Footstep, 0.35f);
    }
}