using UnityEngine;

namespace MagiciansForHire.Enemies
{
    // Inside the namespace on purpose: if someone later adds a global class called
    // "Health", these still resolve to ours instead of silently switching.
    using MagiciansForHire.Combat;

    // The goop monster. A ranged attacker that throws its goop ball at the player.
    // All the shared monster stuff (patrol, hearing, sight, chase, hurt, death) is in MonsterAI.
    // This class only handles the goop throw:
    //   - It only attacks from a spot where it can actually hit the player (in range and no shelf in the way)
    //   - Once it's in a good spot it stands still and waits for the throw cooldown, instead of running up to the player
    //   - The ball in its hand gets hidden while the thrown one is flying, then comes back
    // It also rises out of the floor when it spawns (Emerging) and melts into the floor when it dies.

    [RequireComponent(typeof(ProjectileThrower))]
    public class GoopMonsterAI : MonsterAI
    {
        [Header("Goop Throw")]
        [Tooltip("Does the actual throwing. Lives on this same object.")]
        [SerializeField] private ProjectileThrower thrower;
        [Tooltip("The goop ball the monster holds. Hidden while the thrown one is in the air. Optional.")]
        [SerializeField] private Renderer heldBallRenderer;
        [Tooltip("Seconds into the throw animation when the goop ball leaves the hand.")]
        [SerializeField, Min(0f)] private float throwReleaseTime = 0.9f;
        [Tooltip("Total length of the throw (the Goop|Throw clip is ~1.3 s).")]
        [SerializeField, Min(0.1f)] private float throwDuration = 1.3f;

        // Must match the parameter name in GoopMonster.controller
        private static readonly int ThrowParam = Animator.StringToHash("Throw");

        // Did we already let go of the goop ball during this throw?
        private bool hasReleasedThrow;

        protected override void Awake()
        {
            base.Awake();

            // If the thrower wasn't set in the Inspector, look for it on this object
            if (thrower == null)
            {
                thrower = GetComponent<ProjectileThrower>();
            }
        }

        // Throw when we're in a good spot and the throw is off cooldown
        protected override bool CanStartAttack(float distanceToPlayer)
        {
            return IsGoodThrowSpot(distanceToPlayer) && thrower.IsReady;
        }

        // In a good spot but still on cooldown, so stand still and wait.
        // The goop monster is a ranged attacker so it doesn't need to get right up in the player's face.
        protected override bool ShouldHoldPosition(float distanceToPlayer)
        {
            return IsGoodThrowSpot(distanceToPlayer);
        }

        protected override void StartAttack()
        {
            hasReleasedThrow = false;

            if (MonsterAnimator != null)
            {
                MonsterAnimator.SetTrigger(ThrowParam);
            }
        }

        // Faces the player, lets go of the goop ball at the right moment in the animation,
        // then tells MonsterAI it's done once the throw animation is over.
        protected override bool UpdateAttack()
        {
            // Keep facing the player during the wind up, so the throw goes where they are now
            if (!hasReleasedThrow)
            {
                TurnTowards(Player.position, 360f);
            }

            if (!hasReleasedThrow && TimeInState >= throwReleaseTime)
            {
                hasReleasedThrow = true;

                // Hide the ball in the hand, since that's the one being thrown
                SetHeldBallVisible(false);
                thrower.ThrowAt(GetPlayerAimPoint());
            }

            return TimeInState >= throwDuration;
        }

        // If a throw ended or got interrupted (hit, died, lost the player) the goop ball comes back
        protected override void OnAttackEnded()
        {
            SetHeldBallVisible(true);
        }

        // Can we hit the player from here? (they're in range, and nothing like a shelf is in the way)
        private bool IsGoodThrowSpot(float distanceToPlayer)
        {
            if (thrower == null || !thrower.IsInRange(distanceToPlayer))
            {
                return false;
            }

            return thrower.HasClearShot(GetPlayerAimPoint(), Player);
        }

        private void SetHeldBallVisible(bool visible)
        {
            if (heldBallRenderer != null)
            {
                heldBallRenderer.enabled = visible;
            }
        }
    }
}
