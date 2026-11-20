using System;
using UnityEngine;
using UnityEngine.Events;

namespace MagiciansForHire.Combat
{
    // Generic hit points that can work for any monster and it can be reused for a player
    // We can use this to subscribe to a C# event (like damaged, died, healthChanged);
    // We are able to hook sounds or any other type of VFX or UI to the UnityEvents in the Inspector within Unity
    // When we are in "play" mode we can right click the component header for debug actions (like taking damage, kill, reset)

    [DisallowMultipleComponent]
    public class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        [Tooltip("Health::invulnerabilityAfterHit: This is the time (in seconds) after a hit during which further damage is ignored. 0 = every hit counts towards doing damage.")]

        [SerializeField, Min(0f)] private float invulnerabilityAfterHit = 0f;

        // Yash: Added this for the ability for the goop monster to do more damage once it goes down to 25% health
        [Tooltip("Health::lowHealthFraction: This is a fraction of the max health. This can be used for things like: If the monster goes from 100% health to 25%" +
            "health, the monster does 2x the damage.")]
        [SerializeField, Range(0f, 1f)] private float lowHealthFraction = 0.25f;


        [Header("Inspector hooks for things like (sounds, VFX, UI)")]
        public UnityEvent<DamageInfo> onDamaged = new UnityEvent<DamageInfo>();

        // Note: Health changed is a normal C# event. Other scripts that we add can subscribe to it using +=.
        // onHealthChanged is a UnityEvent, we can connect this to functions using the Unity Inspector.
        // Both are triggered when the health changes, but they are mainly uses in different ways
        // The float values are <current health, max health>
        public UnityEvent<float, float> onHealthChanged = new UnityEvent<float, float>();
        public UnityEvent onDied = new UnityEvent();

        // "Damaged" is raised on every hit that removes health (including the final hit that kills the monster/player)
        public event Action<DamageInfo> Damaged;
        // "Died": raised only once, when the health reached zero.
        public event Action<DamageInfo> Died;

        // Raised on damage, heal, and reset
        // Action<current health, max health>
        public event Action<float, float> HealthChanged;

        private float current;
        private float lastHitTime = float.NegativeInfinity;

        // Getters
        public float Current
        {
            get
            {
                return current;
            }
        }
        public float Max
        {
            get
            {
                return maxHealth;
            }
        }

        public float Normalized
        {
            get
            {
                if (maxHealth > 0f)
                {
                    return current / maxHealth;
                }
                else
                {
                    return 0f;
                }
            }
        }

        public bool IsAlive
        {
            get
            {
                return current > 0f;
            }
        }

        public bool IsDead
        {
            get
            {
                return !IsAlive;
            }
        }

        public bool IsLow
        {
            get
            {
                return IsAlive && Normalized <= lowHealthFraction;
            }
        }

        public DamageInfo LastDamage { get; private set; }

        private void Awake()
        {
            current = maxHealth;
        }

        // Taking damage, pass in the DamageInfo struct
        public void TakeDamage(DamageInfo damage)
        {
            if (!IsAlive || damage.Amount <= 0f)
            {
                return;
            }
                
            if (invulnerabilityAfterHit > 0f && Time.time - lastHitTime < invulnerabilityAfterHit)
            {
                return;
            }

            ApplyDamage(damage);
        }

        // Function overloading for when you don't care where the damage came from.
        // Instead of needing to pass in the whole struct, just pass in the damage
        public void TakeDamage(float amount)
        {
            DamageInfo damageInfo = new DamageInfo(amount, transform.position);
            TakeDamage(damageInfo);
        }

        // Call this to heal
        public void Heal(float amount)
        {
            // If the object is dead or super dead (health <= 0), we have nothing to heal, so return.
            if (!IsAlive || amount <= 0f)
            {
                return;
            }
                
            current = Mathf.Min(maxHealth, current + amount);
            RaiseHealthChanged();
        }

        // Function to insta kill. Use this instead of calling TakeDamage to insta kill a player or monster.
        // This ignores invulnerability
        public void Kill(GameObject source = null)
        {
            // Don't do anything if the object is already dead
            if (!IsAlive)
            {
                return;
            }

            ApplyDamage(new DamageInfo(current, transform.position, Vector3.zero, source));
        }

        // Resets health back to full
        public void ResetHealth()
        {
            current = maxHealth;
            lastHitTime = float.NegativeInfinity;
            RaiseHealthChanged();
        }

        // Sets the health of the object
        // Refill is true by default since I'm assuming if you are setting the health,
        // you probably want to also fill the health.
        // If for whatever reason you really don't want to refill the health,
        // call SetMaxHealth(100.0, false);
        public void SetMaxHealth(float value, bool refill = true)
        {
            maxHealth = Mathf.Max(1f, value);

            if (refill)
            {
                current = maxHealth;
            }
            else
            {
                current = Mathf.Min(current, maxHealth);
            }

            RaiseHealthChanged();
        }

        // Apply damage to the object
        private void ApplyDamage(DamageInfo damage)
        {
            // Record the time of hit
            lastHitTime = Time.time;
            
            // Subtract the damage amount from the current health
            // Doing a max here for the case where current - damage.Amount does negative health.
            // So if a player has 10 health and loses 20, instead of -20 it will just be 0.
            current = Mathf.Max(0f, current - damage.Amount);
            Debug.Log($"{gameObject.name} HP: {current}/{maxHealth} | Damage: {damage.Amount}");
            LastDamage = damage;

            RaiseHealthChanged();

            // If the damaged object is not null (has data)
            if (Damaged != null)
            {
                Damaged.Invoke(damage);
            }

            // If the sound/vfx object is not null
            if (onDamaged != null)
            {
                onDamaged.Invoke(damage);
            }

            // If current health is somehow less than 0
            if (current <= 0f)
            {
                if (Died != null)
                {
                    Died.Invoke(damage);
                }

                if (onDied != null)
                {
                    onDied.Invoke();
                }
            }
        }

        private void RaiseHealthChanged()
        {
            if (HealthChanged != null)
            {
                HealthChanged.Invoke(current, maxHealth);
            }

            if (onHealthChanged != null)
            {
                onHealthChanged.Invoke(current, maxHealth);
            }
        }

        // Helpers for debugging. Right click the component header while we are Playing in unity

        [ContextMenu("Debug/Take 25 Damage")]
        private void DebugTakeDamage()
        {
            if (Application.isPlaying)
            {
                TakeDamage(new DamageInfo(25f, transform.position));
            }
        }

        [ContextMenu("Debug/Kill")]
        private void DebugKill()
        {
            if (Application.isPlaying)
            {
                Kill();
            }
        }

        [ContextMenu("Debug/Reset Health")]
        private void DebugReset()
        {
            if (Application.isPlaying)
            {
                ResetHealth();
            }
        }
    }
}
