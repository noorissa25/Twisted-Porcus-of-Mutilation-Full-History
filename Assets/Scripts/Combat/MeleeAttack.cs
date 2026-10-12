using UnityEngine;

namespace MagiciansForHire.Combat
{
    // Reusable close range hit (a bite, a punch, a claw swipe...).
    // The AI script plays the animation and calls TryHit() at the moment the hit lands.
    // TryHit() checks the target is STILL close and in front of us at that moment,
    // so the player can dodge by backing off or stepping to the side during the wind up.

    [DisallowMultipleComponent]
    public class MeleeAttack : MonoBehaviour
    {
        [Tooltip("MeleeAttack::damage: Damage done when the hit lands.")]
        [SerializeField, Min(0f)] private float damage = 15f;

        [Tooltip("MeleeAttack::range: How far the hit reaches, from the attacker's center to the target's center (meters).")]
        [SerializeField, Min(0.1f)] private float range = 1.8f;

        [Tooltip("MeleeAttack::hitAngle: The target has to be inside this angle in front of the attacker to get hit.")]
        [SerializeField, Range(1f, 360f)] private float hitAngle = 100f;

        [Tooltip("MeleeAttack::cooldown: Seconds between attacks.")]
        [SerializeField, Min(0f)] private float cooldown = 1.2f;

        // The time when we are allowed to attack again
        private float nextAttackTime;

        // Getters
        public float Range
        {
            get
            {
                return range;
            }
        }

        public float Damage
        {
            get
            {
                return damage;
            }

            set
            {
                damage = Mathf.Max(0f, value);
            }
        }

        public float Cooldown
        {
            get
            {
                return cooldown;
            }

            set
            {
                cooldown = Mathf.Max(0f, value);
            }
        }

        // True once the cooldown is over
        public bool IsReady
        {
            get
            {
                return Time.time >= nextAttackTime;
            }
        }

        // Is a target this far away (meters) close enough to start swinging at?
        public bool IsInRange(float distance)
        {
            return distance <= range;
        }

        // Start the cooldown. Call this when the attack animation starts
        public void StartCooldown()
        {
            nextAttackTime = Time.time + cooldown;
        }

        // Deals damage to the target if it's still close enough and in front of us.
        // Returns true if it hit.
        public bool TryHit(Transform target)
        {
            if (target == null)
            {
                return false;
            }

            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;

            // The target backed off in time
            if (toTarget.magnitude > range)
            {
                return false;
            }

            // The target stepped to the side or behind us
            if (Vector3.Angle(transform.forward, toTarget) > hitAngle * 0.5f)
            {
                return false;
            }

            IDamageable damageable = target.GetComponentInParent<IDamageable>();
            if (damageable == null || !damageable.IsAlive)
            {
                return false;
            }

            Vector3 hitPoint = target.position + Vector3.up;
            damageable.TakeDamage(new DamageInfo(damage, hitPoint, toTarget.normalized, gameObject));
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            // Show how far the hit reaches
            Gizmos.color = new Color(1f, 0.3f, 0.1f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}
