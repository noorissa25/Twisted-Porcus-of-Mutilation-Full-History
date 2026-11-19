using UnityEngine;

public class CafeTableDamage : MonoBehaviour
{
    public float damage = 30f; //damage dealt when the table hits the player
    private bool isThrown = false; //did the monster throw the table yet

    public void SetThrown(bool thrown)
    {
        isThrown = thrown;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isThrown)
        return; //only dmaage will happen whe the table is thrown
        PlayerHealth playerHealth = collision.gameObject.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null && playerHealth.IsAlive)
        {
            playerHealth.TakeDamage(damage); //damage player
            isThrown = false; //prevent multiplt hits from same throw
        }
    }
}
