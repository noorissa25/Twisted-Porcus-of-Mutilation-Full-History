using UnityEngine;

namespace MagiciansForHire.Enemies
{
    // Inside the namespace on purpose: if someone later adds a global class called
    // "Health", these still resolve to ours instead of silently switching.
    using MagiciansForHire.Combat;
    using MagiciansForHire.Systems;

    // The pig monster. A melee attacker that rushes the player and comes in groups.
    // All the shared monster stuff (patrol, hearing, sight, chase, hurt, death) is in MonsterAI,
    // the same code the goop monster uses. This class only adds the pig specific parts:
    //   - When it spots the player it roars and squeals. The squeal is a noise (NoiseSystem),
    //     so every monster close enough comes running. That's how a group of pigs gangs up on the player
    //   - It attacks up close with a bite or a punch (MeleeAttack). The hit only lands if the player
    //     is still in front of it when the animation connects, so the player can dodge
    //   - Each pig picks a random skin so a group doesn't look like clones

    [RequireComponent(typeof(MeleeAttack))]
    public class PigMonsterAI : MonsterAI
    {
        [Header("Pig Attack")]
        [Tooltip("Does the actual hit. Lives on this same object.")]
        [SerializeField] private MeleeAttack melee;

        [Tooltip("Seconds into the bite animation when the bite lands.")]
        [SerializeField, Min(0f)] private float biteHitTime = 0.95f;
        [Tooltip("Total length of the bite (the Pig|Bite clip is 1.6 s).")]
        [SerializeField, Min(0.1f)] private float biteDuration = 1.6f;

        [Tooltip("Seconds into the punch animation when the punch lands.")]
        [SerializeField, Min(0f)] private float punchHitTime = 0.45f;
        [Tooltip("Total length of the punch (the Pig|Punch clip is 1.2 s).")]
        [SerializeField, Min(0.1f)] private float punchDuration = 1.2f;

        [Header("Squeal")]
        [Tooltip("How far (meters) the squeal can be heard when it spots the player. Other monsters in range come to help.")]
        [SerializeField, Min(0f)] private float squealRadius = 15f;

        [Header("Skins")]
        [Tooltip("One of these is picked at random when the pig spawns. Optional.")]
        [SerializeField] private Material[] skins;

        // Must match the parameter names in PigMonster.controller
        private static readonly int BiteParam = Animator.StringToHash("Bite");
        private static readonly int PunchParam = Animator.StringToHash("Punch");
        private static readonly int RoarParam = Animator.StringToHash("Roar");

        // The attack we are doing right now
        private bool isBiting;
        private bool hasHit;

        protected override void Awake()
        {
            base.Awake();

            // If the melee attack wasn't set in the Inspector, look for it on this object
            if (melee == null)
            {
                melee = GetComponent<MeleeAttack>();
            }

            PickRandomSkin();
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

        // Roar and squeal so the other monsters nearby come and help
        protected override void OnSpottedPlayer()
        {
            if (MonsterAnimator != null)
            {
                MonsterAnimator.SetTrigger(RoarParam);
            }

            if (squealRadius > 0f)
            {
                NoiseSystem.Emit(transform.position, squealRadius, gameObject);
            }
        }

        // Pick a bite or a punch at random (50/50)
        protected override void StartAttack()
        {
            hasHit = false;
            isBiting = Random.value < 0.5f;
            melee.StartCooldown();

            if (MonsterAnimator == null)
            {
                return;
            }

            if (isBiting)
            {
                MonsterAnimator.SetTrigger(BiteParam);
            }
            else
            {
                MonsterAnimator.SetTrigger(PunchParam);
            }
        }

        // Deal the damage at the right moment in the animation, then tell MonsterAI we're done
        protected override bool UpdateAttack()
        {
            float hitTime;
            float duration;

            if (isBiting)
            {
                hitTime = biteHitTime;
                duration = biteDuration;
            }
            else
            {
                hitTime = punchHitTime;
                duration = punchDuration;
            }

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

            return TimeInState >= duration;
        }

        private void PickRandomSkin()
        {
            if (skins == null || skins.Length == 0 || BodyRenderer == null)
            {
                return;
            }

            Material skin = skins[Random.Range(0, skins.Length)];
            if (skin != null)
            {
                // Assigning sharedMaterial on this renderer only affects this pig, not the asset.
                BodyRenderer.sharedMaterial = skin;
            }
        }
    }
}
