using UnityEngine;
using UnityEngine.InputSystem;

namespace MagiciansForHire.DebugTools
{
    using MagiciansForHire.Combat;
    using MagiciansForHire.Enemies;
    using MagiciansForHire.Systems;

    // Simple click to damage system to test the monster
    // Left click on the monster to damage it (like shooting it)
    // Click N to make a noise where the cursor points. The goal for this 
    // is to test the monster to see if it can hear the sound, then investigate
    // Debug box on the top left corner shows a monster's health (the last one you shot),
    // the current AI state, and the last debug action
    // TODO: Delete this class once we make the real player and weapon.
    [RequireComponent(typeof(Camera))]
    public class DebugClickToDamage : MonoBehaviour
    {
        // Serialized so I can see and edit in the Unity Inspector
        // How much damage a left click does
        [SerializeField] private float damagePerClick = 25f;

        // How far away can enemies here noise
        [SerializeField] private float noiseRadius = 15f;

        // Maximum distance that a raycast can travel
        // Yash: Side note, use raycasts for the gun object
        // Raycast is an imaginary line from an origin to a
        // specific direction and can intersect with 3d objects
        [SerializeField] private float maxDistance = 200f;

        // What layers is the raycast beam allowed to hit
        [SerializeField] private LayerMask hitMask = ~0;

        // The camera that this script is attached to
        private Camera cam;

        // The monster that is shown in the debug UI (goop, pig or boss)
        // Example: health, state, etc.
        private MonsterAI watched;

        // Stores the last debug message
        private string lastEvent = "";

        // Time of the last debug message
        private float lastEventTime;

        // Controls when we search for another goop monster
        private float nextSearchTime;

        // Debug box style
        private GUIStyle style;

        private void Awake()
        {
            cam = GetComponent<Camera>();
        }

        private void Update()
        {
            // If we don't have a mouse connected, we cant do anything
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            // Create a ray starting at the camera and going through the current mouse position.
            Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());

            // If LMB is clicked
            if (mouse.leftButton.wasPressedThisFrame)
            {
                Shoot(ray);
            }
                

            Keyboard kb = Keyboard.current;

            // If "n" is clicked, make noise
            if (kb != null && kb.nKey.wasPressedThisFrame)
            {
                MakeNoise(ray);
            }

            // If we are not currently watching a monster then search the scene for one.
            // We only search once per second instead of every frame.
            if (watched == null && Time.time >= nextSearchTime)
            {
                watched = FindAnyObjectByType<MonsterAI>();
                nextSearchTime = Time.time + 1f;
            }
        }

        private void Shoot(Ray ray)
        {
            // If the raycast did not hit an object, print "missed" in the debug output
            if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance, hitMask, QueryTriggerInteraction.Ignore))
            {
                Report("Missed");
                return;
            }

            // If we hit an object that is not subscribed to IDamageable, we can't damage it
            Debug.DrawLine(ray.origin, hit.point, Color.red, 1f);
            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
            if (target == null)
            {
                Report($"Hit {hit.collider.name} (not damageable)");
                return;
            }

            // Target takes damage since at this point it is a valid target
            target.TakeDamage(new DamageInfo(damagePerClick, hit.point, ray.direction, gameObject));

            // Show whichever monster we shot last
            if (target is Component c && c.TryGetComponent(out MonsterAI ai))
            {
                watched = ai;
            }
            
            // Output in debug
            Report($"Hit {hit.collider.name} for {damagePerClick}");
        }

        // Makes a noise using the NoiseSsytem
        private void MakeNoise(Ray ray)
        {
            if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance, hitMask, QueryTriggerInteraction.Ignore))
            {
                return;
            }

            NoiseSystem.Emit(hit.point, noiseRadius, gameObject);
            DrawNoiseRing(hit.point, noiseRadius);

            // debug output
            Report($"Noise at {hit.point:F1} (radius {noiseRadius} m)");
        }

        // Updates the lastEvent string and lastEventTime to output in the debug window
        private void Report(string message)
        {
            lastEvent = message;
            lastEventTime = Time.time;
        }

        // This is supposed to Draws a yellow circle showing how far a noise can be heard
        // YPTODO: I could not get this to work. Still need to debug.
        private static void DrawNoiseRing(Vector3 center, float radius)
        {
            const int segments = 40;

            // start on the right side of the circle
            Vector3 prev = center + new Vector3(radius, 0.1f, 0f);

            // draw the circle using many small connected lines.
            for (int i = 1; i <= segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                Vector3 next = center + new Vector3(Mathf.Cos(a) * radius, 0.1f, Mathf.Sin(a) * radius);
                Debug.DrawLine(prev, next, Color.yellow, 2f);
                prev = next;
            }
        }

        // this draws the debug information in the top left corner
        private void OnGUI()
        {
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, fontSize = 14, richText = true };
            }

            // the simple control instructions
            string text =
                "<b>DEBUG</b>  LMB: shoot (" + damagePerClick + " dmg)   N: noise at cursor\n" +
                "RMB + mouse: look   WASD / Q E: fly   Shift: fast\n";

            // If we have a monster to watch show its health and current AI state
            if (watched != null && watched.Health != null)
            {
                Health h = watched.Health;
                text += $"\n<b>{watched.name}</b>  HP {h.Current:0}/{h.Max:0}  {HealthBar(h.Normalized)}  State: {watched.CurrentState}";
            }
            else
            {
                text += "\nNo monster in the scene.";
            }

            // show the last event for 3 seconds
            if (!string.IsNullOrEmpty(lastEvent) && Time.time - lastEventTime < 3f)
            {
                text += "\n" + lastEvent;
            }

            // Draw the debug box
            GUI.Box(new Rect(10, 10, 560, 96), text, style);
        }

        // Creates a simple health bar using text
        // should look like [||||||||........] (50% health)
        private static string HealthBar(float normalized)
        {
            const int width = 20;

            // Make sure the health stays between 0 and 1
            // then convert it to an amount of filled bars
            int filled = Mathf.RoundToInt(Mathf.Clamp01(normalized) * width);
            return "[" + new string('|', filled) + new string('.', width - filled) + "]";
        }
    }
}
