using UnityEngine;
using TMPro;
using Microlight.MicroBar;

public class PlayerHealthBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private MicroBar healthBar;
    [SerializeField] private TMP_Text healthText;

    private float previousHealth;

    private void Start()
    {
        if (playerStats == null || healthBar == null)
        {
            Debug.LogError("PlayerHealthBarUI is missing references.");
            return;
        }

        healthBar.Initialize(playerStats.MaxHealth);
        healthBar.UpdateBar(playerStats.CurrentHealth);

        UpdateHealthText(playerStats.CurrentHealth, playerStats.MaxHealth);

        previousHealth = playerStats.CurrentHealth;

        playerStats.OnHealthChanged += HandleHealthChanged;
    }

    private void OnDestroy()
    {
        if (playerStats != null)
        {
            playerStats.OnHealthChanged -= HandleHealthChanged;
        }
    }

    private void HandleHealthChanged(float currentHealth, float maxHealth)
    {
        if (currentHealth < previousHealth)
        {
            healthBar.UpdateBar(currentHealth, UpdateAnim.Damage);
        }
        else
        {
            healthBar.UpdateBar(currentHealth, UpdateAnim.Heal);
        }

        UpdateHealthText(currentHealth, maxHealth);

        previousHealth = currentHealth;
    }

    private void UpdateHealthText(float currentHealth, float maxHealth)
    {
        if (healthText != null)
            healthText.text = $"{Mathf.CeilToInt(currentHealth)}/{Mathf.CeilToInt(maxHealth)}";
    }
}