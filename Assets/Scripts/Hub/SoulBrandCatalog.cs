using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoulBrandCatalog", menuName = "Death's Last Draw/Soul Brands/Catalog")]
public class SoulBrandCatalog : ScriptableObject
{
    [SerializeField] private SoulBrandData[] brands;

    public IReadOnlyList<SoulBrandData> Brands => brands;
}