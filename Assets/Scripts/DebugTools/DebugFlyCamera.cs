using UnityEngine;
using UnityEngine.InputSystem;

namespace MagiciansForHire.DebugTools
{
    // Free fly camera for testing
    // Mouse to look
    // WASD to move
    // Q/E up/down
    // Shift to increase velocity
    [RequireComponent(typeof(Camera))]
    public class DebugFlyCamera : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private float fastMultiplier = 3f;
        [SerializeField] private float lookSensitivity = 0.12f;

        private float yaw;
        private float pitch;

        private void OnEnable()
        {
            // Get the current rotation of the object
            Vector3 rotation = transform.eulerAngles;

            // save the yaw
            yaw = rotation.y;

            // save the pitch
            pitch = rotation.x;

            // convert to +-180
            if (pitch > 180f)
            {
                pitch -= 360f;
            }
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Update()
        {
            // get the mouse and keybaord
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;

            // if either dont exist, return out
            if (kb == null || mouse == null)
            {
                return;
            }

            // Hold RMB to look around
            bool looking = mouse.rightButton.isPressed;

            if (looking)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                // get how much the mouse moved
                Vector2 mouseMovement = mouse.delta.ReadValue();

                // turn left and right
                yaw += mouseMovement.x * lookSensitivity;

                // look up and down
                pitch -= mouseMovement.y * lookSensitivity;

                // prevent looking too far up or down
                pitch = Mathf.Clamp(pitch, -85f, 85f);

                // apply the rotation
                transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            // start with no movement
            Vector3 move = Vector3.zero;

            // move forward and backward
            if (kb.wKey.isPressed)
            {
                move += transform.forward;
            }

            if (kb.sKey.isPressed)
            {
                move -= transform.forward;
            }

            // move right and left
            if (kb.dKey.isPressed)
            {
                move += transform.right;
            }

            if (kb.aKey.isPressed)
            {
                move -= transform.right;
            }
               
            // move up and down
            if (kb.eKey.isPressed)
            {
                move += Vector3.up;
            }
                
            if (kb.qKey.isPressed)
            {
                move -= Vector3.up;
            }
                
            // normal movement speed
            float speed = moveSpeed;

            // hold Shift to move faster
            if (kb.leftShiftKey.isPressed)
            {
                speed *= fastMultiplier;
            }

            // move the object
            transform.position += move.normalized * speed * Time.deltaTime;
        }
    }
}
