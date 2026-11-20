using UnityEngine;

public class CafeMonsterTrigger : MonoBehaviour
{
    public CafeMonsterAI monster;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            monster.ActivateMonster();
        }
    }
}
