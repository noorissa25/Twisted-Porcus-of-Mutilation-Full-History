using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerControl : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public Transform cameraPivot;
    public Animator animator;

    [Header("Movement")]
    public float walkSpeed = 6f;
    public float runSpeed = 12f;
    public float gravity = 10f;

    [Header("Mouse Look")]
    public float lookSpeed = 2f;
    public float lookXLimit = 45f;

    [Header("Crouching")]
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchSpeed = 3f;

    [Header("Weapon")]
    public Transform weaponHoldPoint;
    private Transform equippedWeapon;

    [Header("Inventory")]
    public GameObject inventoryPanel;
    private bool inventoryOpen;

    private Vector3 moveDirection = Vector3.zero;
    private float rotationX;
    private float rotationY;

    private CharacterController characterController;
    private bool canMove = true;
    private WeaponInteract nearbyInteractable;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();

        animator = GetComponentInChildren<Animator>();

        characterController.height = defaultHeight;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (characterController == null)
            return;

        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        Vector2 movement = Vector2.zero;

        if (keyboard != null && keyboard.pKey.wasPressedThisFrame) 
        {
            ToggleInventory();
        }

        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed) movement.y += 1f;
            if (keyboard.sKey.isPressed) movement.y -= 1f;
            if (keyboard.dKey.isPressed) movement.x += 1f;
            if (keyboard.aKey.isPressed) movement.x -= 1f;

            // Interact with the nearby object by pressing E.
            if (keyboard.eKey.wasPressedThisFrame)
            {
                if (nearbyInteractable != null)
                {
                    Debug.Log("E pressed - interacting with "
                              + nearbyInteractable.name);

                    nearbyInteractable.Interact();
                }
                else
                {
                    Debug.Log(
                        "E pressed, but no interactable is in range.");
                }
            }
        }

        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        bool isRunning =
            keyboard != null && keyboard.leftShiftKey.isPressed;

        bool isCrouching =
            keyboard != null &&
            keyboard.rKey.isPressed &&
            canMove;

        float speed = isCrouching
            ? crouchSpeed
            : (isRunning ? runSpeed : walkSpeed);

        characterController.height =
            isCrouching ? crouchHeight : defaultHeight;

        if (canMove)
        {
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;

            Vector3 horizontalMovement =
                (forward * movement.y + right * movement.x) * speed;

            moveDirection.x = horizontalMovement.x;
            moveDirection.z = horizontalMovement.z;
        }
        else
        {
            moveDirection.x = 0f;
            moveDirection.z = 0f;
        }

        // Gravity
        if (characterController.isGrounded && moveDirection.y < 0f)
        {
            moveDirection.y = -2f;
        }
        else
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        characterController.Move(moveDirection * Time.deltaTime);

        // Third-person camera
        if (canMove && mouse != null && cameraPivot != null)
        {
            Vector2 mouseDelta = mouse.delta.ReadValue();

            rotationY += mouseDelta.x * lookSpeed;

            rotationX -= mouseDelta.y * lookSpeed;
            rotationX = Mathf.Clamp(
                rotationX, -lookXLimit, lookXLimit);

            cameraPivot.localRotation =
                Quaternion.Euler(rotationX, rotationY, 0f);
        }

        // Locomotion animations
        if (animator != null)
        {
            animator.SetFloat(
                "MoveX", movement.x, 0.1f, Time.deltaTime);

            animator.SetFloat(
                "MoveY", movement.y, 0.1f, Time.deltaTime);
        }
    }

    // Called by an interactable when the player enters its range.
    public void SetNearbyInteractable(
        WeaponInteract interactable)
    {
        nearbyInteractable = interactable;
    }

    // Called when the player leaves that object's range.
    public void ClearNearbyInteractable(
        WeaponInteract interactable)
    {
        if (nearbyInteractable == interactable)
        {
            nearbyInteractable = null;
        }
    }

    public void EquipWeapon(Transform weaponRoot)
    {
        if ((weaponRoot == null) || weaponHoldPoint == null)
        {
            Debug.LogWarning(
                "Cannot equip weapon: hold pint is not assigned.");
            return;
        }

        // Stop tracking this weapon as a nearby pickup
        WeaponInteract interaction = weaponRoot.GetComponent<WeaponInteract>();

        if (interaction != null)
        {
            ClearNearbyInteractable(interaction);
        }

        // Stop physics from fighting the hand animation
        Rigidbody rb = weaponRoot.GetComponent<Rigidbody>();

        if(rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.detectCollisions = false;
        }

        // Disable the pickup and physical colliders while held
        foreach (Collider col in weaponRoot.GetComponentsInChildren<Collider>(true))
        {
            col.enabled = false;
        }

        // Attach the weapon to the hand 
        weaponRoot.SetParent(weaponHoldPoint, false);
        weaponRoot.localPosition = Vector3.zero;
        weaponRoot.localRotation = Quaternion.identity;

        equippedWeapon = weaponRoot;
        
        // Switch to the armed animation state 
        if (animator != null)
        {
            animator.SetBool("IsArmed", true);
        }

        Debug.Log("Weapon equipped!");
    }

    private void ToggleInventory()
    {
        if (inventoryPanel == null)
        {
            Debug.LogWarning("Inventory Panel is not assigned.");
            return;
        }

        inventoryOpen = !inventoryOpen;
        inventoryPanel.SetActive(inventoryOpen);

        if (inventoryOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        Debug.Log(inventoryOpen ? "Inventory opened." : "Inventory closed");
    }
}
