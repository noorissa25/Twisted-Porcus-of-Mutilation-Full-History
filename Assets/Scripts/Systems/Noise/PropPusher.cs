using UnityEngine;

namespace MagiciansForHire.Systems
{
    // Lets the player shove physics props (boxes, cans, chairs...) by walking into them.
    // A CharacterController doesn't push Rigidbodies on its own, it just stops like they're walls.
    // Running into a prop hits it harder, so it makes more noise (see NoisyProp) than bumping it while sneaking.
    // Setup: add this to the Player (the object with the CharacterController).
    [RequireComponent(typeof(CharacterController))]
    public class PropPusher : MonoBehaviour
    {
        [Tooltip("0.5 = props get shoved at half the player's speed. Higher = props fly farther.")]
        [SerializeField, Min(0f)] private float pushStrength = 0.5f;
        [Tooltip("Slowest a prop gets pushed (m/s), so leaning on one from a standstill still nudges it.")]
        [SerializeField, Min(0f)] private float minPushSpeed = 1.5f;
        [Tooltip("Props heavier than this (kg) don't move. Keeps beds and cabinets in place.")]
        [SerializeField, Min(0f)] private float maxPushableMass = 40f;

        [Header("Debug")]
        [Tooltip("Print what the player bumps into and whether it got pushed.")]
        [SerializeField] private bool logPushes = false;

        // So the log doesn't print the same object every single frame
        private Collider lastLoggedCollider;

        // How quickly (m/s every second) the remembered speed fades once we slow down
        private const float SpeedMemoryFade = 20f;

        private CharacterController controller;

        // How fast we were moving just before touching something.
        // The controller stops dead when it bumps into a prop, so its speed at that moment is 0.
        // We remember the speed from the last few frames instead.
        private float recentSpeed;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        // LateUpdate runs after PlayerControl has moved us this frame
        private void LateUpdate()
        {
            Vector3 velocity = controller.velocity;
            velocity.y = 0f;

            recentSpeed = Mathf.Max(velocity.magnitude, recentSpeed - SpeedMemoryFade * Time.deltaTime);
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            Rigidbody body = hit.collider.attachedRigidbody;

            if (logPushes && hit.collider != lastLoggedCollider)
            {
                lastLoggedCollider = hit.collider;
                string bodyInfo = body == null ? "no Rigidbody" : $"Rigidbody (mass {body.mass}, kinematic {body.isKinematic})";
                Debug.Log($"PropPusher: touched {hit.collider.name} - {bodyInfo}, surface normal {hit.normal}, remembered speed {recentSpeed:F1}", hit.collider);
            }

            if (body == null || body.isKinematic || body.mass > maxPushableMass)
            {
                return;
            }

            // Don't kick away things the player is trying to pick up (guns, herbs, keys)
            if (body.GetComponentInParent<ItemInteract>() != null || body.GetComponentInParent<MagiciansForHire.Items.KeyPickup>() != null)
            {
                return;
            }

            // Don't push things we're standing on top of, only things in front of us.
            // We check the surface we touched instead of our move direction, because PlayerControl
            // always moves us slightly down (gravity) and that would make a normal walk look like "standing on it".
            if (hit.normal.y > 0.9f)
            {
                return;
            }

            // Push the prop away from where we touched it, along the floor.
            // We don't use hit.moveDirection here: with low props the controller tries to step up onto them,
            // and during that step it reports a mostly upward move, which would give almost no sideways push.
            Vector3 pushDirection = new Vector3(-hit.normal.x, 0f, -hit.normal.z);
            if (pushDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            pushDirection.Normalize();

            // This gets called every frame we're touching the prop, so only push until the prop
            // is moving as fast as we were. Otherwise leaning on a box would launch it.
            // Faster walking = faster prop = louder crash.
            float targetSpeed = Mathf.Max(recentSpeed, minPushSpeed) * pushStrength;
            float currentSpeed = Vector3.Dot(body.linearVelocity, pushDirection);
            if (currentSpeed >= targetSpeed)
            {
                return;
            }

            // Push at the spot we touched, but at the prop's middle height.
            // Pushing off-center still lets props spin and tip, but pushing at the very top edge
            // (where our body usually touches low props) flips them into the air.
            Vector3 pushPoint = new Vector3(hit.point.x, body.worldCenterOfMass.y, hit.point.z);
            body.AddForceAtPosition(pushDirection * (targetSpeed - currentSpeed) * body.mass, pushPoint, ForceMode.Impulse);

            // Bumping into a noisy prop makes noise. How hard depends on how fast we were going,
            // so sneaking into a box is quiet and running into one is loud.
            // (NoisyProp's cooldown stops this from firing every frame while we keep pushing.)
            NoisyProp noisyProp = body.GetComponent<NoisyProp>();
            if (noisyProp != null)
            {
                noisyProp.Bump(recentSpeed, hit.point);
            }

            if (logPushes)
            {
                Debug.Log($"PropPusher: pushed {body.name} toward {pushDirection} at {targetSpeed:F1} m/s", body);
            }
        }
    }
}
