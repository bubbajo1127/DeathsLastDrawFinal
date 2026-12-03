using UnityEngine;

public enum SoulBrandEffect
{
    MaxHealth,
    AttackDamage,
    AttackSpeed,
    MovementSpeed,
    DamageReduction,
    RoomClearHealing
}

[CreateAssetMenu(fileName = "SoulBrand", menuName = "Death's Last Draw/Soul Brands/Soul Brand")]
public class SoulBrandData : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string brandId;
    [SerializeField] private string brandName;
    [SerializeField, TextArea] private string description;
    [SerializeField] private Sprite icon;

    [Header("Purchase")]
    [SerializeField, Min(1)] private int goldCost;

    [Header("Effect")]
    [SerializeField] private SoulBrandEffect effect;
    [SerializeField, Min(0f)] private float effectAmount;

    public string BrandId => brandId;
    public string BrandName => brandName;
    public string Description => description;
    public Sprite Icon => icon;

    public int GoldCost => goldCost;

    public SoulBrandEffect Effect => effect;
    public float EffectAmount => effectAmount;
}