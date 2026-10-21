using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Base Stats")]
    [SerializeField] private float baseDamage = 100f;
    [SerializeField] private float baseArmor = 100f;

    [Header("Current Permanent Modifiers")]
    [SerializeField] private float damageModifier = 1f;
    [SerializeField] private float armorModifier = 1f;

    public float Damage => baseDamage * (1f + damageModifier);
    public float Armor => armorModifier * (1f + armorModifier);

    public void AddDamageModifier(float percentage)
    {
        damageModifier += percentage / 100f;
    }

    public void AddArmorModifier(float percentage)
    {
        armorModifier += percentage / 100f;
    }
}
