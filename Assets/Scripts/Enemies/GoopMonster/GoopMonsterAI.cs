using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace MagiciansForHire.Enemies
{
    // Inside the namespace on purpose: if someone later adds a global class called
    // "Health", these still resolve to ours instead of silently switching.
    using MagiciansForHire.Combat;
    using MagiciansForHire.Systems;


    // These are the states I added:
    //   Emerging: rises out of the floor when spawned
    //   Idle: stands around for a few seconds
    //   Patrol: walks to the next waypoint, or a random spot near home if it has no waypoints
    //   Investigate: runs toward a noise (using the NoiseSystem) or toward whoever just hurt it
    //   Search: looks around where the noise was, then goes back to patrolling
    //   Chase: it saw the player, so it runs after them until it's close enough to throw
    //   Attack: stops, faces the player and throws a goop ball at them (ProjectileThrower)
    //   Hurt: flinches and turns toward the attacker
    //   Dead: death animation, then melts into the floor

    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Health))]
    [DisallowMultipleComponent]
    public class GoopMonsterAI : MonoBehaviour, INoiseListener
    {
        public enum State { Emerging, Idle, Patrol, Investigate, Search, Chase, Attack, Hurt, Dead }

        [Header("References")]
        [Tooltip("Animator on the model child. Found automatically if empty.")]
        [SerializeField] private Animator animator;

        [Header("Movement (m/s)")]
        [Tooltip("Matches the Walk1 clip's stride at the prefab's model scale, so the feet don't slide.")]
        [SerializeField, Min(0.1f)] private float walkSpeed = 1.6f;
        [Tooltip("Matches the Run1 clip's stride at the prefab's model scale.")]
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

        [Header("Goop Throw")]
        [Tooltip("Does the actual throwing. Lives on this same object.")]
        [SerializeField] private ProjectileThrower thrower;
        [Tooltip("The goop ball the monster holds. Hidden while the thrown one is in the air. Optional.")]
        [SerializeField] private Renderer heldBallRenderer;
        [Tooltip("Seconds into the throw animation when the goop ball leaves the hand.")]
        [SerializeField, Min(0f)] private float throwReleaseTime = 0.9f;
        [Tooltip("Total length of the throw (the Goop|Throw clip is ~1.3 s).")]
        [SerializeField, Min(0.1f)] private float throwDuration = 1.3f;

        [Header("Spawn / Hurt / Death")]
        [Tooltip("Play the rise-out-of-the-floor animation when spawned.")]
        [SerializeField] private bool emergeOnSpawn = true;
        [SerializeField, Min(0f)] private float emergeDuration = 2f;
        [Tooltip("How long a hit staggers it (the flinch clip is ~1.2 s).")]
        [SerializeField, Min(0f)] private float hurtStunDuration = 1f;
        [Tooltip("Seconds the corpse stays before melting into the floor. 0 = never removed.")]
        [SerializeField, Min(0f)] private float corpseLifetime = 8f;

        [Header("Damaged look")]
        [Tooltip("Swapped onto the body once health drops to the threshold. Optional.")]
        [SerializeField] private Material damagedMaterial;
        [SerializeField, Range(0f, 1f)] private float damagedLookThreshold = 0.5f;
        [SerializeField] private Renderer bodyRenderer;

        [Header("Debug")]
        [SerializeField] private bool logStateChanges = false;

        // Must match the parameter / state names in GoopMonster.controller.
        private static readonly int SpeedParam = Animator.StringToHash("Speed");
        private static readonly int HitParam = Animator.StringToHash("Hit");
        private static readonly int DeadParam = Animator.StringToHash("Dead");
        private static readonly int ThrowParam = Animator.StringToHash("Throw");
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

        // Did we already let go of the goop ball during this throw?
        private bool hasReleasedThrow;

        public State CurrentState => state;
        public Health Health => health;
        public bool IsDead => state == State.Dead;

        // This is the center of the area the goop monster should wander. Defaults to its spawn point.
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

        public void SetWaypoints(Transform[] route, bool randomOrder = false)
        {
            waypoints = route;
            randomWaypointOrder = randomOrder;
            waypointIndex = -1;
        }

        private void Awake()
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

            // If the thrower wasn't set in the Inspector, look for it on this object
            if (thrower == null)
            {
                thrower = GetComponent<ProjectileThrower>();
            }

            // path for the nav mesh calculations
            scratchPath = new NavMeshPath();
        }

        private void OnEnable()
        {
            // Listen for damage and death events
            health.Damaged += OnDamaged;
            health.Died += OnDied;

            // Register the goop monster with the noise system if the monster is alive
            if (state != State.Dead)
            {
                NoiseSystem.Register(this);
            }
        }

        private void OnDisable()
        {
            // stop listening for damage and death events
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;

            // remove this enemy from the noise system
            NoiseSystem.Unregister(this);
        }

        private void Start()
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
        

        // Main state machine for the goop monster
        private void Update()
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
                EnterChase();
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

                case State.Chase:
                    UpdateChase();
                    break;

                case State.Attack:
                    UpdateAttack();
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
            if (state == State.Chase || state == State.Attack)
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
            if (state != State.Emerging)
            {
                EnterHurt();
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
            if (damagedLookApplied || damagedMaterial == null || bodyRenderer == null)
            {
                return;
            }
                
            if (health.Normalized > damagedLookThreshold)
            {
                return;
            }

            // Assigning sharedMaterial on this renderer only affects this monster, not the asset.
            bodyRenderer.sharedMaterial = damagedMaterial;
            damagedLookApplied = true;
        }

        private void SetState(State next)
        {
            if (logStateChanges && next != state)
            {
                Debug.Log($"{name}: {state} -> {next}", this);
            }

            // If a throw got interrupted (hit, died, lost the player) the goop ball comes back
            if (state == State.Attack && next != State.Attack)
            {
                SetHeldBallVisible(true);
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

        private void EnterChase()
        {
            SetState(State.Chase);
            lastKnownPlayerPosition = player.position;
            timeSinceSawPlayer = 0f;

            // Force a new path right away
            nextRepathTime = 0f;
        }

        private void EnterAttack()
        {
            SetState(State.Attack);
            StopMoving();
            hasReleasedThrow = false;

            if (animator != null)
            {
                animator.SetTrigger(ThrowParam);
            }
        }

        private void EnterHurt()
        {
            SetState(State.Hurt);
            StopMoving();
            if (animator != null)
            {
                animator.ResetTrigger(ThrowParam);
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

            if (animator != null)
            {
                animator.ResetTrigger(HitParam);
                animator.ResetTrigger(ThrowParam);
                animator.SetFloat(SpeedParam, 0f);
                animator.SetBool(DeadParam, true);
            }

            if (corpseLifetime > 0f)
            {
                StartCoroutine(MeltAway());
            }
        }

        // After either emerging or flinching, go after the player if we can see them.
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

        // Runs toward the player. Once it's close enough (and the throw is ready) it attacks.
        // If it loses sight of the player for too long, it goes to search where it last saw them.
        private void UpdateChase()
        {
            if (player == null || !IsPlayerAlive())
            {
                EnterIdle();
                return;
            }

            float distance = Vector3.Distance(transform.position, player.position);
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

            // Can we hit the player from here? (we can see them, they're in range, and nothing like a shelf is in the way)
            bool goodThrowSpot = false;
            if (canSee && thrower != null && thrower.IsInRange(distance))
            {
                goodThrowSpot = thrower.HasClearShot(GetPlayerAimPoint(), player);
            }

            // Good spot and the throw is ready, so throw
            if (goodThrowSpot && thrower.IsReady)
            {
                EnterAttack();
                return;
            }

            // Good spot but still on cooldown, so stand still and wait.
            // The goop monster is a ranged attacker so it doesn't need to get right up in the player's face.
            if (goodThrowSpot)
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

        // Faces the player, lets go of the goop ball at the right moment in the animation,
        // then goes back to chasing once the throw animation is done.
        private void UpdateAttack()
        {
            if (player == null || !IsPlayerAlive())
            {
                EnterIdle();
                return;
            }

            // Keep facing the player during the wind up, so the throw goes where they are now
            if (!hasReleasedThrow)
            {
                TurnTowards(player.position, 360f);
            }

            if (!hasReleasedThrow && timeInState >= throwReleaseTime)
            {
                hasReleasedThrow = true;

                // Hide the ball in the hand, since that's the one being thrown
                SetHeldBallVisible(false);
                thrower.ThrowAt(GetPlayerAimPoint());
            }

            if (timeInState >= throwDuration)
            {
                EnterChase();
            }
        }

        private IEnumerator MeltAway()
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

        // Aim at the player's chest instead of their feet
        private Vector3 GetPlayerAimPoint()
        {
            return player.position + Vector3.up * PlayerChestHeight;
        }

        // If the player can't take damage (no Health on them yet) we treat them as alive
        private bool IsPlayerAlive()
        {
            if (playerDamageable == null)
            {
                return true;
            }

            return playerDamageable.IsAlive;
        }

        // Can the monster see the player right now?
        //   1. The player has to be within sight range (shorter if the player's lights are off)
        //   2. The player has to be in front of the monster (inside the field of view), unless they're really close
        //   3. Nothing (like a wall) can be in between
        private bool CanSeePlayer()
        {
            if (player == null || !IsPlayerAlive())
            {
                return false;
            }

            Vector3 eyes = transform.position + Vector3.up * EyeHeight;
            Vector3 target = player.position + Vector3.up * PlayerChestHeight;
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

        private void SetHeldBallVisible(bool visible)
        {
            if (heldBallRenderer != null)
            {
                heldBallRenderer.enabled = visible;
            }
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

        private void TurnTowards(Vector3 target, float degreesPerSecond)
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


        private void OnDrawGizmosSelected()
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
                // Set the goop to green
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
