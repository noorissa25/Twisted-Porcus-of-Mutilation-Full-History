using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace MagiciansForHire.Enemies
{
    // Inside the namespace on purpose: if someone later adds a global class called
    // "Health", these still resolve to ours instead of silently switching.
    using MagiciansForHire.Combat;
    using MagiciansForHire.Systems;

    // Base class for every monster (goop monster, pig monster, final boss).
    // This started out as GoopMonsterAI. I moved everything that wasn't goop specific in here
    // so the pig monster and the final boss can reuse it. Each monster script now only has to
    // say how it ATTACKS. Patrolling, hearing, seeing, chasing, getting hurt and dying are all here.
    //
    // These are the states:
    //   Emerging: rises out of the floor when spawned (only if the animator has an "Emerge" state)
    //   Idle: stands around for a few seconds
    //   Patrol: walks to the next waypoint, or a random spot near home if it has no waypoints
    //   Investigate: runs toward a noise (using the NoiseSystem) or toward whoever just hurt it
    //   Search: looks around where the noise was, then goes back to patrolling
    //   Alerted: it just spotted the player. Stops for a moment (to roar, etc.) before the chase
    //   Chase: runs after the player until it can attack
    //   Attack: the monster's own attack. The child class decides what that is
    //   Hurt: flinches and turns toward the attacker
    //   Dead: death animation, then sinks into the floor
    //
    // To make a new monster:
    //   1. Make a class that inherits from MonsterAI
    //   2. Override CanStartAttack(), StartAttack() and UpdateAttack()
    //   3. Optional: override OnSpottedPlayer(), ShouldHoldPosition(), OnAttackEnded(),
    //      ApplyDamagedLook() and PlayDeathAnimation() if the monster needs something special

    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Health))]
    [DisallowMultipleComponent]
    public abstract class MonsterAI : MonoBehaviour, INoiseListener
    {
        public enum State { Emerging, Idle, Patrol, Investigate, Search, Alerted, Chase, Attack, Hurt, Dead }

        [Header("References")]
        [Tooltip("Animator on the model child. Found automatically if empty.")]
        [SerializeField] private Animator animator;

        [Header("Movement (m/s)")]
        [Tooltip("Should match the walk clip's stride at the model's scale, so the feet don't slide.")]
        [SerializeField, Min(0.1f)] private float walkSpeed = 1.6f;
        [Tooltip("Should match the run clip's stride at the model's scale.")]
        [SerializeField, Min(0.1f)] private float runSpeed = 3.3f;

        [Header("Patrol")]
        [Tooltip("Optional patrol route. Leave empty and it wanders around where it spawned.")]
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private bool randomWaypointOrder = false;
        [Tooltip("Wandering (no waypoints): how far from home it roams. Paths longer than 2x this are rejected, which keeps it in its room.")]
        [SerializeField, Min(1f)] private float wanderRadius = 7f;
        [Tooltip("Seconds it stands still between patrol points (random between X and Y).")]
        [SerializeField] private Vector2 idleTimeRange = new Vector2(2f, 5f);

        [Header("Hearing / Investigate")]
        [Tooltip("Scales every noise's radius. Above 1 = keener hearing.")]
        [SerializeField, Min(0f)] private float hearingMultiplier = 1f;
        [Tooltip("Seconds spent looking around where the noise was before going back to patrol.")]
        [SerializeField, Min(0f)] private float searchDuration = 5f;
        [Tooltip("If it's hit and doesn't know who did it, it assumes the attacker is this far back along the shot.")]
        [SerializeField, Min(1f)] private float unknownAttackerDistance = 6f;

        [Header("Sight / Chase")]
        [Tooltip("How far away it can see the player (meters).")]
        [SerializeField, Min(0f)] private float sightRange = 14f;
        [Tooltip("How far it can see the player when the player's lights are off (uses PlayerLightManager if the scene has one).")]
        [SerializeField, Min(0f)] private float darkSightRange = 5f;
        [Tooltip("Field of view in degrees. The player has to be inside this cone in front of the monster to be seen.")]
        [SerializeField, Range(10f, 360f)] private float sightAngle = 140f;
        [Tooltip("If the player is this close it notices them even from behind.")]
        [SerializeField, Min(0f)] private float closeSenseRange = 2.5f;
        [Tooltip("Seconds it keeps chasing after losing sight of the player. Then it searches where it last saw them.")]
        [SerializeField, Min(0f)] private float loseSightTime = 3f;
        [Tooltip("Layers that block the monster's view (walls, doors...).")]
        [SerializeField] private LayerMask sightBlockers = ~0;
        [Tooltip("Seconds it stops when it first spots the player (for a roar or similar). 0 = chase right away.")]
        [SerializeField, Min(0f)] private float alertDuration = 0f;

        [Header("Spawn / Hurt / Death")]
        [Tooltip("Play the rise-out-of-the-floor animation when spawned. Needs an \"Emerge\" state in the animator.")]
        [SerializeField] private bool emergeOnSpawn = true;
        [SerializeField, Min(0f)] private float emergeDuration = 2f;
        [Tooltip("Chance (0 to 1) that a hit makes it flinch. 1 = every hit, 0 = never (it just keeps going).")]
        [SerializeField, Range(0f, 1f)] private float flinchChance = 1f;
        [Tooltip("How long a hit staggers it.")]
        [SerializeField, Min(0f)] private float hurtStunDuration = 1f;
        [Tooltip("Seconds the corpse stays before sinking into the floor. 0 = never removed.")]
        [SerializeField, Min(0f)] private float corpseLifetime = 8f;

        [Header("Damaged look")]
        [Tooltip("Swapped onto the body once health drops to the threshold. Optional.")]
        [SerializeField] private Material damagedMaterial;
        [SerializeField, Range(0f, 1f)] private float damagedLookThreshold = 0.5f;
        [SerializeField] private Renderer bodyRenderer;

        [Header("Debug")]
        [SerializeField] private bool logStateChanges = false;

        // Every monster's animator controller needs these parameters
        private static readonly int SpeedParam = Animator.StringToHash("Speed");
        private static readonly int HitParam = Animator.StringToHash("Hit");
        private static readonly int DeadParam = Animator.StringToHash("Dead");
        private static readonly int EmergeState = Animator.StringToHash("Emerge");

        private const float ArriveTolerance = 0.25f;
        private const float StuckTimeout = 2.5f;

        // Aim at the player's chest instead of their feet
        private const float PlayerChestHeight = 1.1f;

        // Where the monster's eyes are, used for line of sight
        private const float EyeHeight = 1.7f;

        // How often (seconds) we look for the player object again if we don't have one yet
        private const float PlayerSearchInterval = 1f;

        // How often (seconds) the chase path is recalculated. Every frame would be wasteful
        private const float ChaseRepathInterval = 0.25f;

        private NavMeshAgent agent;
        private Health health;
        private Collider[] colliders;
        private NavMeshPath scratchPath;

        private State state = State.Idle;
        private float timeInState;
        private float idleDuration;
        private float stuckTimer;
        private float searchBaseYaw;

        private Vector3 homePosition;
        private bool homeAssigned;
        private int waypointIndex = -1;
        private Vector3 threatPosition;
        private bool hasThreat;
        private bool damagedLookApplied;

        // The player we are hunting. Found using the "Player" tag
        private Transform player;
        private IDamageable playerDamageable;
        private float nextPlayerSearchTime;
        private Vector3 lastKnownPlayerPosition;
        private float timeSinceSawPlayer;
        private float nextRepathTime;

        // Getters
        public State CurrentState
        {
            get
            {
                return state;
            }
        }

        public Health Health
        {
            get
            {
                return health;
            }
        }

        public bool IsDead
        {
            get
            {
                return state == State.Dead;
            }
        }

        // This is the center of the area the monster should wander. Defaults to its spawn point.
        public Vector3 HomePosition
        {
            get
            {
                // return the saved home position
                return homePosition;
            }

            set
            {
                // Save the new home position
                homePosition = value;

                // we have assigned a home position
                homeAssigned = true;
            }
        }

        // These are for the child classes (GoopMonsterAI, PigMonsterAI, FinalBossAI)
        protected Animator MonsterAnimator
        {
            get
            {
                return animator;
            }
        }

        protected Transform Player
        {
            get
            {
                return player;
            }
        }

        // Seconds since the current state started (like how far into the attack we are)
        protected float TimeInState
        {
            get
            {
                return timeInState;
            }
        }

        protected Renderer BodyRenderer
        {
            get
            {
                return bodyRenderer;
            }
        }

        public void SetWaypoints(Transform[] route, bool randomOrder = false)
        {
            waypoints = route;
            randomWaypointOrder = randomOrder;
            waypointIndex = -1;
        }

        // ----- Things each monster has to fill in -----

        // Should the monster attack right now? It can already see the player when this is called.
        protected abstract bool CanStartAttack(float distanceToPlayer);

        // Start the attack (play the animation, pick which attack, etc.)
        protected abstract void StartAttack();

        // Called every frame while attacking. Return true when the attack is finished.
        protected abstract bool UpdateAttack();

        // ----- Things each monster CAN change -----

        // Should the monster stop walking and wait here? (like when it's waiting for an attack cooldown)
        // By default it stops once it's right next to the player.
        protected virtual bool ShouldHoldPosition(float distanceToPlayer)
        {
            return distanceToPlayer <= 1.5f;
        }

        // Called once when the monster first spots the player (roar, alert friends, etc.)
        protected virtual void OnSpottedPlayer()
        {
        }

        // Called when an attack is over, or got interrupted (hit, died, lost the player)
        protected virtual void OnAttackEnded()
        {
        }

        // Called once when health drops to the damaged threshold. By default it swaps in the damaged material.
        protected virtual void ApplyDamagedLook()
        {
            if (damagedMaterial == null || bodyRenderer == null)
            {
                return;
            }

            // Assigning sharedMaterial on this renderer only affects this monster, not the asset.
            bodyRenderer.sharedMaterial = damagedMaterial;
        }

        // By default this plays the "Dead" animation. A monster with no death animation can do something else.
        protected virtual void PlayDeathAnimation()
        {
            if (animator != null)
            {
                animator.ResetTrigger(HitParam);
                animator.SetFloat(SpeedParam, 0f);
                animator.SetBool(DeadParam, true);
            }
        }

        // ----- Unity functions -----

        protected virtual void Awake()
        {
            agent = GetComponent<NavMeshAgent>();

            // Get the monster health
            health = GetComponent<Health>();

            // Get all colliders and children
            colliders = GetComponentsInChildren<Collider>();

            // If there is an animator, get it
            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }

            // path for the nav mesh calculations
            scratchPath = new NavMeshPath();
        }

        protected virtual void OnEnable()
        {
            // Listen for damage and death events
            health.Damaged += OnDamaged;
            health.Died += OnDied;

            // Register the monster with the noise system if the monster is alive
            if (state != State.Dead)
            {
                NoiseSystem.Register(this);
            }
        }

        protected virtual void OnDisable()
        {
            // stop listening for damage and death events
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;

            // remove this enemy from the noise system
            NoiseSystem.Unregister(this);
        }

        protected virtual void Start()
        {
            if (!agent.isOnNavMesh && NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 3f, agent.areaMask))
            {
                agent.Warp(hit.position);
            }
                
            if (!agent.isOnNavMesh)
            {
                Debug.LogWarning($"{name} isn't on a NavMesh, so it can't move. Bake one (the  scene has a 'NavMesh' object for this).", this);
            }

            if (!homeAssigned)
            {
                homePosition = transform.position;
            }

            if (emergeOnSpawn)
            {
                EnterEmerging();
            }
                
            else
            {
                EnterIdle();
            }
        }
        

        // Main state machine for the monster
        protected virtual void Update()
        {
            // base case for if the monster is dead
            if (state == State.Dead)
            {
                return;
            }

            timeInState += Time.deltaTime;
            UpdateAnimatorSpeed();

            if (!agent.isOnNavMesh)
            {
                return;
            }

            FindPlayerIfNeeded();

            // While it's calm (idle, patrolling, investigating, searching) it keeps an eye out for the player.
            // Spotting the player beats everything else it was doing.
            if (IsCalm() && CanSeePlayer())
            {
                EnterAlerted();
            }

            switch (state)
            {
                case State.Emerging:
                    if (timeInState >= emergeDuration)
                    {
                        ResumeAfterInterruption();
                    }
                    break;

                case State.Idle:
                    if (timeInState >= idleDuration)
                    {
                        EnterPatrol();
                    }
                    break;

                case State.Patrol:
                    if (HasArrived() || IsStuck())
                    {
                        EnterIdle();
                    }
                    break;

                case State.Investigate:
                    if (HasArrived() || IsStuck())
                    {
                        EnterSearch();
                    }
                    break;

                case State.Search:
                    LookAround();
                    if (timeInState >= searchDuration)
                    {
                        EnterIdle();
                    }
                    break;

                case State.Alerted:
                    if (player != null)
                    {
                        TurnTowards(player.position, 360f);
                    }
                    if (timeInState >= alertDuration)
                    {
                        EnterChase();
                    }
                    break;

                case State.Chase:
                    UpdateChase();
                    break;

                case State.Attack:
                    UpdateAttackState();
                    break;

                case State.Hurt:
                    if (hasThreat)
                    {
                        TurnTowards(threatPosition, 240f);
                    }   
                    if (timeInState >= hurtStunDuration)
                    {
                        ResumeAfterInterruption();
                    }
                    break;
            }
        }

        /// <summary>Run to a position and search around it. Returns false if it can't go right now.</summary>
        // Run to a position and search around the position. If it can't go now, it returns false
        public bool Investigate(Vector3 position)
        {
            if (state == State.Dead || state == State.Emerging || !agent.isOnNavMesh)
            {
                return false;
            }
                
            if (!NavMesh.SamplePosition(position, out NavMeshHit hit, 4f, agent.areaMask))
            {
                return false;
            }

            SetState(State.Investigate);
            MoveTo(hit.position, runSpeed);
            return true;
        }

        // This is called by NoiseSystem for every noise
        // If a noise is too far away, it gets ignored
        public void OnNoiseHeard(NoiseEvent noise)
        {
            if (state == State.Dead || noise.Source == gameObject)
            {
                return;
            }

            // Already fighting the player, so noises don't matter right now
            if (state == State.Alerted || state == State.Chase || state == State.Attack)
            {
                return;
            }

            float range = noise.Radius * hearingMultiplier;
            if ((noise.Position - transform.position).sqrMagnitude > range * range)
            {
                return;
            }
                

            if (state == State.Emerging || state == State.Hurt)
            {
                // Monster is current busy
                // Check it out as soon as it is free again
                // This is so we dont overlap animations
                threatPosition = noise.Position;
                hasThreat = true;
                return;
            }

            Investigate(noise.Position);
        }


        private void OnDamaged(DamageInfo damage)
        {
            if (state == State.Dead || health.IsDead)
            {
                // If it's dead we let onDied handle that
                return; 
            }

            RememberThreat(damage);
            ApplyDamagedLookIfNeeded();

            // It can't be taking damage while it's still climbing out of the floor.
            if (state == State.Emerging)
            {
                return;
            }

            if (RollFlinch())
            {
                EnterHurt();
                return;
            }

            // It shrugged off the hit. If it wasn't already fighting, go after whoever hit it
            if (IsCalm())
            {
                ResumeAfterInterruption();
            }
        }

        private void OnDied(DamageInfo damage)
        {
            EnterDead();
        }

        private void RememberThreat(DamageInfo damage)
        {
            if (damage.Source != null && damage.Source != gameObject)
            {
                threatPosition = damage.Source.transform.position;
                hasThreat = true;
            }
            else if (damage.Direction.sqrMagnitude > 0.0001f)
            {
                threatPosition = transform.position - damage.Direction.normalized * unknownAttackerDistance;
                hasThreat = true;
            }
        }

        private void ApplyDamagedLookIfNeeded()
        {
            if (damagedLookApplied)
            {
                return;
            }
                
            if (health.Normalized > damagedLookThreshold)
            {
                return;
            }

            damagedLookApplied = true;
            ApplyDamagedLook();
        }

        // Does this hit make it flinch?
        private bool RollFlinch()
        {
            if (flinchChance <= 0f)
            {
                return false;
            }

            if (flinchChance >= 1f)
            {
                return true;
            }

            return Random.value < flinchChance;
        }

        private void SetState(State next)
        {
            if (logStateChanges && next != state)
            {
                Debug.Log($"{name}: {state} -> {next}", this);
            }

            // Let the monster clean up if an attack ended or got interrupted
            if (state == State.Attack && next != State.Attack)
            {
                OnAttackEnded();
            }

            state = next;
            timeInState = 0f;
            stuckTimer = 0f;
        }

        private void EnterEmerging()
        {
            SetState(State.Emerging);
            StopMoving();

            if (animator != null && animator.HasState(0, EmergeState))
            {
                animator.Play(EmergeState, 0, 0f);
            }
            
            else
            {
                timeInState = emergeDuration; // no emerge animation available so we skip straight on
            }
                
        }

        private void EnterIdle()
        {
            SetState(State.Idle);
            StopMoving();
            idleDuration = Random.Range(Mathf.Min(idleTimeRange.x, idleTimeRange.y), Mathf.Max(idleTimeRange.x, idleTimeRange.y));
        }

        private void EnterPatrol()
        {
            if (TryGetPatrolPoint(out Vector3 point))
            {
                SetState(State.Patrol);
                MoveTo(point, walkSpeed);
            }
            else
            {
                EnterIdle(); // nowhere valid right now. We wait and try again
            }
        }

        private void EnterSearch()
        {
            SetState(State.Search);
            StopMoving();
            searchBaseYaw = transform.eulerAngles.y;
        }

        private void EnterAlerted()
        {
            SetState(State.Alerted);
            StopMoving();
            lastKnownPlayerPosition = player.position;
            OnSpottedPlayer();

            // No pause wanted, so go straight to the chase
            if (alertDuration <= 0f)
            {
                EnterChase();
            }
        }

        private void EnterChase()
        {
            SetState(State.Chase);
            if (player != null)
            {
                lastKnownPlayerPosition = player.position;
            }
            timeSinceSawPlayer = 0f;

            // Force a new path right away
            nextRepathTime = 0f;
        }

        private void EnterAttack()
        {
            SetState(State.Attack);
            StopMoving();
            StartAttack();
        }

        private void EnterHurt()
        {
            SetState(State.Hurt);
            StopMoving();
            if (animator != null)
            {
                animator.SetTrigger(HitParam);
            }
        }

        private void EnterDead()
        {
            SetState(State.Dead);
            NoiseSystem.Unregister(this);
            StopMoving();
            agent.enabled = false;

            foreach (Collider c in colliders)
            {
                if (c != null)
                {
                    c.enabled = false;
                }
            }
                
            ApplyDamagedLookIfNeeded();
            PlayDeathAnimation();

            if (corpseLifetime > 0f)
            {
                StartCoroutine(SinkIntoFloor());
            }
        }

        // After emerging, flinching or shrugging off a hit, go after the player if we can see them.
        // Otherwise go check the last threat. Otherwise we can just carry on
        private void ResumeAfterInterruption()
        {
            if (CanSeePlayer())
            {
                EnterChase();
                return;
            }

            if (hasThreat)
            {
                hasThreat = false;
                if (Investigate(threatPosition))
                {
                    return;
                }
            }
            EnterIdle();
        }

        // Runs toward the player. Once it's close enough (and its attack is ready) it attacks.
        // If it loses sight of the player for too long, it goes to search where it last saw them.
        private void UpdateChase()
        {
            if (player == null || !IsPlayerAlive())
            {
                EnterIdle();
                return;
            }

            float distance = DistanceToPlayer();
            bool canSee = CanSeePlayer();

            if (canSee)
            {
                lastKnownPlayerPosition = player.position;
                timeSinceSawPlayer = 0f;
            }
            else
            {
                timeSinceSawPlayer += Time.deltaTime;
                if (timeSinceSawPlayer >= loseSightTime)
                {
                    // Lost them. Go look where we last saw them
                    if (!Investigate(lastKnownPlayerPosition))
                    {
                        EnterIdle();
                    }
                    return;
                }
            }

            // The monster decides if it's time to attack
            if (canSee && CanStartAttack(distance))
            {
                EnterAttack();
                return;
            }

            // Close enough, so stand still, face the player and wait for the attack to be ready
            if (canSee && ShouldHoldPosition(distance))
            {
                StopMoving();
                TurnTowards(player.position, 360f);
                return;
            }

            // Otherwise keep running toward where the player is (or was last seen)
            if (Time.time >= nextRepathTime)
            {
                MoveTo(lastKnownPlayerPosition, runSpeed);
                nextRepathTime = Time.time + ChaseRepathInterval;
            }
        }

        // The child class runs its attack. Once it says it's done, we go back to chasing.
        private void UpdateAttackState()
        {
            if (player == null || !IsPlayerAlive())
            {
                EnterIdle();
                return;
            }

            bool finished = UpdateAttack();
            if (finished)
            {
                EnterChase();
            }
        }

        private IEnumerator SinkIntoFloor()
        {
            yield return new WaitForSeconds(corpseLifetime);

            const float sinkTime = 3f;
            const float sinkDepth = 2.5f;
            Vector3 start = transform.position;
            for (float t = 0f; t < sinkTime; t += Time.deltaTime)
            {
                transform.position = start + Vector3.down * (sinkDepth * t / sinkTime);
                yield return null;
            }
            Destroy(gameObject);
        }

        // Is the monster doing something where it should notice the player?
        // (not dead, not climbing out of the floor, not flinching, not already fighting)
        private bool IsCalm()
        {
            return state == State.Idle || state == State.Patrol || state == State.Investigate || state == State.Search;
        }

        // Looks for the object tagged "Player". Only checks once a second so it isn't slow
        private void FindPlayerIfNeeded()
        {
            if (player != null || Time.time < nextPlayerSearchTime)
            {
                return;
            }

            nextPlayerSearchTime = Time.time + PlayerSearchInterval;

            GameObject playerObject = GameObject.FindWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
                playerDamageable = playerObject.GetComponentInParent<IDamageable>();
            }
        }

        // If the player can't take damage (no Health on them yet) we treat them as alive
        protected bool IsPlayerAlive()
        {
            if (playerDamageable == null)
            {
                return true;
            }

            return playerDamageable.IsAlive;
        }

        protected float DistanceToPlayer()
        {
            if (player == null)
            {
                return float.MaxValue;
            }

            return Vector3.Distance(transform.position, player.position);
        }

        // Aim at the player's chest instead of their feet
        protected Vector3 GetPlayerAimPoint()
        {
            return player.position + Vector3.up * PlayerChestHeight;
        }

        // Can the monster see the player right now?
        //   1. The player has to be within sight range (shorter if the player's lights are off)
        //   2. The player has to be in front of the monster (inside the field of view), unless they're really close
        //   3. Nothing (like a wall) can be in between
        protected bool CanSeePlayer()
        {
            if (player == null || !IsPlayerAlive())
            {
                return false;
            }

            Vector3 eyes = transform.position + Vector3.up * EyeHeight;
            Vector3 target = GetPlayerAimPoint();
            Vector3 toPlayer = target - eyes;
            float distance = toPlayer.magnitude;

            if (distance > GetSightRange())
            {
                return false;
            }

            // Field of view check (ignoring height)
            if (distance > closeSenseRange)
            {
                Vector3 flat = new Vector3(toPlayer.x, 0f, toPlayer.z);
                if (Vector3.Angle(transform.forward, flat) > sightAngle * 0.5f)
                {
                    return false;
                }
            }

            // Line of sight check. If the first thing the ray hits isn't the player, something is in the way.
            if (Physics.Raycast(eyes, toPlayer.normalized, out RaycastHit hit, distance, sightBlockers, QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(player))
                {
                    return false;
                }
            }

            return true;
        }

        // Ishmael's light system: when the player's lights are off the monster can only see them up close.
        // If the scene has no PlayerLightManager, we act like the lights are on.
        private float GetSightRange()
        {
            if (PlayerLightManager.Instance != null && !PlayerLightManager.Instance.lightsAreOn)
            {
                return darkSightRange;
            }

            return sightRange;
        }

        // Used by the boss when it gets angry
        protected void MultiplySpeed(float multiplier)
        {
            walkSpeed *= multiplier;
            runSpeed *= multiplier;
        }

        private void MoveTo(Vector3 destination, float speed)
        {
            agent.speed = speed;
            agent.isStopped = false;
            agent.SetDestination(destination);
            stuckTimer = 0f;
        }

        private void StopMoving()
        {
            if (agent.enabled && agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
        }

        private bool HasArrived()
        {
            if (agent.pathPending)
            {
                return false;
            }
            if (!agent.hasPath)
            {
                return true;
            }
            return agent.remainingDistance <= agent.stoppingDistance + ArriveTolerance;
        }

        private bool IsStuck()
        {
            if (agent.pathPending)
            {
                return false;
            }

            bool tryingToMove = agent.hasPath && agent.desiredVelocity.sqrMagnitude > 0.04f;

            // If it's trying to move but not actually moving, count up. Otherwise reset the timer
            if (tryingToMove && agent.velocity.sqrMagnitude < 0.01f)
            {
                stuckTimer += Time.deltaTime;
            }
            else
            {
                stuckTimer = 0f;
            }

            return stuckTimer > StuckTimeout;
        }

        protected void TurnTowards(Vector3 target, float degreesPerSecond)
        {
            Vector3 dir = target - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f)
            {
                return;
            }

            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), degreesPerSecond * Time.deltaTime);
        }

        private void LookAround()
        {
            // Slow sweep left and right
            // it should look like it's sniffing out whatever made the noise.
            float yaw = searchBaseYaw + Mathf.Sin(timeInState * 1.1f) * 70f;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0f, yaw, 0f), 120f * Time.deltaTime);
        }

        private void UpdateAnimatorSpeed()
        {
            // stop if there is no Animator
            if (animator == null)
            {
                return;
            }

            // Start with a speed of 0
            float speed = 0f;

            // Only get the agents speed if it is active and on the NavMesh
            if (agent.enabled && agent.isOnNavMesh)
            {
                speed = agent.velocity.magnitude;
            }

            // Update the Animator's speed value
            // 0.1f makes the animation change smoothly instead of instantly
            animator.SetFloat(SpeedParam, speed, 0.1f, Time.deltaTime);
        }

        private bool TryGetPatrolPoint(out Vector3 point)
        {
            if (waypoints != null && waypoints.Length > 0)
            {
                return TryGetNextWaypoint(out point);
            }

            return TryGetWanderPoint(out point);
        }

        private bool TryGetNextWaypoint(out Vector3 point)
        {
            int count = waypoints.Length;
            for (int attempt = 0; attempt < count; attempt++)
            {
                if (randomWaypointOrder && count > 1)
                {
                    int next = Random.Range(0, count - 1);
                    // never the same one twice
                    if (waypointIndex >= 0 && next >= waypointIndex)
                    {
                        waypointIndex = next + 1;
                    }
                    else
                    {
                        waypointIndex = next;
                    }
                }
                else
                {
                    waypointIndex = (waypointIndex + 1) % count;
                }

                Transform wp = waypoints[waypointIndex];
                if (wp != null && NavMesh.SamplePosition(wp.position, out NavMeshHit hit, 2f, agent.areaMask))
                {
                    point = hit.position;
                    return true;
                }
            }

            point = default;
            return false;
        }

        private bool TryGetWanderPoint(out Vector3 point)
        {
            for (int attempt = 0; attempt < 15; attempt++)
            {
                Vector2 offset = Random.insideUnitCircle * wanderRadius;
                Vector3 candidate = homePosition + new Vector3(offset.x, 0f, offset.y);

                if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 1.5f, agent.areaMask))
                {
                    continue;
                }

                // stay on this floor  
                if (Mathf.Abs(hit.position.y - homePosition.y) > 1f)
                {
                    continue;
                }

                // somewhere worth walking to (> 2 m)
                if ((hit.position - transform.position).sqrMagnitude < 4f)
                {
                    continue;
                } 

                if (!NavMesh.CalculatePath(transform.position, hit.position, agent.areaMask, scratchPath))
                {
                    continue;
                }

                if (scratchPath.status != NavMeshPathStatus.PathComplete)
                {
                    continue;
                }

                // would mean leaving the room through a doorway
                if (PathLength(scratchPath) > wanderRadius * 2f)
                {
                    continue;
                }

                point = hit.position;
                return true;
            }

            point = default;
            return false;
        }

        private static float PathLength(NavMeshPath path)
        {
            float length = 0f;
            Vector3[] corners = path.corners;
            for (int i = 1; i < corners.Length; i++)
            {
                length += Vector3.Distance(corners[i - 1], corners[i]);
            }
            return length;
        }


        protected virtual void OnDrawGizmosSelected()
        {
            if (waypoints != null && waypoints.Length > 0)
            {
                Gizmos.color = Color.cyan;
                for (int i = 0; i < waypoints.Length; i++)
                {
                    Transform a = waypoints[i];
                    Transform b = waypoints[(i + 1) % waypoints.Length];
                    if (a != null)
                    {
                        Gizmos.DrawWireSphere(a.position, 0.25f);
                    }
                        
                    if (a != null && b != null && !randomWaypointOrder)
                    {
                        Gizmos.DrawLine(a.position, b.position);
                    }
                }
            }
            else
            {
                // Draw the wander area in green
                Gizmos.color = new Color(0.45f, 1f, 0.3f, 0.9f);

                // decide where to draw the circle
                Vector3 center;

                if (Application.isPlaying)
                {
                    center = homePosition;
                }
                else
                {
                    center = transform.position;
                }

                // draw the wander radius
                DrawCircle(center, wanderRadius);
            }

            // Draw how far it can see in red
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.6f);
            DrawCircle(transform.position, sightRange);

            if (Application.isPlaying && agent != null && agent.enabled && agent.hasPath)
            {
                if (state == State.Investigate || state == State.Chase)
                {
                    Gizmos.color = Color.red;
                }
                else
                {
                    Gizmos.color = Color.yellow;
                }

                Vector3[] corners = agent.path.corners;
                for (int i = 1; i < corners.Length; i++)
                {
                    Gizmos.DrawLine(corners[i - 1] + Vector3.up * 0.1f, corners[i] + Vector3.up * 0.1f);
                }
            }
        }

        private static void DrawCircle(Vector3 center, float radius)
        {
            const int segments = 48;
            Vector3 prev = center + new Vector3(radius, 0.05f, 0f);
            for (int i = 1; i <= segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                Vector3 next = center + new Vector3(Mathf.Cos(a) * radius, 0.05f, Mathf.Sin(a) * radius);
                Gizmos.DrawLine(prev, next);
                prev = next;
            }
        }
    }
}
