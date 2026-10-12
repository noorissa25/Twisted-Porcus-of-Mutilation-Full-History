using System.Collections;
using UnityEngine;

namespace MagiciansForHire.Items
{
    using MagiciansForHire.Combat;

    // Spawns an item when this object dies (listens to the Health component's Died event).
    // The final boss uses this to drop the master key. Any monster could use it to drop
    // health or ammo too, just give it a different prefab (and a drop chance below 1 if it shouldn't always drop).

    [RequireComponent(typeof(Health))]
    [DisallowMultipleComponent]
    public class DropOnDeath : MonoBehaviour
    {
        [Tooltip("DropOnDeath::itemPrefab: What gets dropped (like the MasterKey prefab).")]
        [SerializeField] private GameObject itemPrefab;

        [Tooltip("DropOnDeath::dropChance: Chance (0 to 1) that it drops anything. 1 = always.")]
        [SerializeField, Range(0f, 1f)] private float dropChance = 1f;

        [Tooltip("DropOnDeath::dropDelay: Seconds to wait after dying before the item shows up (so the death animation can play first).")]
        [SerializeField, Min(0f)] private float dropDelay = 1f;

        [Tooltip("DropOnDeath::dropOffset: Where the item appears, relative to this object's position (its feet).")]
        [SerializeField] private Vector3 dropOffset = new Vector3(0f, 0.8f, 0f);

        private Health health;

        private void Awake()
        {
            health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            health.Died -= OnDied;
        }

        private void OnDied(DamageInfo damage)
        {
            if (itemPrefab == null)
            {
                Debug.LogWarning($"{name} has a DropOnDeath but no item prefab assigned.", this);
                return;
            }

            // Roll the dice
            if (dropChance < 1f && Random.value > dropChance)
            {
                return;
            }

            StartCoroutine(DropAfterDelay());
        }

        private IEnumerator DropAfterDelay()
        {
            // Remember where we died, in case the body moves (falls over, sinks into the floor...)
            Vector3 position = transform.position + dropOffset;

            yield return new WaitForSeconds(dropDelay);

            Instantiate(itemPrefab, position, Quaternion.identity);
        }
    }
}
