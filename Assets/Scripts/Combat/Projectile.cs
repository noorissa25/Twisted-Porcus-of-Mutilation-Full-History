using UnityEngine;

namespace MagiciansForHire.Combat
{
    using MagiciansForHire.Systems;

    // Anything that gets thrown or shot and flies through the air (the goop ball, the boss's throws, etc.)
    // A ProjectileThrower spawns this and calls Launch(). From there the Rigidbody and gravity move it.
    // When it touches something:
    //   1. If the thing it hit is IDamageable (player, monster, ...), it takes damage
    //   2. An optional impact effect is spawned (splat, sparks, ...)
    //   3. An optional noise is made so nearby monsters come to check it out
    //   4. The projectile destroys itself
    // If it never hits anything it removes itself after a few seconds.

    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public class Projectile : MonoBehaviour
    {
        [Tooltip("Projectile::lifetime: Seconds before it removes itself if it never hits anything.")]
        [SerializeField, Min(0.1f)] private float lifetime = 6f;

        [Tooltip("Projectile::impactEffectPrefab: Optional effect spawned where it hits (like a splat). Can be left empty.")]
        [SerializeField] private GameObject impactEffectPrefab;

        [Tooltip("Projectile::impactEffectLifetime: Seconds before the impact effect gets cleaned up.")]
        [SerializeField, Min(0.1f)] private float impactEffectLifetime = 3f;

        [Tooltip("Projectile::impactNoiseRadius: How far (in meters) the impact can be heard by monsters. 0 = silent.")]
        [SerializeField, Min(0f)] private float impactNoiseRadius = 0f;

        private Rigidbody body;
        private Collider myCollider;

        // These are set by whoever launched it
        private float damage;
        private GameObject owner;

        // Velocity from the last physics step. We need this because by the time
        // OnCollisionEnter runs, the Rigidbody's velocity has already changed from the bounce.
        private Vector3 lastVelocity;

        // Make sure we only hit one thing
        private bool hasHit;

        // Who threw this projectile (can be null)
        public GameObject Owner
        {
            get
            {
                return owner;
            }
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            myCollider = GetComponent<Collider>();
        }

        private void Start()
        {
            // Clean up if it flies off forever
            Destroy(gameObject, lifetime);
        }

        // Called by the ProjectileThrower right after it spawns the projectile
        // velocity: the starting velocity
        // damageAmount: how much damage it does to whatever it hits
        // thrower: who threw it. Used so the victim knows who attacked them
        // ignoreColliders: colliders it should pass through (the thrower's own body)
        public void Launch(Vector3 velocity, float damageAmount, GameObject thrower, Collider[] ignoreColliders)
        {
            damage = damageAmount;
            owner = thrower;

            // Don't let the projectile hit the monster that threw it
            if (myCollider != null && ignoreColliders != null)
            {
                foreach (Collider c in ignoreColliders)
                {
                    if (c != null)
                    {
                        Physics.IgnoreCollision(myCollider, c);
                    }
                }
            }

            body.linearVelocity = velocity;
            lastVelocity = velocity;

            // Point the projectile in the direction it is flying
            if (velocity.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(velocity);
            }
        }

        private void FixedUpdate()
        {
            // Remember how fast we were going before any collision happens
            lastVelocity = body.linearVelocity;
        }

        private void OnCollisionEnter(Collision collision)
        {
            // Only the first thing we touch counts
            if (hasHit)
            {
                return;
            }

            hasHit = true;

            // Find where we hit. If Unity didn't give us a contact point, just use our position
            Vector3 hitPoint = transform.position;
            if (collision.contactCount > 0)
            {
                hitPoint = collision.GetContact(0).point;
            }

            // Hurt whatever we hit, if it can be hurt
            IDamageable target = collision.collider.GetComponentInParent<IDamageable>();
            if (target != null && target.IsAlive)
            {
                Vector3 direction = lastVelocity.normalized;
                target.TakeDamage(new DamageInfo(damage, hitPoint, direction, owner));
            }

            // Spawn the splat / impact effect
            if (impactEffectPrefab != null)
            {
                GameObject effect = Instantiate(impactEffectPrefab, hitPoint, Quaternion.identity);
                Destroy(effect, impactEffectLifetime);
            }

            // Make some noise so nearby monsters come and look
            if (impactNoiseRadius > 0f)
            {
                NoiseSystem.Emit(hitPoint, impactNoiseRadius, owner);
            }

            Destroy(gameObject);
        }
    }
}
