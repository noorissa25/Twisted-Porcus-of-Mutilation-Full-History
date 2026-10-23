using UnityEngine;


namespace MagiciansForHire.Enemies
{
    // Inside the namespace on purpose: if someone later adds a global class called
    // "Health", these still resolve to ours instead of silently switching.
    using MagiciansForHire.Combat;
    using MagiciansForHire.Systems;

    [RequireComponent(typeof(MeleeAttack))]
    public class HospitalDwellerAI : MonsterAI
    {
        [Header("Hospital Dweller Attack")]
        [Tooltip("Does the actual hit. Lives on this same object.")]
        [SerializeField] private MeleeAttack melee;

        [Tooltip("Seconds into the hit animation when the attack lands.")]
        [SerializeField, Min(0f)] private float hitTime = 0.45f;

        [Tooltip("Total length of the hit animation")]
        [SerializeField, Min(0.1f)] private float hitDuration = 1.2f;

        private static readonly int AttackTrigger = Animator.StringToHash("Hit 0");
        private bool hasHit;

        protected override void Awake()
        {
            base.Awake();
            // If the melee attack wasn't set in the Inspector, look for it on this object
            if (melee == null)
            {
                melee = GetComponent<MeleeAttack>();
            }
        }

        protected override void StartAttack()
        {
            hasHit = false;
            melee.StartCooldown();

            if (MonsterAnimator != null)
            {
                MonsterAnimator.SetTrigger(AttackTrigger);
            }
        }

        // Attack once the player is close enough and the cooldown is over
        protected override bool CanStartAttack(float distanceToPlayer)
        {
            return melee.IsInRange(distanceToPlayer) && melee.IsReady;
        }

        // Close enough to hit, so stop and face the player while waiting for the cooldown.
        // We use 80% of the reach so it doesn't stop right at the edge, where the player can easily step out of range.
        protected override bool ShouldHoldPosition(float distanceToPlayer)
        {
            return distanceToPlayer <= melee.Range * 0.8f;
        }

        // Deal the damage at the right moment in the animation, then tell MonsterAI we're done
        protected override bool UpdateAttack()
        {
            // Keep turning toward the player until the hit lands
            if (!hasHit)
            {
                TurnTowards(Player.position, 300f);
            }

            if (!hasHit && TimeInState >= hitTime)
            {
                hasHit = true;
                melee.TryHit(Player);
            }

            return TimeInState >= hitDuration;
        }
        
       
    }
}