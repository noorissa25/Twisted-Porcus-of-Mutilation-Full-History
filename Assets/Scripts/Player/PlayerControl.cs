using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using MagiciansForHire.Combat;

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
    public float lookSpeed = 0.25f;
    public float lookXLimit = 45f;

    [Header("Crouching")]
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchSpeed = 3f;

    [Header("Weapon")]
    public Transform weaponHoldPoint;
    private Transform equippedWeapon;
    public bool HasEquippedWeapon => equippedWeapon != null;
    private WeaponType currentWeapon = WeaponType.None;
    private float pelletKnockback; // Controls the impulse applied per pellet

    [Header("Inventory")]
    public GameObject inventoryPanel;
    private bool inventoryOpen;

    [Header("Mini Map")]
    public GameObject miniMap;
    private bool miniMapOpen = true;

    [Header("Health UI")]
    public GameObject healthBar;
    private bool healthBarOpen = true;

    [Header("Shooting")]
    public GameObject reticle;
    public float shootingRange = 100f;
    public float weaponDamage = 25f;
    public LayerMask shootableLayers = ~0;
    public AudioSource weaponAudioSource;
    public AudioClip weaponShotSound;

    [Header("Muzzle Flash")]
    public GameObject muzzleFlashPrefab;
    public Transform muzzlePoint;
    [Tooltip("YP: Size of the muzzle flash. The effect is made for big guns, so it gets scaled down.")]
    public float muzzleFlashScale = 0.35f;
    [Tooltip("YP: Light up the area around the gun for a moment when it fires")]
    public bool muzzleFlashLight = true;
    public Color muzzleLightColor = new Color(1f, 0.6f, 0.25f, 1f);
    public float muzzleLightDuration = 0.06f;

    [Header("Shotgun Settings")]
    public int pelletsPerShot = 8; // 8 pellets are fired per trigger pull 
    public float pelletSpread = 5f; // Controls how widely the pellets fan out
    public float pelletDamage = 10f; // Each pellet deals 10 damage when it hits
    public float fireCooldown = 0.8f; // Cooldown time between shots fired
    public float shotgunPelletSpread = 5f;
    public int shotgunPelletsPerShot = 8;
    public AudioClip shotgunShotSound;
    public float shotgunDamage = 10f;
    public float shotgunRange = 30f;
    public float shotgunFireCooldown = 0.8f;
    public float shotgunKnockback = 2f;

    [Header("Shotgun Ammo")]
    private int shotgunAmmo = 5;
    private int shotgunReserves = 10;

    [Header("Revolver Settings")]
    public float revolverSpread = 1f;
    public int revolverPelletsPerShot = 1;
    public AudioClip revolverShotSound;
    public float revolverDamage = 2.5f;
    public float revolverRange = 12f;
    public float revolverFireCooldown = 0.8f;
    public float revolverKnockback = 0.4f;

    [Header("Revolver Ammo")]
    private int revolverAmmo = 12;
    private int revolverReserves = 8;

    [Header("Active Weapon Ammo")]
    public int totalAmmo = 0;
    public int totalReserves = 0;
    public int magazineCapacity = 0;
    public int maxReserves = 0;

    [Header("Reload Settings")]
    public float reloadTimePerShell = 0.6f;

    [Header("Upper Body Animation (reload and aim)")]
    [Tooltip("YP: The animator layer that only moves the arms and chest, so the legs can keep walking")]
    public string upperBodyLayerName = "Upper Body";
    [Tooltip("YP: The reload state inside that layer")]
    public string reloadStateName = "Reload";
    [Tooltip("YP: Holds the gun up pointing forward. Used when the player is standing still with a gun.")]
    public string aimStateName = "Aim";
    [Tooltip("YP: The shooting kick on the upper body, used while standing still and aiming")]
    public string fireStateName = "Fire";
    [Tooltip("YP: When armed and standing still, point the gun toward the crosshair instead of holding it low across the body")]
    public bool aimWhenStandingStill = true;
    [Tooltip("YP: How fast the upper body animations fade in and out")]
    public float upperBodyBlendSpeed = 6f;
    private int upperBodyLayerIndex = -1;
    private float upperBodyLayerWeight = 0f;

    // YP: True while the upper body layer is on the Reload state, so we know to go back to Aim afterwards
    private bool upperBodyOnReload = false;

    [Tooltip("YP: While aiming, turn the gun in the hand so the barrel points at the crosshair. The guns' barrels run along their +Z (blue) axis.")]
    public bool pointGunAtCrosshair = true;

    // YP: 0 = gun held the way the animation holds it, 1 = gun fully turned toward the crosshair
    private float aimWeight = 0f;

    [Header("Aiming Hands (IK)")]
    [Tooltip("YP: How far in front of the shoulder joint the back of the shotgun sits (meters)")]
    public float shoulderForwardOffset = 0.05f;
    [Tooltip("YP: How far out in front of the shoulder the revolver is held (meters)")]
    public float revolverReach = 0.45f;
    [Tooltip("YP: How far the revolver is moved from the right shoulder toward the middle of the chest (meters)")]
    public float revolverTowardCenter = 0.12f;

    // YP: Where each wrist goes on the gun, in the gun's own space (before the gun's 0.2 scale, so 0.25 = about 5 cm).
    // The guns point down +Z and +Y is up. Change these in Play mode to line the hands up, then copy the values here.
    [Tooltip("YP: Right wrist on the shotgun, just behind and under the grip")]
    public Vector3 shotgunRightHand = new Vector3(0.1f, -0.15f, -2.1f);
    [Tooltip("YP: Left wrist on the shotgun, under the front of the pump")]
    public Vector3 shotgunLeftHand = new Vector3(-0.25f, 0f, 0.9f);
    [Tooltip("YP: Right wrist on the revolver, under the handle")]
    public Vector3 revolverRightHand = new Vector3(0.05f, -0.25f, -0.8f);
    [Tooltip("YP: Left wrist on the revolver, cupping the right hand")]
    public Vector3 revolverLeftHand = new Vector3(-0.35f, -0.2f, -0.65f);

    [Tooltip("YP: The shotgun model is about 1.25 m long, too long for the left hand to reach the pump. It is shrunk to this much of its size while held (the one lying in the world stays the same).")]
    [Range(0.3f, 1f)] public float shotgunHeldScale = 0.6f;

    [Tooltip("YP: 0 = keep the hand angles from the aim animation, 1 = turn the hands to match the gun (use the offsets below)")]
    [Range(0f, 1f)] public float handRotationWeight = 0f;
    public Vector3 rightHandRotationOffset = Vector3.zero;
    public Vector3 leftHandRotationOffset = Vector3.zero;

    // YP: A box around the equipped gun in its own space, used to find the back of the gun (the stock)
    private Transform boundsWeapon;
    private bool hasWeaponBounds;
    private Bounds weaponBounds;
    private Transform rightShoulder;

    private float nextFireTime = 0f;
    private bool isAmmoFull = true;
    private bool isReloading = false;
    private Vector3 moveDirection = Vector3.zero;
    private float rotationX;
    private float rotationY;

    private CharacterController characterController;
    private bool canMove = true;
    private ItemInteract nearbyInteractable;

    public bool IsArmed { get; private set; }

    // YP: Lets the pause menu check if the inventory is open, so Escape can close it
    public bool IsInventoryOpen
    {
        get
        {
            return inventoryOpen;
        }
    }

    public void SetMovementEnabled(bool enabled)
    {
        canMove = enabled; //enable or diable player movement
    }
    private void Start()
    {
        characterController = GetComponent<CharacterController>();

        animator = GetComponentInChildren<Animator>();

        // YP: -1 means the animator doesn't have the upper body layer, so the reload and aim animations are just skipped
        if (animator != null)
        {
            upperBodyLayerIndex = animator.GetLayerIndex(upperBodyLayerName);

            // YP: The shotgun is put against this shoulder while aiming
            if (animator.isHuman)
            {
                rightShoulder = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            }

            // YP: Hand IK has to run from a script on the same object as the Animator, so add it there
            WeaponHandIK handIK = animator.GetComponent<WeaponHandIK>();
            if (handIK == null)
            {
                handIK = animator.gameObject.AddComponent<WeaponHandIK>();
            }
            handIK.Setup(this);
        }

        characterController.height = defaultHeight;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Hide the reticle at startup
        if (reticle != null)
        {
            reticle.SetActive(false);
        }

        // Initialize the inventory data first, then hide the UI.
        if (inventoryPanel != null)
        {
            GDS.Core.UGUI.ListBagView inventoryView =
                inventoryPanel.GetComponent<GDS.Core.UGUI.ListBagView>();

            if (inventoryView != null)
            {
                inventoryView.Initialize();
            }

            inventoryPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (characterController == null)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;
        Mouse mouse = Mouse.current;

        Vector2 movement = Vector2.zero;

        if ((keyboard != null && keyboard.iKey.wasPressedThisFrame) || (gamepad != null && gamepad.startButton.wasPressedThisFrame))
        {
            // YP: Don't open the inventory on top of the pause menu or the controls screen
            if (!PauseMenu.IsPaused && !MagiciansForHire.UI.ControlsScreen.IsOpen)
            {
                ToggleInventory();
            }
        }

        //if (keyboard != null && (keyboard.rKey.wasPressedThisFrame || gamepad.buttonNorth.wasPressedThisFrame)) causing errors
        if ((keyboard != null && keyboard.rKey.wasPressedThisFrame) || (gamepad != null && gamepad.buttonNorth.wasPressedThisFrame))
        {
            // YP: Also need a gun in hand, otherwise the reload animation would play with empty hands
            if (!isReloading && totalAmmo < magazineCapacity && totalReserves > 0 && !IsGamePaused() && HasEquippedWeapon)
            {
                StartCoroutine(ReloadShotgun());
            }
        }

        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed) movement.y += 1f;
            if (keyboard.sKey.isPressed) movement.y -= 1f;
            if (keyboard.dKey.isPressed) movement.x += 1f;
            if (keyboard.aKey.isPressed) movement.x -= 1f;

            // Interact with the nearby object by pressing E.
            //if (keyboard.eKey.wasPressedThisFrame || gamepad.buttonSouth.wasPressedThisFrame)
            if (keyboard.eKey.wasPressedThisFrame || (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame))
            {
                if (nearbyInteractable != null)
                {
                    Debug.Log("E pressed - interacting with " + nearbyInteractable);

                    nearbyInteractable.Interact();
                }
                else
                {
                    // Debug.Log("E pressed, but no interactable is in range.");
                }
            }
        }

        if (gamepad != null)
        {
            movement = gamepad.leftStick.ReadValue();
        }

        // if (equippedWeapon != null && Mouse.current != null &&
        //     (Mouse.current.leftButton.wasPressedThisFrame || gamepad.rightTrigger.wasPressedThisFrame) &&
        //     !isReloading &&
        //     totalAmmo > 0 &&
        //     Time.time >= nextFireTime)
        // YP: No shooting while the game is paused, otherwise clicking Resume in the pause menu wastes a shot
        if (equippedWeapon != null && ((mouse != null && mouse.leftButton.wasPressedThisFrame) ||
            (gamepad != null && gamepad.rightTrigger.wasPressedThisFrame)) &&
            !IsGamePaused() &&
            !isReloading &&
            totalAmmo > 0 &&
            Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }

        if (movement.sqrMagnitude > 1f)
        {
            movement.Normalize();
        }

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

        // Third-person camera for mouse
        if (canMove && Time.timeScale > 0f && mouse != null && cameraPivot != null)
        {
            Vector2 mouseDelta = mouse.delta.ReadValue();

            // Horizontal mouse movement rotates the player
            rotationY += mouseDelta.x * lookSpeed * 0.08f;

            transform.rotation = Quaternion.Euler(0f, rotationY, 0f);

            // Vertical mouse movement rotates only the camera
            rotationX -= mouseDelta.y * lookSpeed * 0.08f;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

            cameraPivot.localRotation =
                Quaternion.Euler(rotationX, 0f, 0f);
        }

        // Third-person camera for gamepad
        //if (canMove && gamepad.rightStick != null && cameraPivot != null)
        if (canMove && Time.timeScale > 0f && gamepad != null && cameraPivot != null)
        {
            Vector2 rightStickDelta = gamepad.rightStick.ReadValue();

            // Horizontal mouse movement rotates the player
            rotationY += rightStickDelta.x * lookSpeed;

            transform.rotation = Quaternion.Euler(0f, rotationY, 0f);

            // Vertical mouse movement rotates only the camera
            rotationX -= rightStickDelta.y * lookSpeed * 0.5f;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

            cameraPivot.localRotation =
                Quaternion.Euler(rotationX, 0f, 0f);
        }
        if (!canMove)
        {
            movement = Vector2.zero; //prevents walking animations when movement is disabled
        }
        UpdateUpperBodyAnimation(movement);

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
    public void SetNearbyInteractable(ItemInteract interactable)
    {
        nearbyInteractable = interactable;
    }

    // Called when the player leaves that object's range.
    public void ClearNearbyInteractable(ItemInteract interactable)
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

        //// Stop tracking this weapon as a nearby pickup
        //ItemInteract interaction = weaponRoot.GetComponent<ItemInteract>();
        //if (interaction != null)
        //{
        //    ClearNearbyInteractable(interaction);
        //}

        // Stop physics from fighting the hand animation
        Rigidbody rb = weaponRoot.GetComponent<Rigidbody>();

        if (rb != null)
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

        // YP: Shrink the shotgun while it's held so both hands fit on it (see shotgunHeldScale).
        // SetWeaponType is called right before this, so currentWeapon is already the new gun.
        if (currentWeapon == WeaponType.Shotgun)
        {
            weaponRoot.localScale = weaponRoot.localScale * shotgunHeldScale;
        }

        equippedWeapon = weaponRoot;

        // YP: Each gun has its barrel in a different spot, so the muzzle point is found again on the first shot
        muzzlePoint = null;

        if (reticle != null)
        {
            reticle.SetActive(true);
        }

        // Switch to the armed animation state 
        if (animator != null)
        {
            IsArmed = true;
            animator.SetBool("IsArmed", IsArmed);
        }

        Debug.Log("Weapon equipped!");
    }

    // YP: The pause menu, inventory, controls screen and notes all set the time scale to 0 while they are open.
    // The player shouldn't be able to shoot or reload during any of them.
    private bool IsGamePaused()
    {
        if (PauseMenu.IsPaused)
        {
            return true;
        }

        if (Time.timeScale <= 0f)
        {
            return true;
        }

        return false;
    }

    // YP: Closes the inventory if it is open. Called by the pause menu when Escape is pressed.
    public void CloseInventory()
    {
        if (inventoryOpen)
        {
            ToggleInventory();
        }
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

        miniMapOpen = !miniMapOpen;
        miniMap.SetActive(miniMapOpen);

        healthBarOpen = !healthBarOpen;
        healthBar.SetActive(healthBarOpen);

        if (inventoryOpen)
        {
            miniMapOpen = false;
            healthBarOpen = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }
        else
        {
            miniMapOpen = true;
            healthBarOpen = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;
        }

        Debug.Log(inventoryOpen ? "Inventory opened." : "Inventory closed");
    }

    public void PlayShootAnimation()
    {
        if (IsArmed)
        {
            animator.SetTrigger("Shoot");
        }
    }

    private void Shoot()
    {
        if (PuzzleChestInspection.IsAnyChestBeingInspected)
        {
            return; //don't shoot while inspecting the chest
        }
        if (playerCamera == null)
        {
            Debug.LogWarning("Cannot shoot: Player Camera is not assigned!");
            return;
        }

        if (totalAmmo > 0)
        {
            // Play shoot animation
            PlayShootAnimation();
            PlayUpperBodyFire();

            // Play the gunshot sound before checking what the shot hits.
            if (weaponAudioSource != null && weaponShotSound != null)
            {
                weaponAudioSource.PlayOneShot(weaponShotSound);
            }
            else
            {
                Debug.LogWarning(
                    "Gunshot sound cannot play: AudioSource or AudioClip is missing!");
            }

            // Spawn the muzzle flash at the barrel.
            // YP: The muzzle point is found on the first shot, when the player is already holding the gun up to aim
            if (muzzlePoint == null && equippedWeapon != null)
            {
                muzzlePoint = FindOrCreateMuzzlePoint(equippedWeapon);
            }

            if (muzzleFlashPrefab != null && muzzlePoint != null)
            {
                GameObject flash = Instantiate(
                    muzzleFlashPrefab,
                    muzzlePoint.position,
                    muzzlePoint.rotation
                );

                // YP: Make it small, then attach it to the barrel so it moves with the gun
                flash.transform.localScale = Vector3.one * muzzleFlashScale;
                flash.transform.SetParent(muzzlePoint, true);

                Destroy(flash, 1f);
            }

            if (muzzleFlashLight && muzzlePoint != null)
            {
                StartCoroutine(MuzzleLightFlash());
            }

            for (int i = 0; i < pelletsPerShot; i++)
            {
                // Aim through the center of the screen.
                Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

                // Give each pellet a slightly different direction
                float spreadX = Random.Range(-pelletSpread, pelletSpread);

                float spreadY = Random.Range(-pelletSpread, pelletSpread);

                ray.direction = Quaternion.Euler(spreadY, spreadX, 0f) * ray.direction;

                // Find all valid hits and check the nearest one first
                RaycastHit[] hits = Physics.RaycastAll(
                    ray,
                    shootingRange,
                    shootableLayers,
                    QueryTriggerInteraction.Ignore
                );

                System.Array.Sort(
                    hits,
                    (a, b) => a.distance.CompareTo(b.distance)
                );

                bool pelletHitSomething = false;

                foreach (RaycastHit hit in hits)
                {
                    // Ignore the player and anything attached to the player, 
                    // including the weapon held in the player's hand. 
                    if (hit.transform == transform ||
                        hit.transform.IsChildOf(transform))
                    {
                        continue;
                    }

                    pelletHitSomething = true;

                    Debug.Log(
                        "Shot hit: " + hit.collider.name +
                        " at " + hit.point);

                    // YP: Damage the target if it can take damage (monsters, or anything else that is IDamageable)
                    IDamageable target = hit.collider.GetComponentInParent<IDamageable>();

                    if (target != null && target.IsAlive)
                    {
                        // YP: Passing the player as the source lets a monster know who shot it. This way it can come after them
                        DamageInfo damage = new DamageInfo(pelletDamage, hit.point, ray.direction, gameObject);
                        target.TakeDamage(damage);
                    }

                    Debug.DrawLine(
                        ray.origin,
                        hit.point,
                        Color.red,
                        2f);

                    // Apply physical knockback
                    Rigidbody hitRigidbody = hit.collider.GetComponentInParent<Rigidbody>();

                    if (hitRigidbody != null && !hitRigidbody.isKinematic)
                    {
                        Vector3 knockbackDirection = (ray.direction + Vector3.up * 0.15f)
                            .normalized;

                        hitRigidbody.AddForce(
                            knockbackDirection * pelletKnockback,
                            ForceMode.Impulse
                        );
                    }

                    Debug.DrawLine(
                        ray.origin,
                        hit.point,
                        Color.red,
                        2f
                    );

                    // This pellet stops at its first valid hit
                    break;
                }

                if (!pelletHitSomething)
                {
                    Debug.DrawRay(
                        ray.origin,
                        ray.direction * shootingRange,
                        Color.red,
                        2f
                    );
                }
            }

            totalAmmo--;

            Debug.Log("Shotgun fired " + pelletsPerShot + " pellets.");
        }
    }

    // YP: Finds the end of the gun's barrel. If the gun model has a child with "Muzzle" in its name it uses that.
    // Otherwise it guesses: the barrel runs along the longest side of the gun, and the end that points
    // the most toward where the player is aiming is the muzzle. A "MuzzlePoint" object is made there.
    private Transform FindOrCreateMuzzlePoint(Transform weaponRoot)
    {
        foreach (Transform child in weaponRoot.GetComponentsInChildren<Transform>(true))
        {
            if (child.name.ToLower().Contains("muzzle"))
            {
                // YP: Skip muzzle objects that were never moved to the barrel (the revolver's sits at the gun's center)
                if (Vector3.Distance(child.position, weaponRoot.position) > 0.01f)
                {
                    return child;
                }
            }
        }

        Bounds gunBounds;
        if (!TryGetWeaponLocalBounds(weaponRoot, out gunBounds))
        {
            return null;
        }

        // YP: The longest side of the box is the barrel
        Vector3 barrelAxis = Vector3.forward;
        float barrelLength = gunBounds.extents.z;
        if (gunBounds.extents.x > barrelLength)
        {
            barrelAxis = Vector3.right;
            barrelLength = gunBounds.extents.x;
        }
        if (gunBounds.extents.y > barrelLength)
        {
            barrelAxis = Vector3.up;
            barrelLength = gunBounds.extents.y;
        }

        // YP: Pick the end of the barrel that points toward where the player is aiming
        Vector3 aimDirection = transform.forward;
        if (playerCamera != null)
        {
            aimDirection = playerCamera.transform.forward;
        }

        Vector3 barrelDirection = weaponRoot.TransformDirection(barrelAxis);
        if (Vector3.Dot(barrelDirection, aimDirection) < 0f)
        {
            barrelAxis = -barrelAxis;
            barrelDirection = -barrelDirection;
        }

        GameObject muzzleObject = new GameObject("MuzzlePoint");
        muzzleObject.transform.SetParent(weaponRoot, false);
        muzzleObject.transform.localPosition = gunBounds.center + barrelAxis * barrelLength;
        muzzleObject.transform.rotation = Quaternion.LookRotation(barrelDirection.normalized, Vector3.up);

        return muzzleObject.transform;
    }

    // YP: Puts the corners of every mesh into the gun's own space, so we get a box around the whole gun.
    // Returns false if the gun has no meshes.
    private bool TryGetWeaponLocalBounds(Transform weaponRoot, out Bounds gunBounds)
    {
        gunBounds = new Bounds();
        bool hasBounds = false;

        MeshFilter[] meshFilters = weaponRoot.GetComponentsInChildren<MeshFilter>();
        foreach (MeshFilter meshFilter in meshFilters)
        {
            if (meshFilter.sharedMesh == null)
            {
                continue;
            }

            Bounds meshBounds = meshFilter.sharedMesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                // YP: i goes through all 8 corners, each bit picks the low or high side of one axis
                Vector3 corner = meshBounds.min;
                if ((i & 1) != 0)
                {
                    corner.x = meshBounds.max.x;
                }
                if ((i & 2) != 0)
                {
                    corner.y = meshBounds.max.y;
                }
                if ((i & 4) != 0)
                {
                    corner.z = meshBounds.max.z;
                }

                Vector3 worldCorner = meshFilter.transform.TransformPoint(corner);
                Vector3 localCorner = weaponRoot.InverseTransformPoint(worldCorner);

                if (!hasBounds)
                {
                    gunBounds = new Bounds(localCorner, Vector3.zero);
                    hasBounds = true;
                }
                else
                {
                    gunBounds.Encapsulate(localCorner);
                }
            }
        }

        return hasBounds;
    }

    // YP: A quick orange light at the barrel, so the shot lights up the dark hallways for a moment
    private IEnumerator MuzzleLightFlash()
    {
        GameObject lightObject = new GameObject("MuzzleLight");
        lightObject.transform.SetParent(muzzlePoint, false);

        Light flashLight = lightObject.AddComponent<Light>();
        flashLight.type = LightType.Point;
        flashLight.color = muzzleLightColor;
        flashLight.range = 5f;
        flashLight.intensity = 3f;

        yield return new WaitForSeconds(muzzleLightDuration);

        // YP: The gun might have been unequipped (and the light destroyed with it) while we waited
        if (lightObject != null)
        {
            Destroy(lightObject);
        }
    }

    // YP: Starts the reload animation from the beginning on the upper body layer
    private void StartReloadAnimation()
    {
        if (animator == null || upperBodyLayerIndex < 0)
        {
            return;
        }

        animator.Play(reloadStateName, upperBodyLayerIndex, 0f);
        upperBodyOnReload = true;
    }

    // YP: The upper body layer is used for two things:
    //   - Reloading: plays the reload on the arms (the clip loops for as many shells as are being loaded)
    //   - Standing still with a gun: holds the gun up pointing forward, instead of the low rifle idle
    // When walking or running it fades out so the normal armed animations play.
    private void UpdateUpperBodyAnimation(Vector2 movement)
    {
        if (animator == null || upperBodyLayerIndex < 0)
        {
            return;
        }

        bool standingStill = movement.sqrMagnitude < 0.01f;
        bool wantsToAim = aimWhenStandingStill && HasEquippedWeapon && standingStill;

        float targetWeight = 0f;
        if (isReloading)
        {
            targetWeight = 1f;
        }
        else if (wantsToAim)
        {
            // YP: Coming out of a reload, blend back into the aim pose
            if (upperBodyOnReload)
            {
                animator.CrossFadeInFixedTime(aimStateName, 0.2f, upperBodyLayerIndex);
                upperBodyOnReload = false;
            }

            targetWeight = 1f;
        }

        upperBodyLayerWeight = Mathf.MoveTowards(upperBodyLayerWeight, targetWeight, upperBodyBlendSpeed * Time.deltaTime);
        animator.SetLayerWeight(upperBodyLayerIndex, upperBodyLayerWeight);

        // YP: Only point the gun at the crosshair while aiming, not while reloading
        float aimTarget = 0f;
        if (wantsToAim && !isReloading)
        {
            aimTarget = 1f;
        }
        aimWeight = Mathf.MoveTowards(aimWeight, aimTarget, upperBodyBlendSpeed * Time.deltaTime);
    }

    // YP: LateUpdate runs after the Animator has posed the hands, so we can turn the gun afterwards
    private void LateUpdate()
    {
        AimWeaponAtCrosshair();
    }

    // YP: The aim pose puts the arms up, but the gun's angle in the hand comes from the hold point,
    // so the barrel ended up pointing up and to the left. While aiming, this places the gun so it points
    // at whatever is under the crosshair (see GetAimedWeaponPose), and WeaponHandIK puts the hands on it.
    private void AimWeaponAtCrosshair()
    {
        if (equippedWeapon == null)
        {
            return;
        }

        // YP: Start from the way the hand holds the gun this frame
        equippedWeapon.localPosition = Vector3.zero;
        equippedWeapon.localRotation = Quaternion.identity;

        if (!pointGunAtCrosshair || aimWeight <= 0f || playerCamera == null)
        {
            return;
        }

        Vector3 aimedPosition;
        Quaternion aimedRotation;
        if (!GetAimedWeaponPose(out aimedPosition, out aimedRotation))
        {
            return;
        }

        Vector3 handPosition = equippedWeapon.position;
        Quaternion handRotation = equippedWeapon.rotation;

        equippedWeapon.rotation = Quaternion.Slerp(handRotation, aimedRotation, aimWeight);
        equippedWeapon.position = Vector3.Lerp(handPosition, aimedPosition, aimWeight);
    }

    // YP: Where the gun goes while aiming, pointing at the crosshair:
    //   - Shotgun: the back of the stock sits against the right shoulder, like a rifle
    //   - Revolver: held out in front of the chest with both hands
    // The hands are then moved onto the gun by WeaponHandIK, so the gun decides where the hands go
    // instead of the other way around.
    private bool GetAimedWeaponPose(out Vector3 position, out Quaternion rotation)
    {
        position = Vector3.zero;
        rotation = Quaternion.identity;

        if (equippedWeapon == null || rightShoulder == null || playerCamera == null || !UpdateWeaponBounds())
        {
            return false;
        }

        // YP: Where the gun is held from
        Vector3 holdPoint = rightShoulder.position;
        if (currentWeapon == WeaponType.Revolver)
        {
            Vector3 aimForward = playerCamera.transform.forward;
            holdPoint = rightShoulder.position + aimForward * revolverReach - transform.right * revolverTowardCenter;
        }

        Vector3 aimDirection = GetCrosshairPoint() - holdPoint;
        if (aimDirection.sqrMagnitude < 0.0001f)
        {
            return false;
        }

        // YP: The guns' barrels run along their +Z axis, so point +Z at the crosshair and keep the gun upright
        rotation = Quaternion.LookRotation(aimDirection.normalized, Vector3.up);

        // YP: The point on the gun that sits at the hold point
        Vector3 anchorLocal;
        Vector3 offset = Vector3.zero;
        if (currentWeapon == WeaponType.Revolver)
        {
            anchorLocal = revolverRightHand;
        }
        else
        {
            anchorLocal = new Vector3(weaponBounds.center.x, weaponBounds.center.y, weaponBounds.min.z);
            offset = rotation * Vector3.forward * shoulderForwardOffset;
        }

        position = holdPoint + offset - rotation * Vector3.Scale(anchorLocal, equippedWeapon.lossyScale);
        return true;
    }

    // YP: Called by WeaponHandIK (on the character model) while the Animator works out the pose.
    // Gives where each wrist should go on the gun and how much (0 = not aiming, 1 = fully aiming).
    public bool GetHandIKTargets(out Vector3 rightPosition, out Quaternion rightRotation,
        out Vector3 leftPosition, out Quaternion leftRotation, out float positionWeight, out float rotationWeight)
    {
        rightPosition = Vector3.zero;
        leftPosition = Vector3.zero;
        rightRotation = Quaternion.identity;
        leftRotation = Quaternion.identity;
        positionWeight = 0f;
        rotationWeight = 0f;

        if (!enabled || !pointGunAtCrosshair || aimWeight <= 0f)
        {
            return false;
        }

        Vector3 gunPosition;
        Quaternion gunRotation;
        if (!GetAimedWeaponPose(out gunPosition, out gunRotation))
        {
            return false;
        }

        Vector3 rightLocal = shotgunRightHand;
        Vector3 leftLocal = shotgunLeftHand;
        if (currentWeapon == WeaponType.Revolver)
        {
            rightLocal = revolverRightHand;
            leftLocal = revolverLeftHand;
        }

        Vector3 gunScale = equippedWeapon.lossyScale;
        rightPosition = gunPosition + gunRotation * Vector3.Scale(rightLocal, gunScale);
        leftPosition = gunPosition + gunRotation * Vector3.Scale(leftLocal, gunScale);
        rightRotation = gunRotation * Quaternion.Euler(rightHandRotationOffset);
        leftRotation = gunRotation * Quaternion.Euler(leftHandRotationOffset);
        positionWeight = aimWeight;
        rotationWeight = aimWeight * handRotationWeight;
        return true;
    }

    // YP: Works out the box around the equipped gun once per gun. Returns false if the gun has no meshes.
    private bool UpdateWeaponBounds()
    {
        if (boundsWeapon != equippedWeapon)
        {
            boundsWeapon = equippedWeapon;
            hasWeaponBounds = TryGetWeaponLocalBounds(equippedWeapon, out weaponBounds);
        }

        return hasWeaponBounds;
    }

    // YP: The spot in the world under the crosshair (same ray the shots use)
    private Vector3 GetCrosshairPoint()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        // YP: Hits closer than the gun (like a wall right behind the player) would make the gun point backwards
        float minDistance = Vector3.Distance(ray.origin, equippedWeapon.position) + 1f;

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, shootingRange, shootableLayers, QueryTriggerInteraction.Ignore))
        {
            if (hit.distance > minDistance && !hit.transform.IsChildOf(transform))
            {
                return hit.point;
            }
        }

        return ray.origin + ray.direction * shootingRange;
    }

    // YP: While aiming, the upper body layer covers the base layer's shooting animation.
    // So the shooting kick is also played on the upper body layer. It goes back to Aim by itself when done.
    private void PlayUpperBodyFire()
    {
        if (animator == null || upperBodyLayerIndex < 0)
        {
            return;
        }

        if (upperBodyOnReload || upperBodyLayerWeight <= 0f)
        {
            return;
        }

        animator.Play(fireStateName, upperBodyLayerIndex, 0f);
    }

    // YP: PlayerHealth turns this script off when the player dies.
    // Drop the upper body layer so the death animation plays on the whole body.
    private void OnDisable()
    {
        if (animator != null && upperBodyLayerIndex >= 0)
        {
            upperBodyLayerWeight = 0f;
            animator.SetLayerWeight(upperBodyLayerIndex, 0f);
        }

        aimWeight = 0f;
        if (equippedWeapon != null)
        {
            equippedWeapon.localRotation = Quaternion.identity;
        }
    }

    private IEnumerator ReloadShotgun()
    {
        isReloading = true;
        StartReloadAnimation();

        Debug.Log("Shotgun is reloading...");

        while (totalAmmo < magazineCapacity && totalReserves > 0)
        {
            // Wait before inserting the next shell
            yield return new WaitForSeconds(reloadTimePerShell);

            totalAmmo++;
            totalReserves--;

            Debug.Log("Shell loaded: " + totalAmmo + "/" + magazineCapacity + " | " + "Reserve shells: " + totalReserves);

        }

        isReloading = false;

        Debug.Log("Shotgun finished reloading!");
    }

    private void SaveCurrentWeaponAmmo()
    {
        switch (currentWeapon)
        {
            case WeaponType.Shotgun:
                shotgunAmmo = totalAmmo;
                shotgunReserves = totalReserves;
                break;

            case WeaponType.Revolver:
                revolverAmmo = totalAmmo;
                revolverReserves = totalReserves;
                break;
        }
    }

    public void SetWeaponType(WeaponType weaponType)
    {
        // Save the previous weapon's ammunition before switching.
        SaveCurrentWeaponAmmo();

        currentWeapon = weaponType;

        switch (currentWeapon)
        {
            case WeaponType.Shotgun:
                fireCooldown = 0.8f;
                magazineCapacity = 5;
                maxReserves = 17;

                // Restore the shotgun's saved ammunition.
                totalAmmo = shotgunAmmo;
                totalReserves = shotgunReserves;

                weaponShotSound = shotgunShotSound;
                pelletSpread = shotgunPelletSpread;
                pelletsPerShot = shotgunPelletsPerShot;
                shootingRange = shotgunRange;
                pelletDamage = shotgunDamage;
                pelletKnockback = shotgunKnockback;
                break;

            case WeaponType.Revolver:
                fireCooldown = 0.35f;
                magazineCapacity = 12;
                maxReserves = 25;

                // Restore the revolver's saved ammunition.
                totalAmmo = revolverAmmo;
                totalReserves = revolverReserves;

                weaponShotSound = revolverShotSound;
                pelletSpread = revolverSpread;
                pelletsPerShot = revolverPelletsPerShot;
                shootingRange = revolverRange;
                pelletDamage = revolverDamage;
                break;

            case WeaponType.None:
                totalAmmo = 0;
                totalReserves = 0;
                magazineCapacity = 0;
                maxReserves = 0;
                weaponShotSound = null;
                break;
        }

        Debug.Log(
            $"Equipped {currentWeapon}: " +
            $"{totalAmmo}/{magazineCapacity} | Reserves: {totalReserves}"
        );
    }

    public bool AddAmmo(WeaponType targetWeapon, int amount)
    {
        // Only add ammo if the player's reserve capacity is not full and has that weapon type attached
        if (currentWeapon != targetWeapon)
        {
            Debug.Log("Cannot pick up " + targetWeapon + " ammo while holding " + currentWeapon);
            return false;
        }

        // Don't pick up ammo if reserves are full
        if (totalReserves >= maxReserves)
        {
            Debug.Log(targetWeapon + " reserves are already full (" + totalReserves + "/" + maxReserves + ").");
            return false;
        }

        totalReserves = Mathf.Clamp(totalReserves + amount, 0, maxReserves);
        Debug.Log("Picked up " + amount + " ammo. Reserves: " + totalReserves + "/" + maxReserves);
        return true;
    }
}