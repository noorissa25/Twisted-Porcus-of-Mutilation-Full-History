using UnityEngine;

namespace MagiciansForHire.Combat
{
    // Reusable "throw something at a target" ability.
    // Add this to any monster (or the player) and call ThrowAt(position).
    // It spawns the projectile prefab at the throw point and launches it in an arc,
    // so it comes down on the target position (gravity is taken into account).
    // The AI script decides WHEN to throw (animation timing, range, line of sight).
    // This class only handles HOW to throw (spawning, aiming, damage, cooldown).

    [DisallowMultipleComponent]
    public class ProjectileThrower : MonoBehaviour
    {
        [Header("Projectile")]
        [Tooltip("ProjectileThrower::projectilePrefab: What gets thrown. The prefab needs a Projectile component.")]
        [SerializeField] private Projectile projectilePrefab;

        [Tooltip("ProjectileThrower::throwPoint: Where the projectile spawns. For monsters, use an empty child placed where the hand is when it lets go. Uses this object's position + 1 m if empty.")]
        [SerializeField] private Transform throwPoint;

        [Tooltip("ProjectileThrower::damage: Damage done to whatever the projectile hits.")]
        [SerializeField, Min(0f)] private float damage = 15f;

        [Tooltip("ProjectileThrower::throwSpeed: Horizontal speed in m/s. Lower = slower and higher arc, easier to dodge.")]
        [SerializeField, Min(1f)] private float throwSpeed = 12f;

        [Header("Range / Timing")]
        [Tooltip("ProjectileThrower::minRange: Won't throw at targets closer than this (meters).")]
        [SerializeField, Min(0f)] private float minRange = 2f;

        [Tooltip("ProjectileThrower::maxRange: Won't throw at targets further than this (meters).")]
        [SerializeField, Min(0f)] private float maxRange = 14f;

        [Tooltip("ProjectileThrower::cooldown: Seconds between throws.")]
        [SerializeField, Min(0f)] private float cooldown = 3f;

        [Header("Clear shot check")]
        [Tooltip("ProjectileThrower::clearShotRadius: About how big the projectile is. Used to check nothing is in the way before throwing.")]
        [SerializeField, Min(0.01f)] private float clearShotRadius = 0.15f;

        // The time when we are allowed to throw again
        private float nextThrowTime;

        // The thrower's own colliders, so its projectiles don't hit itself
        private Collider[] ownColliders;

        // Getters
        public float MinRange
        {
            get
            {
                return minRange;
            }
        }

        public float MaxRange
        {
            get
            {
                return maxRange;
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
                return Time.time >= nextThrowTime;
            }
        }

        private void Awake()
        {
            ownColliders = GetComponentsInChildren<Collider>();
        }

        // Is a target this far away (meters) something we can throw at?
        public bool IsInRange(float distance)
        {
            return distance >= minRange && distance <= maxRange;
        }

        // Where the projectile will spawn from
        public Vector3 GetThrowPosition()
        {
            if (throwPoint != null)
            {
                return throwPoint.position;
            }

            return transform.position + Vector3.up;
        }

        // Checks if a straight line from the throw point to the target is free of walls, shelves, etc.
        // The real throw is a small arc, but a straight line is close enough to know if something is in the way.
        // target: the object we're throwing at, so hitting it doesn't count as "blocked"
        public bool HasClearShot(Vector3 targetPosition, Transform target)
        {
            Vector3 start = GetThrowPosition();
            Vector3 toTarget = targetPosition - start;
            float distance = toTarget.magnitude;
            if (distance < 0.01f)
            {
                return true;
            }

            RaycastHit[] hits = Physics.SphereCastAll(start, clearShotRadius, toTarget / distance, distance, ~0, QueryTriggerInteraction.Ignore);
            foreach (RaycastHit hit in hits)
            {
                // Our own body doesn't count
                if (hit.transform.IsChildOf(transform))
                {
                    continue;
                }

                // Hitting the target is the whole point
                if (target != null && hit.transform.IsChildOf(target))
                {
                    continue;
                }

                // Something else is in the way
                return false;
            }

            return true;
        }

        // Throw the projectile so it lands on targetPosition.
        // Returns the projectile that was spawned, or null if nothing was thrown.
        public Projectile ThrowAt(Vector3 targetPosition)
        {
            if (projectilePrefab == null)
            {
                Debug.LogWarning($"{name} has a ProjectileThrower but no projectile prefab assigned.", this);
                return null;
            }

            Vector3 start = GetThrowPosition();
            Vector3 velocity = CalculateThrowVelocity(start, targetPosition);

            Projectile projectile = Instantiate(projectilePrefab, start, Quaternion.identity);
            projectile.Launch(velocity, damage, gameObject, ownColliders);

            // Start the cooldown
            nextThrowTime = Time.time + cooldown;
            return projectile;
        }

        // Works out the starting velocity so the projectile lands on the target.
        //   1. Time in the air = horizontal distance / throwSpeed
        //   2. The horizontal velocity just has to cover that distance in that time
        //   3. The vertical velocity has to make up for gravity pulling it down the whole time.
        //      From physics: height = vy * t + 0.5 * g * t^2, so vy = (height - 0.5 * g * t^2) / t
        private Vector3 CalculateThrowVelocity(Vector3 start, Vector3 target)
        {
            Vector3 toTarget = target - start;

            // Only the horizontal part (ignore height for now)
            Vector3 flat = new Vector3(toTarget.x, 0f, toTarget.z);

            // Don't let the flight time get too tiny if the target is right next to us
            float flightTime = Mathf.Max(0.25f, flat.magnitude / throwSpeed);

            Vector3 velocity = flat / flightTime;

            // Physics.gravity.y is negative (-9.81), so this adds upward speed to fight gravity
            velocity.y = (toTarget.y - 0.5f * Physics.gravity.y * flightTime * flightTime) / flightTime;

            return velocity;
        }

        private void OnDrawGizmosSelected()
        {
            // Show the throw range: red = too close, orange = max range
            Gizmos.color = new Color(1f, 0.6f, 0f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, maxRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, minRange);
        }
    }
}
