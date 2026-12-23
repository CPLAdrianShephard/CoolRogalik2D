using System.Collections.Generic;
using UnityEngine;

public enum ItemRarity
{
    Common,
    Rare,
    Legendary
}
public enum ItemKind
{
    Weapon,
    Passive,
    Skill,
    Curse
}
[CreateAssetMenu(menuName = "Roguelike/ItemData")]
public class ItemData : ScriptableObject
{
    public string Title = "New Item";
    public Sprite Icon;
    public ItemRarity Rarity = ItemRarity.Common;
    public ItemKind Kind = ItemKind.Passive;
    public int Weight = 10;
    public float DamageMultiplier = 1f;
    public float FireRateMultiplier = 1f;
    public float MoveSpeedBonus = 0f;
    public int MaxHpBonus = 0;
    public bool AddsBurn = false;
    public int AddsRicochet = 0;
    public int ExtraProjectiles = 0;
    public bool IsCurse = false;
    public float EnemyDamageMultiplier = 1f;
}