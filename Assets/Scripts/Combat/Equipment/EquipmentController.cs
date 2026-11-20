using System.Collections;
using UnityEngine;
using GDS.Core;

public class EquipmentController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerControl playerControl;
    [SerializeField] private GDS.Core.UGUI.SetBagView equipmentView;
    [SerializeField] private HerbSystem healingHerb;

    [Header("Weapon Prefabs")]
    [SerializeField] private GameObject shotgunPrefab;
    [SerializeField] private ItemBase shotgunItemBase;

    [SerializeField] private GameObject revolverPrefab;
    [SerializeField] private ItemBase revolverItemBase;

    [Header("Healing Items")]
    [SerializeField] private ItemBase greenHealingItemBase;
    [SerializeField] private ItemBase redHealingItemBase;
    [SerializeField] private ItemBase blueHealingItemBase;

    [Header("Healing Durations")]
    [SerializeField] private float greenDuration = 10f;
    [SerializeField] private float redDuration = 10f;
    [SerializeField] private float blueDuration = 10f;

    private SetBag equipmentBag;
    private GameObject spawnedWeapon;

    private Coroutine activeHealingCoroutine;

    private void Awake()
    {
        if (playerControl == null)
        {
            playerControl = GetComponent<PlayerControl>();
        }
    }

    private void Start()
    {
        if (equipmentView == null)
        {
            Debug.LogWarning(
                "EquipmentController: Equipment View is not assigned."
            );
            return;
        }

        equipmentBag = equipmentView.Bag;

        if (equipmentBag == null)
        {
            Debug.LogWarning(
                "EquipmentController: Equipment SetBag is null. " +
                "Make sure the SetBagView has a SetBag assigned."
            );
            return;
        }

        equipmentBag.OnItemChanged += OnEquipmentChanged;
        equipmentBag.OnCollectionReset += OnEquipmentReset;

        UpdateEquipment();
    }

    private void OnDestroy()
    {
        if (equipmentBag == null)
            return;

        equipmentBag.OnItemChanged -= OnEquipmentChanged;
        equipmentBag.OnCollectionReset -= OnEquipmentReset;
    }

    private void OnEquipmentChanged(SetSlot slot)
    {
        Debug.Log(
            $"Equipment changed: {slot.Key} -> {slot.Item}"
        );

        UpdateEquipment();
    }

    private void OnEquipmentReset()
    {
        UpdateEquipment();
    }

    private void UpdateEquipment()
    {
        if (equipmentBag == null)
            return;

        foreach (SetSlot slot in equipmentBag.Slots)
        {
            if (slot.Key == "Weapon")
            {
                HandleWeaponSlot(slot);
            }
            else if (slot.Key == "Healing Item")
            {
                HandleHealingSlot(slot);
            }
        }
    }

    // =========================================================
    // WEAPON
    // =========================================================

    private void HandleWeaponSlot(SetSlot slot)
    {
        if (slot.Item == null)
        {
            UnequipCurrentWeapon();
            return;
        }

        if (slot.Item.Base == shotgunItemBase)
        {
            EquipWeaponPrefab(
                shotgunPrefab,
                WeaponType.Shotgun
            );

            return;
        }

        if (slot.Item.Base == revolverItemBase)
        {
            EquipWeaponPrefab(
                revolverPrefab,
                WeaponType.Revolver
            );

            return;
        }

        UnequipCurrentWeapon();
    }

    private void EquipWeaponPrefab(
        GameObject weaponPrefab,
        WeaponType weaponType)
    {
        if (weaponPrefab == null)
        {
            Debug.LogWarning(
                "EquipmentController: Weapon prefab is not assigned."
            );
            return;
        }

        UnequipCurrentWeapon();

        spawnedWeapon = Instantiate(weaponPrefab);

        // The original pickup gets made invisible after it's picked up (see ItemInteract),
        // and the copy starts out invisible too, so show the copy
        foreach (Renderer weaponRenderer in spawnedWeapon.GetComponentsInChildren<Renderer>(true))
        {
            weaponRenderer.enabled = true;
        }

        playerControl.SetWeaponType(weaponType);
        playerControl.EquipWeapon(spawnedWeapon.transform);

        Debug.Log(
            "Equipped weapon: " + weaponPrefab.name
        );
    }

    private void UnequipCurrentWeapon()
    {
        // Your original code had this backwards.
        if (spawnedWeapon != null)
        {
            Destroy(spawnedWeapon);
            spawnedWeapon = null;
        }

        if (playerControl != null)
        {
            playerControl.SetWeaponType(WeaponType.None);
        }
    }

    // =========================================================
    // HEALING ITEMS
    // =========================================================

    private void HandleHealingSlot(SetSlot slot)
    {
        if (slot.Item == null)
        {
            return;
        }

        if (slot.Item.Base == greenHealingItemBase)
        {
            StartHealingEffect(
                HerbType.Green,
                greenDuration
            );

            return;
        }

        if (slot.Item.Base == redHealingItemBase)
        {
            StartHealingEffect(
                HerbType.Red,
                redDuration
            );

            return;
        }

        if (slot.Item.Base == blueHealingItemBase)
        {
            StartHealingEffect(
                HerbType.Blue,
                blueDuration
            );

            return;
        }
    }

    private void StartHealingEffect(
        HerbType herbType,
        float duration)
    {
        if (activeHealingCoroutine != null)
        {
            StopCoroutine(activeHealingCoroutine);
        }

        activeHealingCoroutine = StartCoroutine(
            ProcessHealingItem(herbType, duration)
        );
    }

    private IEnumerator ProcessHealingItem(
        HerbType herbType,
        float duration)
    {
        Debug.Log(
            $"Started {herbType} herb effect for {duration} seconds."
        );

        // Apply the effect immediately.
        ApplyHerbEffect(herbType);

        // Wait while the game is actually running.
        yield return new WaitForSeconds(duration);

        Debug.Log(
            $"{herbType} herb duration finished."
        );

        RemoveHealingItemFromEquipment();

        // Do NOT remove the player effect here.
        // The effect is permanent once applied.
        activeHealingCoroutine = null;
    }

    private void ApplyHerbEffect(HerbType herbType)
    {
        switch (herbType)
        {
            case HerbType.Green:
                Debug.Log("Green herb effect applied.");
                // Apply green herb buff/debuff here.
                healingHerb.UseHerb(herbType);
                break;

            case HerbType.Red:
                Debug.Log("Red herb effect applied.");
                // Apply red herb buff/debuff here.
                healingHerb.UseHerb(herbType);
                break;

            case HerbType.Blue:
                Debug.Log("Blue herb effect applied.");
                // Apply blue herb buff/debuff here.
                healingHerb.UseHerb(herbType);
                break;
        }
    }

    private void RemoveHealingItemFromEquipment()
    {
        if (equipmentBag == null)
            return;

        foreach (SetSlot slot in equipmentBag.Slots)
        {
            if (slot.Key != "Healing Item")
                continue;

            if (slot.Item == null)
                return;

            // We found the equipped healing item.
            slot.Clear();

            Debug.Log(
                "Healing item removed from equipment."
            );

            return;
        }
    }
}