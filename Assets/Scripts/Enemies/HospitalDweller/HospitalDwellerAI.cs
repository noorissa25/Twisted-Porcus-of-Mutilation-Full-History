
using UnityEngine;
using UnityEngine.AI;

namespace MagiciansForHire.Enemies
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(MagiciansForHire.Combat.Health))]
    public class HospitalDwellerAI : MonoBehaviour
    {
        [SerializeField] private float walk = 0.8f;
        [SerializeField] private float chase = 4.5f;
        [SerializeField] private float lookAround = 1.2f;
        [SerializeField] private float maxDistance = 5f;
        [SerializeField] private float minStop = 1f;
        [SerializeField] private float maxStop = 2f;

        [SerializeField] private Transform player;
        [SerializeField] private float seeView = 3f;
        [SerializeField] private float pauseTime = 2f;
        [SerializeField] private float chaseTime = 5f;
        [SerializeField] private float lookTime = 4f;

        [SerializeField] private float attackLength = 1.5f;

        [SerializeField] private float attackAmount = 10f;

        [SerializeField] private bool canAttack = true;

        private NavMeshAgent agent;
        private Animator animator;
        private MagiciansForHire.Combat.Health health;
        private Vector3 startPos;
        private Vector3 lastPlayerPos;

        private float lookTimer;
        private float chaseTimer;
        private bool dwellerDead;

        private string currState = "Walk";

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();
            health = GetComponent<MagiciansForHire.Combat.Health>();
        }

        private void OnEnable()
        {
            if (health != null)
            {
                health.Died += HealthDeath;
            }
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.Died -= HealthDeath;
            }
        }

        private void HealthDeath(MagiciansForHire.Combat.DamageInfo damage)
        {
            Death();
        }

        private void Start()
        {
            startPos = transform.position;
            currState = "Walk";

            if (agent.isOnNavMesh)
                agent.speed = walk;
        }

        private void Update()
        {
            if (!agent.enabled || !agent.isOnNavMesh)
                return;
            
            if (dwellerDead) return;

            switch (currState)
            {
                case "Walk":
                    UpdateWalk();
                    break;

                case "LookAround":
                    UpdateLookAround();
                    break;

                case "Surge":
                    UpdateSurge();
                    break;

                case "Find":
                    UpdateFind();
                    break;

                case "Attack":
                    UpdateAttack();
                    break;

                case "Death" :
                    break;
            }
            animator?.SetFloat("Speed", agent.velocity.magnitude);
        }

        private void UpdateWalk()
        {
            float original = 0f;
            bool path = agent.pathPending;
            bool pathTrue = agent.hasPath;
            float randTime = Random.Range(minStop,maxStop);
            float randDistance = Random.Range(-maxDistance,maxDistance);
            float randDistance2 = Random.Range(-maxDistance,maxDistance);
            Vector3 dist = new Vector3(randDistance,original,randDistance2);
            Vector3 finalDist = startPos + dist;
            if (canAttack && CanSeePlayer())
            {
                lastPlayerPos = player.position;
                agent.ResetPath();
                agent.isStopped = true;
                lookTimer = lookTime;
                currState = "LookAround";
                return;
            }

            if (pauseTime > original)
            {
                pauseTime -= Time.deltaTime;
                return;
            }

            if (path) {
                return;
            }
            
            if(pathTrue){
                if(agent.stoppingDistance < agent.remainingDistance){
                    return;
                }
            }

            if(pathTrue){
                agent.ResetPath();
                pauseTime = randTime;
                return;
            }

            agent.speed = walk;
            agent.isStopped = false;
            agent.SetDestination(finalDist);
        }

        private bool CanSeePlayer()
        {
            if (player == null)
                return false;

            Vector3 pos = player.position;
            Vector3 transformPos = transform.position;
            float distance = (pos - transformPos).magnitude;
            Vector3 forwardDir = transform.forward;
            float currTilt = Vector3.Angle(forwardDir,pos-transformPos);
            float maxTilt = 60f;
            Vector3 upDir = Vector3.up;
            //make sure player can't see behind or through wals
            bool canSeePlayer1 = Physics.Raycast(transformPos + upDir,pos-transformPos, out RaycastHit hit,seeView);

            if (seeView < distance)
                return false;

            if (maxTilt < currTilt)
                return false;

            if (canSeePlayer1)
            {
                //players different parts are accounted for
                return hit.transform == player ||
                hit.transform.IsChildOf(player);
            }

            return false;
        }

        private void UpdateLookAround()
        {
            if (player == null)
            {
                currState = "Walk";
                return;
            }

            agent.isStopped = true;
            transform.LookAt(player);

            if (CanSeePlayer()){
                lastPlayerPos = player.position;
            }

            lookTimer -= Time.deltaTime;

            if (lookTimer > 0f){ return; }

            agent.isStopped = false;
            agent.speed = chase;
            chaseTimer = chaseTime;
            //player is visible surge to it
            currState = "Surge";
        }

        private void UpdateSurge()
        {
            Vector3 temp1 = transform.position;
            float dist = Vector3.Distance(startPos, temp1);

            if (maxDistance < dist)
            {
                agent.ResetPath();
                currState = "Walk";
                return;
            }
            agent.isStopped = false;
            agent.speed = chase;
            chaseTimer -= Time.deltaTime;

            if (CanSeePlayer())
            {
                float distance = Vector3.Distance(transform.position, player.position);

                //player is in attack range
                if (distance <= attackLength)
                {
                    agent.ResetPath();
                    agent.isStopped = true;
                    animator.SetTrigger("Hit 0");
                    currState = "Attack";
                    return;
                }
            }

            if (CanSeePlayer())
            {
                lastPlayerPos = player.position;
                agent.SetDestination(player.position);
            }
            else
            {
               agent.SetDestination(lastPlayerPos);
            }

             if (chaseTimer <= 0f)
            {
                    agent.speed = lookAround;
                    agent.SetDestination(lastPlayerPos);
                    lookTimer = lookTime;
                    currState = "Find";
            }
        }

        private void UpdateAttack()
        {
           agent.isStopped = true;

           bool temp = false;
           bool isHitAnimation = animator.GetCurrentAnimatorStateInfo(0).IsName("Hit");

           bool isAnimationHappening = animator.IsInTransition(0);

            if (isHitAnimation)
            {
                return;
            }

            if (isAnimationHappening)
            {
                return;
            }

            agent.isStopped = temp;
            currState = "Surge";
        }

        private void UpdateFind()
        {
            bool path = agent.pathPending;
            bool pathTrue = agent.hasPath;
            Vector3 up = Vector3.up;
            float speed = 90f;
            float rotate = speed * Time.deltaTime;
            
            float original = 0f;

            if(path){
                return;
            }
            if(agent.stoppingDistance < agent.remainingDistance){
                return;
            }
            agent.isStopped = true;
            transform.Rotate(up, rotate);

            lookTimer -= Time.deltaTime;

            if (lookTimer <= 0f)
            {
                agent.isStopped = false;
                currState = "Walk";
            }
        }

    public void damageEffect()
        {
            if (dwellerDead) return;
            Vector3 temp1 = transform.position;
            Vector3 temp2 = player.position;
            float dist = Vector3.Distance(temp1,temp2);

            if (player == null)
                return;

            if (attackLength < dist)
                return;

            player.GetComponent<PlayerHealth>()?.TakeDamage(attackAmount);
        }

    public void Death(){
             if(dwellerDead){
                return;
            }
            dwellerDead = true;
            agent.isStopped = true;
            agent.enabled = false;
            animator.SetTrigger("Death");
       }
    }


}
