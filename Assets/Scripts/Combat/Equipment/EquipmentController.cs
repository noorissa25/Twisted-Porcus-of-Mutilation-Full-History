using UnityEngine;
using GDS.Core;

public class EquipmentController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerControl playerControl;
    [SerializeField] private GDS.Core.UGUI.SetBagView equipmentView;

    [Header("Weapon Prefabs")]
    [SerializeField] private GameObject shotgunPrefab;
    [SerializeField] private ItemBase shotgunItemBase;

    [SerializeField] private GameObject revolverPrefab;
    [SerializeField] private ItemBase revolverItemBase;

    [Header("Healing Prefabs")]
    [SerializeField] private GameObject greenHealingPrefab;
    [SerializeField] private ItemBase greenHealingItemBase;
    [SerializeField] private GameObject redHealingPrefab;
    [SerializeField] private ItemBase redHealingItemBase;
    [SerializeField] private GameObject blueHealingPrefab;
    [SerializeField] private ItemBase blueHealingItemBase;

    private SetBag equipmentBag;
    private GameObject spawnedWeapon;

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
            Debug.LogWarning("EquipmentController: Equipment View is not assigned.");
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
        {
            return;
        }

        foreach (SetSlot slot in equipmentBag.Slots)
        {
            if (slot.Key != "Weapon")
            {
                continue;
            }
            
            if (slot.Item == null)
            { 
                UnequipCurrentWeapon();
                return;
            }

            if (slot.Item.Base == shotgunItemBase)
            {
                EquipWeaponPrefab(shotgunPrefab, WeaponType.Shotgun);
                return;
            }

            if (slot.Item.Base == revolverItemBase)
            {
                EquipWeaponPrefab(revolverPrefab, WeaponType.Revolver);
                return;
            }

            UnequipCurrentWeapon();
            return;
        }

        UnequipCurrentWeapon();
    }

    private void EquipWeaponPrefab(GameObject weaponPrefab, WeaponType weaponType)
    {
        if (weaponPrefab == null)
        {
            Debug.LogWarning(
                "EquipmentController: Weapon prefab is not assigned."
            );
            return;
        }

        // Remove the currently equipped weapon.
        UnequipCurrentWeapon();

        // Spawn the new weapon.
        spawnedWeapon = Instantiate(weaponPrefab);

        // Tell PlayerControl what weapon is equipped
        playerControl.SetWeaponType(weaponType);

        // Give it to the player's hand.
        playerControl.EquipWeapon(spawnedWeapon.transform);

        Debug.Log("Equipped weapon: " + weaponPrefab.name);
    }

    private void UnequipCurrentWeapon()
    {
        if (spawnedWeapon == null)
        {
            Destroy(spawnedWeapon);
            spawnedWeapon = null;
        }

        playerControl.SetWeaponType(WeaponType.None);
    }
}