using UnityEngine;

namespace MagiciansForHire.Enemies
{
    using MagiciansForHire.Combat;
    [RequireComponent(typeof(MeleeAttack))]
    [RequireComponent(typeof(ProjectileThrower))]
    public class DrHallowayAI : MonsterAI
    {
        [Header("Boss Attacks")]
        [Tooltip("Close range blade slash. Lives on this same object.")]
        [SerializeField] private MeleeAttack melee;
        [Tooltip("Long range gun shot. Lives on this same object.")]
        [SerializeField] private ProjectileThrower gun;

        [Tooltip("Seconds into the slash animation when the blade hits.")]
        [SerializeField, Min(0f)] private float slashHitTime = 0.7f;
        [Tooltip("Total length of the slash.")]
        [SerializeField, Min(0.1f)] private float slashDuration = 1.25f;

        [Tooltip("Seconds into the shoot animation when the bolt leaves the gun.")]
        [SerializeField, Min(0f)] private float shotFireTime = 0.42f;
        [Tooltip("Total length of the shot.")]
        [SerializeField, Min(0.1f)] private float shotDuration = 1.05f;

        [Header("Enraged (at the damaged look threshold)")]
        [Tooltip("How much faster he moves once enraged.")]
        [SerializeField, Min(1f)] private float enragedSpeedMultiplier = 1.3f;
        [Tooltip("Attack cooldowns get multiplied by this once enraged (0.6 = 40% shorter).")]
        [SerializeField, Range(0.1f, 1f)] private float enragedCooldownMultiplier = 0.6f;
        [Tooltip("The glowing parts of his armour switch to this color once enraged.")]
        [SerializeField, ColorUsage(false, true)] private Color enragedGlowColor = new Color(6f, 0.3f, 0.15f);

        [Header("Fight Pacing (roars and attack warnings)")]
        [Tooltip("Seconds he roars the first time he sees the player. He doesn't attack during it, so the player has time to get ready.")]
        [SerializeField, Min(0f)] private float introRoarDuration = 2.5f;
        [Tooltip("Seconds he roars when he gets enraged at half health. He doesn't attack during it, so the player notices the fight changing.")]
        [SerializeField, Min(0f)] private float rageRoarDuration = 2.5f;
        [Tooltip("Seconds of warning before every slash or shot (he glows and grunts), so the player can dodge. 0 = no warning.")]
        [SerializeField, Min(0f)] private float attackWarningTime = 0.5f;

        // YP: These two needs to match the names on DrHalloway.controller
        private static readonly int SlashParam = Animator.StringToHash("Slash");
        private static readonly int ShootParam = Animator.StringToHash("Shoot");

        // YP: The emission color on the URP Lit materials
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        // YP: The attack we are doing right now
        private bool isSlashing;
        private bool hasHit;
        private bool isEnraged;

        // Roars: he holds still and doesn't attack until this time
        private float roarEndTime;
        private bool hasDoneIntroRoar;

        // Has the slash / shoot animation started yet? (it waits for the warning to finish)
        private bool attackAnimationStarted;

        // Optional. If it's on the boss, the enraged glow goes through it so it works with the hit flash.
        private EnemyHitFeedback hitFeedback;

        // BossFightCues listens to these to play the roar and warning effects.
        // Roared: true = the rage roar at half health, false = the intro roar.
        public event System.Action<bool> Roared;
        // AttackWarned: true = a slash is coming, false = a shot is coming.
        public event System.Action<bool> AttackWarned;

        public bool IsRoaring
        {
            get
            {
                return Time.time < roarEndTime;
            }
        }

        public float IntroRoarDuration
        {
            get
            {
                return introRoarDuration;
            }
        }

        public float RageRoarDuration
        {
            get
            {
                return rageRoarDuration;
            }
        }

        public float AttackWarningTime
        {
            get
            {
                return attackWarningTime;
            }
        }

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

            // YP: Just in case the attacks werent set in the inspector on the unity gui
            if (melee == null)
            {
                melee = GetComponent<MeleeAttack>();
            }

            if (gun == null)
            {
                gun = GetComponent<ProjectileThrower>();
            }

            hitFeedback = GetComponent<EnemyHitFeedback>();
        }

        // The first time he sees the player he roars instead of attacking right away
        protected override void OnSpottedPlayer()
        {
            if (hasDoneIntroRoar)
            {
                return;
            }

            hasDoneIntroRoar = true;
            StartRoar(introRoarDuration, false);
        }

        private void StartRoar(float duration, bool isRageRoar)
        {
            roarEndTime = Time.time + duration;

            if (Roared != null)
            {
                Roared.Invoke(isRageRoar);
            }
        }

        // YP: The monster should slash if the player is close. Or, shoot if they are further away and we have a clear shot.
        protected override bool CanStartAttack(float distanceToPlayer)
        {
            // No attacks in the middle of a roar
            if (IsRoaring)
            {
                return false;
            }

            if (melee.IsInRange(distanceToPlayer))
            {
                return melee.IsReady;
            }

            return gun.IsReady && IsGoodShootingSpot(distanceToPlayer);
        }

        // YP: The boss should stop walking once we are close enough to slash.
        protected override bool ShouldHoldPosition(float distanceToPlayer)
        {
            // He stands still and faces the player while roaring
            if (IsRoaring)
            {
                return true;
            }

            return melee.IsInRange(distanceToPlayer);
        }

        protected override void StartAttack()
        {
            hasHit = false;
            isSlashing = melee.IsInRange(DistanceToPlayer());

            if (isSlashing)
            {
                melee.StartCooldown();
            }

            attackAnimationStarted = false;

            // Warn the player first (BossFightCues does the glow and sound).
            // The animation starts once the warning is over, in UpdateAttack.
            if (attackWarningTime > 0f)
            {
                if (AttackWarned != null)
                {
                    AttackWarned.Invoke(isSlashing);
                }
            }
            else
            {
                StartAttackAnimation();
            }
        }

        private void StartAttackAnimation()
        {
            attackAnimationStarted = true;

            if (MonsterAnimator == null)
            {
                return;
            }

            if (isSlashing)
            {
                MonsterAnimator.SetTrigger(SlashParam);
            }
            else
            {
                MonsterAnimator.SetTrigger(ShootParam);
            }
        }

        // YP: Deal the damage / fire the bolt at the right moment in the animation, then tell MonsterAI that we are done
        protected override bool UpdateAttack()
        {
            float hitTime;
            float duration;

            if (isSlashing)
            {
                hitTime = slashHitTime;
                duration = slashDuration;
            }
            else
            {
                hitTime = shotFireTime;
                duration = shotDuration;
            }

            // yp: Keep turning toward the player until the blade hits or the bolt is fired
            if (!hasHit)
            {
                TurnTowards(Player.position, 240f);
            }

            // Still warning the player, so the attack hasn't started yet
            if (!attackAnimationStarted)
            {
                if (TimeInState < attackWarningTime)
                {
                    return false;
                }

                StartAttackAnimation();
            }

            // Time since the attack animation started (the warning comes before it)
            float attackTime = TimeInState - attackWarningTime;

            if (!hasHit && attackTime >= hitTime)
            {
                hasHit = true;

                if (isSlashing)
                {
                    melee.TryHit(Player);
                }
                else
                {
                    gun.ThrowAt(GetPlayerAimPoint());
                }
            }

            return attackTime >= duration;
        }

        // YP: This should fix the case where if the attack gets cut short (he died, lost the player), clear the trigger so the attack doesn't play later by itself
        protected override void OnAttackEnded()
        {
            if (MonsterAnimator == null)
            {
                return;
            }

            MonsterAnimator.ResetTrigger(SlashParam);
            MonsterAnimator.ResetTrigger(ShootParam);
        }

        // YP: Added a feature where at half health he gets enraged. He has no bloody textures, so his lights turn red instead
        // YPTODO: Test to make sure this works
        protected override void ApplyDamagedLook()
        {
            GlowRed();
            Enrage();
        }

        private void Enrage()
        {
            if (isEnraged)
            {
                return;
            }

            isEnraged = true;

            // Stop and roar so the player sees and hears the fight change
            StartRoar(rageRoarDuration, true);

            MultiplySpeed(enragedSpeedMultiplier);
            melee.Cooldown = melee.Cooldown * enragedCooldownMultiplier;
            gun.Cooldown = gun.Cooldown * enragedCooldownMultiplier;
            Debug.Log($"{name} is enraged!", this);
        }

        // YP: Changes the emission color on every renderer on the boss. A MaterialPropertyBlock only changes this boss, not the material asset.
        private void GlowRed()
        {
            // If the boss has EnemyHitFeedback, it handles the glow, so the hit flash and the red glow don't undo each other
            if (hitFeedback != null)
            {
                hitFeedback.SetRestingGlow(enragedGlowColor);
                return;
            }

            MaterialPropertyBlock block = new MaterialPropertyBlock();

            foreach (Renderer r in GetComponentsInChildren<Renderer>())
            {
                r.GetPropertyBlock(block);
                block.SetColor(EmissionColorId, enragedGlowColor);
                r.SetPropertyBlock(block);
            }
        }

        // YP: Can we hit the player from here? (they are in range and nothing is in the way)
        private bool IsGoodShootingSpot(float distanceToPlayer)
        {
            if (!gun.IsInRange(distanceToPlayer))
            {
                return false;
            }

            return gun.HasClearShot(GetPlayerAimPoint(), Player);
        }
    }
}
