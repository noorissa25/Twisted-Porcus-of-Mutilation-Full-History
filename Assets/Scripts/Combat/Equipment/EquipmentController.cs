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
            return;

        foreach (SetSlot slot in equipmentBag.Slots)
        {
            if (slot.Item == null)
                continue;

            if (slot.Item.Base == shotgunItemBase)
            {
                EquipShotgun();
                return;
            }
        }

        UnequipCurrentWeapon();
    }

    private void EquipShotgun()
    {
        if (spawnedWeapon != null)
            return;

        if (shotgunPrefab == null)
        {
            Debug.LogWarning(
                "EquipmentController: Shotgun Prefab is not assigned."
            );
            return;
        }

        spawnedWeapon = Instantiate(shotgunPrefab);

        playerControl.EquipWeapon(spawnedWeapon.transform);

        Debug.Log("Shotgun equipped.");
    }

    private void UnequipCurrentWeapon()
    {
        if (spawnedWeapon == null)
            return;

        Destroy(spawnedWeapon);
        spawnedWeapon = null;
    }
}