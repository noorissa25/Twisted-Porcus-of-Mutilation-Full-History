using UnityEngine;

[CreateAssetMenu(fileName = "GunConfig", menuName = "Scriptable Objects/GunConfig")]
public class GunConfig : ScriptableObject
{
    public string gunName;
    public GunType gunType;
    public bool continuousFiring = false;
    public Sprite reticule;
    [Header("Gun Numbers")]
    public float baseFiringRate;
    public int baseAmmoCapacity;
    public int requiredOverrideLevel;
    public Vector3 baseRecoil;


    public enum GunType
    {
        Pistol, 
        Assault, 
        Sniper, 
        Shotgun, 
        Special
    }
}
