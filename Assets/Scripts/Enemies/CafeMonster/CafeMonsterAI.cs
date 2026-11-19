using UnityEngine;
using UnityEngine.AI;

public class CafeMonsterAI : MonoBehaviour
{
    public Transform player; //reference to the player
    public float attackRange = 4f; //distance the monster can start attacking
    public float attackCooldown = 5f; // seconds between attacks
    public GameObject throwableTable; //table the monster will pick up and throw
    public Transform tableHoldPoint; //position between the monster's hands above his hand
    private Rigidbody tableRb; //controls the table's physics
    private float nextAttackTime = 0f; //earliest time the monster can attack again
    private NavMeshAgent agent; //controls the monster's movement
    private Animator animator; //controls the idle and walk anims
    private bool isAttacking = false; //if monster is performing an attack
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>(); //get the navmesh agent attached to the monster
        animator = GetComponent<Animator>(); //get the animator attached to the monster
        tableRb = throwableTable.GetComponent<Rigidbody>(); //get the table's Rigidbody
        
    }

    void Update()
    {
        if (player == null || !agent.isOnNavMesh)
        return; //stop if player is not assigned or the monster isnt pos

        if (isAttacking)
        {
            agent.isStopped = true; //stop moving while attacking
            animator.SetBool("IsWalking", false); //stope the walking animation
            return; //skip chasing while attacking
        }
        float distanceToPlayer = Vector3.Distance(transform.position, player.position); //calc dist to player
        if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
        {
            StartAttack();
            return;
        }
        agent.isStopped = false; //allow monster to move when not attacking
        agent.SetDestination(player.position); //monster desitionation updates to follow player pos
        bool isWalking = agent.velocity.magnitude > 0.1f; //check is the mosnter is moving
        animator.SetBool("IsWalking", isWalking); //switch between idle and walk if monster is moving
    }

    public void StartAttack()
    {
        if (isAttacking)
        return; //prevent starting another attack while already attacking
        isAttacking = true; //monster is now attacking
        nextAttackTime = Time.time + attackCooldown; // set when the next attack is allowed
        agent.isStopped = true; //stop chasing the player
        animator.SetBool("IsWalking", false); //stop walking anim
        animator.SetTrigger("ThrowTable"); //start pickup anim
    }

    public void FinishAttack()
    {
        isAttacking = false; //monster has finished attacking
        agent.isStopped = false; //allow monster to chase player again
    }
}
