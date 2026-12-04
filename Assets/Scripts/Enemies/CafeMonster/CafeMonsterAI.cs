using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class CafeMonsterAI : MonoBehaviour
{
    public Transform player; //reference to the player
    public float attackRange = 12f; //distance the monster can start attacking
    public float meleeRange = 3f;
    public float meleeDamage = 20f; //damage by each melee hit
    public LayerMask meleeObstacleMask; //walls and doors blocks attacks
    public float tableDamage = 30f; //damage when a thrown table hits the player
    public float tablePickupRange = 2f; //distance the monster must be from the table to pick up
    public float attackCooldown = 5f; // seconds between attacks
    [Header("Patrol")]
    public float detectionRange = 18f; //distance at which monster notices player
    public float patrolRadius = 8f; //how far monster wanders from starting position
    public float patrolWaitTime = 3f; //seconds to wait between patrol destinations
    private Vector3 patrolCenter; //monster's starting positon
    private float nextPatrolTime = 0f; //when to choose another patrol point
    public GameObject[] throwableTables; //tables the monster will pick up and throw
    public Transform tableHoldPoint; //position between the monster's hands above his hand
    public float throwForce = 15f; //force used to throw table
    public float throwUpwardForce = 3f; //adds the height to throw
    private Rigidbody tableRb; //controls the table's physics
    private GameObject currentTable; //table the monster selected to pickup
    private float nextAttackTime = 0f; //earliest time the monster can attack again
    private NavMeshAgent agent; //controls the monster's movement
    private Animator animator; //controls the idle and walk anims
    private bool isAttacking = false; //if monster is performing an attack
    private bool isApproachingTable = false; //is moving toward a table
    private bool isMeleeAttacking = false; //the current attack is melee
    private bool playerEnteredCafe = false;
    private bool playerInsideCafe = false; //tracks if player is currently inside cafe
    public float cafeSpeed = 2f; //normal speed inside cafe
    public float hallwaySpeed = 4f; //faster speed when chasing outsides
    private HashSet<GameObject> thrownTables = new HashSet<GameObject>(); //keep track of tables thrown
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>(); //get the navmesh agent attached to the monster
        animator = GetComponent<Animator>(); //get the animator attached to the monster
        patrolCenter = transform.position; //remember where the monster started
        // tableRb = throwableTable.GetComponent<Rigidbody>(); //get the table's Rigidbody
        
    }

    void Update()
    {
        if (player == null || !agent.isOnNavMesh)
        return; //stop if player is not assigned or the monster isnt pos
        agent.speed = playerEnteredCafe && !playerInsideCafe ? hallwaySpeed : cafeSpeed;
        if (isAttacking)
        {
            agent.isStopped = true; //stop moving while attacking
            animator.SetBool("IsWalking", false); //stope the walking animation
            return; //skip chasing while attacking
        }
        if (isApproachingTable)
        {
            if (currentTable == null || !currentTable.activeInHierarchy)
            {
                isApproachingTable = false;
                currentTable = null;
                nextAttackTime = Time.time + attackCooldown;
                return;
            }
            agent.isStopped = false; //allow monster to walk toward the table
            agent.SetDestination(currentTable.transform.position); //follow selected table
            bool isWalkingToTable = agent.velocity.magnitude > 0.1f; //check if monster is moving
            animator.SetBool("IsWalking", isWalkingToTable); //play walking anim
            float distanceToTable = Vector3.Distance(transform.position, currentTable.transform.position); //calc dist to table
        if (distanceToTable <= tablePickupRange)
        {
            isApproachingTable = false; //monster has reached the table
            isAttacking = true; //monster is now performing the attack
            agent.isStopped = true; //stop moving
            animator.SetBool("IsWalking", false); //stop walking anim
            animator.SetTrigger("ThrowTable"); //start pickup anim
        }
        return; //dont chase player while approaching a table
        }
        float distanceToPlayer = Vector3.Distance(transform.position, player.position); //calc dist to player
        // if (!playerEnteredCafe)
        // {
        //     Patrol();
        //     animator.SetBool("IsWalking", agent.velocity.magnitude > 0.1f);
        //     return;
        // }
        // if (distanceToPlayer > detectionRange)
        // {
        //     Patrol(); //wander when the player is too far away
        //     bool isPatrolling = agent.velocity.magnitude > 0.1f;
        //     animator.SetBool("IsWalking", isPatrolling);
        //     return; //dont chase or attack the player
        // }
        if (!playerEnteredCafe)
        {
            Patrol();
            animator.SetBool("IsWalking", agent.velocity.magnitude > 0.1f);
            return;
        }
            if (distanceToPlayer <= meleeRange && !IsMeleeBlocked())
            {
                StartMeleeAttack(); //use melee attack when player is close
                return;
            }
            else if (playerInsideCafe && distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
            {
                StartAttack();
                if (isApproachingTable)
                return;
            }
            
        agent.isStopped = false; //allow monster to move when not attacking
        agent.SetDestination(player.position); //monster desitionation updates to follow player pos
        bool isWalking = agent.velocity.magnitude > 0.1f; //check is the mosnter is moving
        animator.SetBool("IsWalking", isWalking); //switch between idle and walk if monster is moving
    }

    public void StartAttack()
    {
        if (isAttacking || isApproachingTable)
        return; //prevent starting another attack while already attacking
        currentTable = FindNearestTable(); //find the closest table
        if (currentTable == null)
        return;
        isApproachingTable = true; //monster is now attacking
        nextAttackTime = Time.time + attackCooldown; // set when the next attack is allowed
        agent.isStopped = false; //stop chasing the player
        agent.SetDestination(currentTable.transform.position); //move toward selected table
        //animator.SetBool("IsWalking", false); //stop walking anim
        //animator.SetTrigger("ThrowTable"); //start pickup anim
    }

    public void StartMeleeAttack()
    {
        if (isAttacking || isApproachingTable)
        return; //prevent starting a melee attack while busy
        isAttacking = true; //monster is now attacking
        isMeleeAttacking = true;
        //nextAttackTime = Time.time + attackCooldown; //apply attack cooldown
        agent.isStopped = true; //stop chasing the player
        animator.SetBool("IsWalking", false); //stop walking anim
        animator.SetTrigger("MeleeAttack"); //play the throwing animation without a table
    }

    private bool IsMeleeBlocked()
    {
        Vector3 origin = agent.nextPosition + Vector3.up * 1.2f;
        Vector3 target = player.position + Vector3.up * 1.2f;
        Vector3 direction = target - origin;
        RaycastHit[] hits = Physics.RaycastAll(origin, direction.normalized, direction.magnitude, meleeObstacleMask, QueryTriggerInteraction.Ignore);
        foreach(RaycastHit hit in hits)
        {
            if (hit.transform.IsChildOf(transform) || hit.transform.IsChildOf(player))
                continue;
            return true;
            }
        return false;
    }
    public void DealMeleeDamage()
    {
        if (!isMeleeAttacking || player == null)
            return; //stop if player
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer <= meleeRange && !IsMeleeBlocked())
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null && playerHealth.IsAlive)
            {
                playerHealth.TakeDamage(meleeDamage); //damage the player
            }
        }
    }

    public void FinishAttack()
    {
        isAttacking = false; //monster has finished attacking
        agent.isStopped = false; //allow monster to chase player again
        isMeleeAttacking = false;
    }

    public void PickupTable()
    {
        if (currentTable == null)
        {
            return; //stop if no table has been selected
        }
        tableRb = currentTable.GetComponent<Rigidbody>(); //get the selected table's RB
        tableRb.isKinematic = true; //disable physics while holding the table
        tableRb.useGravity = false; //prevent the table from falling
        currentTable.transform.SetParent(tableHoldPoint); //attach table to the overhead holding point
        currentTable.transform.localPosition = Vector3.zero; //center the table between both hands
        currentTable.transform.localRotation = Quaternion.identity; //align the table with the holding point
    }

    public void ThrowTable()
    {
        if (currentTable == null || tableRb == null)
        {
            return; //stop is no table is being held
        }
        currentTable.transform.SetParent(null); //release table from monster's hands
        tableRb.isKinematic = false; //enable physics
        tableRb.useGravity = true; //table to fall
        CafeTableDamage tableDamageScript = currentTable.GetComponent<CafeTableDamage>();
        if (tableDamageScript != null)
        {
            tableDamageScript.damage = tableDamage; //use the monster's table damage val
            tableDamageScript.SetThrown(true); //activate damage for this throw
        }
        Vector3 throwDirection = (player.position - currentTable.transform.position).normalized; //aim toward player
        Vector3 throwVelocity = throwDirection * throwForce + Vector3.up * throwUpwardForce; //add forward and upward motion
        tableRb.AddForce(throwVelocity, ForceMode.Impulse); //launch table toward player
        thrownTables.Add(currentTable); //mark table as already thrown
        currentTable = null; //clear table after throwing
        tableRb = null; //clear rb ref
    }

    private GameObject FindNearestTable()
    {
        GameObject nearestTable = null; //closest available table
        float nearestDistance = Mathf.Infinity; //start with the largest possible distance
        foreach(GameObject table in throwableTables)
        {
            if (table == null || !table.activeInHierarchy || thrownTables.Contains(table))
            continue; //skip missing or inactive tables
            Rigidbody rb = table.GetComponent<Rigidbody>();
            // NavMeshPath tablePath = new NavMeshPath();
            // if (!agent.CalculatePath(table.transform.position, tablePath) || tablePath.status != NavMeshPathStatus.PathComplete)
            // {
            //     continue;
            // }
            if (!table.transform.IsChildOf(tableHoldPoint) && (rb.isKinematic || rb.IsSleeping()))
            {
                float distance = Vector3.Distance(transform.position, table.transform.position); //distance from monster to table
                if (distance < nearestDistance)
                {
                    nearestDistance = distance; //update closet distance
                    nearestTable = table; //remember closests table
                }
            }
        }
        return nearestTable; //return the closest avialable table
    }
    private void Patrol()
    {
        if (Time.time < nextPatrolTime)
        return; //wait until its time to choose another patrol point
        Vector3 randomPosition = patrolCenter + Random.insideUnitSphere * patrolRadius; //choose a random pos around the starting local
        NavMeshHit hit; //find a walkable pos on the NavMesh
        if (NavMesh.SamplePosition(randomPosition, out hit, 2f, NavMesh.AllAreas))
        {
            agent.isStopped = false; 
            agent.SetDestination(hit.position);
            nextPatrolTime = Time.time + patrolWaitTime; //wait before choosing another patrol dest
        }

    }
    public void ActivateMonster()
    {
        playerEnteredCafe = true; //player has entered the cafe
        playerInsideCafe = true;
    }
    public void PlayerExitedCafe()
    {
        playerInsideCafe = false;
        if (isApproachingTable)
        {
            isApproachingTable = false;
            currentTable = null;
        }
    }
    public void Die()
    {
        agent.isStopped = true; //stop the monster from moving
        agent.ResetPath(); //clear its destination
        animator.SetBool("IsWalking", false); //stop walking animation
        animator.SetTrigger("Die"); //play death anim
        enabled = false; //disable monster AI so it cant attack anymore
    }
}
