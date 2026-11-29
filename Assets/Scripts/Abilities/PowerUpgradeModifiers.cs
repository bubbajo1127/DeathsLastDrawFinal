using System.Collections.Generic;

public class PowerUpgradeModifiers
{
    public float AttackDamagePercent { get; private set; }
    public float AttackSpeedPercent { get; private set; }
    public float MaxHealthFlat { get; private set; }
    public float MovementSpeedPercent { get; private set; }
    public float AttackRangeFlat { get; private set; }
    public float DamageReductionPercent { get; private set; }

    public void Rebuild(IEnumerable<PowerUpgradeData> upgrades)
    {
        Reset();

        foreach (PowerUpgradeData upgrade in upgrades)
        {
            if (upgrade == null)
                continue;

            switch (upgrade.UpgradeType)
            {
                case PowerUpgradeType.AttackDamagePercent:
                    AttackDamagePercent += upgrade.Amount;
                    break;

                case PowerUpgradeType.AttackSpeedPercent:
                    AttackSpeedPercent += upgrade.Amount;
                    break;

                case PowerUpgradeType.MaxHealthFlat:
                    MaxHealthFlat += upgrade.Amount;
                    break;

                case PowerUpgradeType.MovementSpeedPercent:
                    MovementSpeedPercent += upgrade.Amount;
                    break;

                case PowerUpgradeType.AttackRangeFlat:
                    AttackRangeFlat += upgrade.Amount;
                    break;

                case PowerUpgradeType.DamageReductionPercent:
                    DamageReductionPercent += upgrade.Amount;
                    break;
            }
        }
    }

    public void Reset()
    {
        AttackDamagePercent = 0f;
        AttackSpeedPercent = 0f;
        MaxHealthFlat = 0f;
        MovementSpeedPercent = 0f;
        AttackRangeFlat = 0f;
        DamageReductionPercent = 0f;
    }
}