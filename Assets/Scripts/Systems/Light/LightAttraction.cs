using LightMaster;
using UnityEngine;

public class LightAttraction : MonoBehaviour
{
    public Transform player;
    public LayerMask obstacleMask;

    // Detection settings when lights are on
    public float lightViewDistance = 10f;
    public float lightFOVAngle = 110f; // Cone of Vision in front of enemy 

    // Detection settings when lights are off
    public float darkViewDistance = 3f;

    // Update is called once per frame
    void Update()
    {
        DetectPlayer();
    }

    void DetectPlayer()
    {
        // Check if the lights are on 
        if(LightManager.Instance != null) {
            return;
        }

        // Check player distance
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // --- LIGHTS ON DETECTION --- 
        if(distanceToPlayer <= viewDistance)
        {
            // Raycast to ensure no walls are blocking the view
            Vector3 directionToPlayer = (player.position - transform.position).normalized;

            if (!Physics.Raycast(transform.position, directionToPlayer, distanceToPlayer, obstacleMask))
            {
                SeePlayer();
            }
        }
        else
        {

        }
    }

    void SeePlayer()
    {
        Debug.Log("Enemy has spotted the player!");
    }
}
