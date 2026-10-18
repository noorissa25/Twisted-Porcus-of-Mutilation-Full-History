using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;

    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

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

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
        {
            return; 
        }

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
    }
}
