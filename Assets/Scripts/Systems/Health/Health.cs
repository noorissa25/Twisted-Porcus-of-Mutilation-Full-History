using UnityEngine;
using UnityEngine.Events;
using MagiciansForHire.Combat;

// IDamageable lets the player's weapons damage anything with this component
public class Health : MonoBehaviour, IDamageable
{
    [Header("Health")]
    public float maxHealth = 100f;

    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    // YP: For IDamageable. alive until health reaches zero.
    public bool IsAlive
    {
        get
        {
            return !IsDead;
        }
    }

    public UnityEvent onDeath;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    
    public void TakeDamage(float damage)
    {
        if (IsDead || CurrentHealth <= 0)
        {
            return; 
        }

        CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);

        Debug.Log(gameObject.name + " health: " + CurrentHealth + "/" + maxHealth);

        if(CurrentHealth <= 0f)
        {
            IsDead = true;
            onDeath?.Invoke();
            Destroy(gameObject);
        }
    }

    // YP: Overloaded function for IDamageable. This lets weapons pass in the full hit info. Only the amount is used.
    public void TakeDamage(DamageInfo damage)
    {
        TakeDamage(damage.Amount);
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
        {
            return; 
        }

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
    }
}
