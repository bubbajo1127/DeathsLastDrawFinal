using System;
using UnityEngine;

public class Stats : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Combat")]
    [SerializeField] private float attackDamage = 10f;

    [Header("Movement")]
    [SerializeField] private float movementSpeed = 5f;

    public float CurrentHealth { get; private set; }

    public virtual float MaxHealth => maxHealth;
    public virtual float AttackDamage => attackDamage;
    public virtual float MovementSpeed => movementSpeed;

    public event Action<float, float> OnHealthChanged;

    protected virtual void Awake()
    {
        CurrentHealth = MaxHealth;
    }

    public virtual void TakeDamage(float damage)
    {
        if (damage <= 0f)
            return;

        if (IsDead())
            return;

        CurrentHealth = Mathf.Max(CurrentHealth - damage, 0f);

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        Debug.Log($"{gameObject.name} took {damage} damage. Health: {CurrentHealth}/{MaxHealth}");
    }

    public virtual void Heal(float amount)
    {
        if (amount <= 0f)
            return;

        if (IsDead())
            return;

        CurrentHealth = Mathf.Min(CurrentHealth + amount, MaxHealth);

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    protected void AdjustHealthForMaxHealthChange(float previousMaxHealth)
    {
        if (Mathf.Approximately(previousMaxHealth, MaxHealth))
            return;

        if (!IsDead())
        {
            float healthIncrease = Mathf.Max(0f, MaxHealth - previousMaxHealth);

            CurrentHealth = Mathf.Clamp(CurrentHealth + healthIncrease, 0f, MaxHealth);
        }

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public bool IsDead()
    {
        return CurrentHealth <= 0f;
    }
}