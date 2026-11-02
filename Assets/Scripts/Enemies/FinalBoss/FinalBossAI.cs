using System.Collections;
using UnityEngine;

namespace MagiciansForHire.Enemies
{
    // Inside the namespace on purpose: if someone later adds a global class called
    // "Health", these still resolve to ours instead of silently switching.
    using MagiciansForHire.Combat;

    // The final boss (the surgeon from the story, waiting in the surgery room).
    // All the shared monster stuff (patrol, hearing, sight, chase, hurt, death) is in MonsterAI,
    // and the attacks reuse the same components as the other monsters:
    //   - Smash: when the player is close, a heavy overhand hit (MeleeAttack, same as the pig monster)
    //   - Throw: when the player is further away, it throws parasite blobs at them (ProjectileThrower, same as the goop monster)
    // Boss only things:
    //   - At half health it gets enraged: it turns bloody, moves faster and attacks more often
    //   - It has no death animation, so it falls over backwards when it dies
    //   - The DropOnDeath component on the same object drops the master key when it dies

    [RequireComponent(typeof(MeleeAttack))]
    [RequireComponent(typeof(ProjectileThrower))]
    public class FinalBossAI : MonsterAI
    {
        [Header("Boss Attacks")]
        [Tooltip("Close range smash. Lives on this same object.")]
        [SerializeField] private MeleeAttack melee;
        [Tooltip("Long range throw. Lives on this same object.")]
        [SerializeField] private ProjectileThrower thrower;

        [Tooltip("Seconds into the smash animation when the hit lands.")]
        [SerializeField, Min(0f)] private float smashHitTime = 0.65f;
        [Tooltip("Total length of the smash.")]
        [SerializeField, Min(0.1f)] private float smashDuration = 1.2f;

        [Tooltip("Seconds into the throw animation when the blob leaves the hand.")]
        [SerializeField, Min(0f)] private float throwReleaseTime = 0.8f;
        [Tooltip("Total length of the throw.")]
        [SerializeField, Min(0.1f)] private float throwDuration = 1.5f;

        [Header("Enraged (at the damaged look threshold)")]
        [Tooltip("How much faster it moves once enraged.")]
        [SerializeField, Min(1f)] private float enragedSpeedMultiplier = 1.35f;
        [Tooltip("Attack cooldowns get multiplied by this once enraged (0.6 = 40% shorter).")]
        [SerializeField, Range(0.1f, 1f)] private float enragedCooldownMultiplier = 0.6f;
        [Tooltip("The boss's normal materials. Each one gets swapped for the bloody material at the same index.")]
        [SerializeField] private Material[] normalMaterials;
        [Tooltip("Bloody versions of the normal materials, in the same order.")]
        [SerializeField] private Material[] bloodyMaterials;

        [Header("Death")]
        [Tooltip("Seconds it takes to fall over when it dies.")]
        [SerializeField, Min(0.1f)] private float fallDuration = 1f;

        // Must match the parameter names in FinalBoss.controller
        private static readonly int SmashParam = Animator.StringToHash("Smash");
        private static readonly int ThrowParam = Animator.StringToHash("Throw");

        // The attack we are doing right now
        private bool isSmashing;
        private bool hasHit;
        private bool isEnraged;

        public bool IsEnraged
        {
            get
            {
                return isEnraged;
            }
        }

        protected override void Awake()
        {
            base.Awake();

            // If the attacks weren't set in the Inspector, look for them on this object
            if (melee == null)
            {
                melee = GetComponent<MeleeAttack>();
            }

            if (thrower == null)
            {
                thrower = GetComponent<ProjectileThrower>();
            }
        }

        // YP: Smash if the player is close. Throw if they are further away and we have a clear shot.
        protected override bool CanStartAttack(float distanceToPlayer)
        {
            if (melee.IsInRange(distanceToPlayer))
            {
                return melee.IsReady;
            }

            return thrower.IsReady && IsGoodThrowSpot(distanceToPlayer);
        }

        // YP: Only stop walking once it is close enough to smash. Otherwise the boss keeps walking at the player between throws.
        protected override bool ShouldHoldPosition(float distanceToPlayer)
        {
            return melee.IsInRange(distanceToPlayer);
        }

        protected override void StartAttack()
        {
            hasHit = false;
            isSmashing = melee.IsInRange(DistanceToPlayer());

            if (isSmashing)
            {
                melee.StartCooldown();
            }

            if (MonsterAnimator == null)
            {
                return;
            }

            if (isSmashing)
            {
                MonsterAnimator.SetTrigger(SmashParam);
            }
            else
            {
                MonsterAnimator.SetTrigger(ThrowParam);
            }
        }

        // YP: Deal the damage / throw at the right moment in the animation, then tell MonsterAI we're done
        protected override bool UpdateAttack()
        {
            float hitTime;
            float duration;

            if (isSmashing)
            {
                hitTime = smashHitTime;
                duration = smashDuration;
            }
            else
            {
                hitTime = throwReleaseTime;
                duration = throwDuration;
            }

            // YP: Keep turning toward the player until the hit lands or the blob is thrown
            if (!hasHit)
            {
                TurnTowards(Player.position, 240f);
            }

            if (!hasHit && TimeInState >= hitTime)
            {
                hasHit = true;

                if (isSmashing)
                {
                    melee.TryHit(Player);
                }
                else
                {
                    thrower.ThrowAt(GetPlayerAimPoint());
                }
            }

            return TimeInState >= duration;
        }

        // YP: At half health the boss turns bloody and gets enraged
        protected override void ApplyDamagedLook()
        {
            SwapToBloodyMaterials();
            Enrage();
        }

        // YP: It doesnt come with a death animation so I make it fall over backwards instead
        protected override void PlayDeathAnimation()
        {
            StartCoroutine(FallOver());
        }

        private void Enrage()
        {
            if (isEnraged)
            {
                return;
            }

            isEnraged = true;
            MultiplySpeed(enragedSpeedMultiplier);
            melee.Cooldown = melee.Cooldown * enragedCooldownMultiplier;
            thrower.Cooldown = thrower.Cooldown * enragedCooldownMultiplier;
            Debug.Log($"{name} is enraged!", this);
        }

        // YP: Goes through every renderer on the boss and swaps each normal material for its bloody version
        private void SwapToBloodyMaterials()
        {
            if (normalMaterials == null || bloodyMaterials == null)
            {
                return;
            }

            foreach (Renderer r in GetComponentsInChildren<Renderer>())
            {
                Material[] materials = r.sharedMaterials;

                for (int i = 0; i < materials.Length; i++)
                {
                    for (int j = 0; j < normalMaterials.Length && j < bloodyMaterials.Length; j++)
                    {
                        if (materials[i] == normalMaterials[j])
                        {
                            materials[i] = bloodyMaterials[j];
                        }
                    }
                }

                // YP: Assigning sharedMaterials on this renderer only affects this boss, not the asset.
                r.sharedMaterials = materials;
            }
        }

        // YP: Freezes the animation and tips the model over backwards which makes it start pivoting on its feet
        private IEnumerator FallOver()
        {
            if (MonsterAnimator == null)
            {
                yield break;
            }

            Transform model = MonsterAnimator.transform;
            MonsterAnimator.enabled = false;

            Quaternion start = model.localRotation;
            Quaternion end = start * Quaternion.Euler(-90f, 0f, 0f);

            for (float t = 0f; t < fallDuration; t += Time.deltaTime)
            {
                // t * t makes it start slow and speed up, like it's falling
                float progress = t / fallDuration;
                model.localRotation = Quaternion.Slerp(start, end, progress * progress);
                yield return null;
            }

            model.localRotation = end;
        }

        // YP: Can we hit the player from here? (they are in range and nothing is in the way)
        private bool IsGoodThrowSpot(float distanceToPlayer)
        {
            if (!thrower.IsInRange(distanceToPlayer))
            {
                return false;
            }

            return thrower.HasClearShot(GetPlayerAimPoint(), Player);
        }
    }
}
