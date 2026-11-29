using UnityEngine;

[CreateAssetMenu(fileName = "DashAbilityData", menuName = "Death's Last Draw/Abilities/Dash")]
public class DashAbilityData : AbilityData
{
    [Header("Level 1")]
    [SerializeField] private float cooldown = 4f;
    [SerializeField] private float dashDistance = 5f;
    [SerializeField] private float dashDuration = 0.2f;

    [Header("Level 2")]
    [SerializeField, Min(1f)] private float empoweredDamageMultiplier = 1.5f;

    [Header("Level 3")]
    [SerializeField, Min(0f)] private float secondaryDamageMultiplier = 1f;
    [SerializeField, Min(0f)] private float secondaryTargetRadius = 5f;

    public override AbilityType Type => AbilityType.Dash;

    public float Cooldown => cooldown;
    public float DashDistance => dashDistance;
    public float DashDuration => dashDuration;

    public float EmpoweredDamageMultiplier => empoweredDamageMultiplier;
    public float SecondaryDamageMultiplier => secondaryDamageMultiplier;
    public float SecondaryTargetRadius => secondaryTargetRadius;
}