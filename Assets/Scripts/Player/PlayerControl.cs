using System;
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

    //Events 
    public Action interactWithObject;

    private Vector3 moveDirection = Vector3.zero;
    private float rotationX;
    private CharacterController characterController;
    private bool canMove = true;
    private float horizontal;
    private float vertical;
    private PlayerInput playerInput;
    private float rotationY;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();

        animator = GetComponentInChildren<Animator>();

        // Match the controller height to the standing height.
        characterController.height = defaultHeight;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (characterController == null)
            return;

        // Read keyboard input using the new Input System.
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        Vector2 movement = Vector2.zero;

        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed) movement.y += 1f;
            if (keyboard.sKey.isPressed) movement.y -= 1f;
            if (keyboard.dKey.isPressed) movement.x += 1f;
            if (keyboard.aKey.isPressed) movement.x -= 1f;
        }

        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        bool isRunning =
            keyboard != null && keyboard.leftShiftKey.isPressed;

        bool isCrouching =
            keyboard != null && keyboard.rKey.isPressed && canMove;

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

        // Keep the character grounded and apply gravity while airborne.
        if (characterController.isGrounded && moveDirection.y < 0f)
        {
            moveDirection.y = -2f;
        }
        else
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        characterController.Move(moveDirection * Time.deltaTime);

        // Third-person orbit camera.
        if (canMove && mouse != null && cameraPivot != null)
        {
            Vector2 mouseDelta = mouse.delta.ReadValue();

            // Horizontal orbit.
            rotationY += mouseDelta.x * lookSpeed;

            // Vertical orbit.
            rotationX -= mouseDelta.y * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

            // Rotate the pivot around the player's position.
            cameraPivot.localRotation =
                Quaternion.Euler(rotationX, rotationY, 0f);
        }

        // Update directional locomotion animations.
        if (animator != null)
        {
            animator.SetFloat("MoveX", movement.x, 0.1f, Time.deltaTime);
            animator.SetFloat("MoveY", movement.y, 0.1f, Time.deltaTime);
        }
    }

    private void OnEnable()
    {
        playerInput = GetComponent<PlayerInput>();

        if (playerInput != null)
            playerInput.onActionTriggered += OnInteract;

    }

    private void OnDisable()
    {
        if (playerInput != null)
            playerInput.onActionTriggered -= OnInteract;
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (context.action.name != "Interact")
            return;

        if (context.performed)
        {
            Debug.Log("Weapon picked up!");
            interactWithObject?.Invoke();
        }

    }
}