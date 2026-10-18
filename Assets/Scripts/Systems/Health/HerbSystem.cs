using UnityEngine;

public class HerbSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerStats playerStats;

    public void UseHerb(HerbType herb)
    {
        switch (herb)
        {
            case HerbType.Blue:
                UseBlueHerb();
                break;

            case HerbType.Red:
                UseRedHerb();
                break;

            case HerbType.Green:
                UseGreenHerb();
                break;

            default:
                Debug.LogWarning("Unknown herb type.");
                break;
        }
    }

    private void UseBlueHerb()
    {
        // +10 HP over 10 seconds
        playerHealth.HealOverTime(10f, 10f);

        // Permanent +15% armor
        playerStats.AddArmorModifier(15f);

        Debug.Log("Blue Herb consumed: +15% Armor.");
    }

    private void UseRedHerb()
    {
        // +50 HP over 30 seconds
        playerHealth.HealOverTime(50f, 30f);

        // Permanent -10% damage
        playerStats.AddDamageModifier(-10f);

        Debug.Log("Red Herb consumed: -10% Damage.");
    }

    private void UseGreenHerb()
    {
        // +90 HP over 60 seconds
        playerHealth.HealOverTime(90f, 60f);

        // Permanent +5% damage
        playerStats.AddDamageModifier(5f);

        // Permanent -8% armor
        playerStats.AddArmorModifier(-8f);

        Debug.Log("Green Herb consumed: +5% Damage, -8% Armor.");
    }
}
