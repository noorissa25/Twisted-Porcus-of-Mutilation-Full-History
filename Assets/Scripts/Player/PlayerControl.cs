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

    [Header("Revolver Settings")]
    public float revolverSpread = 1f;
    public int revolverPelletsPerShot = 1;
    public AudioClip revolverShotSound;
    public float revolverDamage = 2.5f;
    public float revolverRange = 12f;
    public float revolverFireCooldown = 0.8f;
    public float revolverKnockback = 0.4f;

    [Header("Ammo")]
    public int magazineCapacity = 6; // Max number of shells loaded
    public int totalAmmo = 6; // Number of shells currently loaded
    public int totalReserves = 10;

    [Header("Reload Settings")]
    public float reloadTimePerShell = 0.6f;

    [Header("Reload Animation")]
    [Tooltip("YP: The animator layer that plays the reload on the arms and chest only, so the legs can keep walking")]
    public string reloadLayerName = "Upper Body";
    [Tooltip("YP: The reload state inside that layer")]
    public string reloadStateName = "Reload";
    [Tooltip("YP: How fast the reload animation fades in and out")]
    public float reloadBlendSpeed = 6f;
    private int reloadLayerIndex = -1;
    private float reloadLayerWeight = 0f;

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

    private void Start()
    {
        characterController = GetComponent<CharacterController>();

        animator = GetComponentInChildren<Animator>();

        // YP: -1 means the animator doesn't have the reload layer, so the reload animation is just skipped
        if (animator != null)
        {
            reloadLayerIndex = animator.GetLayerIndex(reloadLayerName);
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

        UpdateReloadAnimation();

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
                return child;
            }
        }

        MeshFilter[] meshFilters = weaponRoot.GetComponentsInChildren<MeshFilter>();
        if (meshFilters.Length == 0)
        {
            return null;
        }

        // YP: Put the corners of every mesh into the gun's own space, so we get a box around the whole gun
        bool hasBounds = false;
        Bounds gunBounds = new Bounds();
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

        if (!hasBounds)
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
        if (animator == null || reloadLayerIndex < 0)
        {
            return;
        }

        animator.Play(reloadStateName, reloadLayerIndex, 0f);
    }

    // YP: Fades the upper body layer in while reloading and back out when done.
    // The reload clip loops, so it keeps going for as many shells as are being loaded.
    private void UpdateReloadAnimation()
    {
        if (animator == null || reloadLayerIndex < 0)
        {
            return;
        }

        float targetWeight = 0f;
        if (isReloading)
        {
            targetWeight = 1f;
        }

        reloadLayerWeight = Mathf.MoveTowards(reloadLayerWeight, targetWeight, reloadBlendSpeed * Time.deltaTime);
        animator.SetLayerWeight(reloadLayerIndex, reloadLayerWeight);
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

    public void SetWeaponType(WeaponType weaponType)
    {
        currentWeapon = weaponType; 

        switch (currentWeapon)
        {
            case WeaponType.Shotgun:
                fireCooldown = 0.8f;
                magazineCapacity = 5;
                totalAmmo = magazineCapacity;
                totalReserves = 10;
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
                totalAmmo = magazineCapacity;
                totalReserves = 8;
                weaponShotSound = revolverShotSound;
                pelletSpread = revolverSpread;
                pelletsPerShot = revolverPelletsPerShot;
                shootingRange = revolverRange;
                pelletDamage = revolverDamage;
                break;

            case WeaponType.None:
                totalAmmo = 0;
                weaponShotSound = null;
                break;
        }
    }
}