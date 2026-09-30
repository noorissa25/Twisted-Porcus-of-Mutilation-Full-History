using UnityEngine;

// Yash: use this namespace for anything that can take damage
namespace MagiciansForHire.Combat
{
    public readonly struct DamageInfo
    {
        // How much health to remove
        public readonly float Amount;

        // World position of the hit. If this is unknown, then just zero it.
        public readonly Vector3 HitPoint;

        // This is the direction the damage was travelling in from the attacked to the victim. Zero this out if unknown.
        public readonly Vector3 Direction;

        // Who caused the damage? Player? the owner of a projectile (e.g. gun)? A trap? This can be null.
        public readonly GameObject Source;

        // Constructor for the struct
        public DamageInfo(float amount, Vector3 hitPoint = default, Vector3 direction = default, GameObject source = null)
        {
            Amount = amount;
            HitPoint = hitPoint;
            Direction = direction;
            Source = source;
        }

        // For debug
        public override string ToString()
        {
            string sourceName;

            if (Source)
            {
                sourceName = Source.name;
            }
            else
            {
                sourceName = "unknown";
            }
            
            return $"{Amount:0.#} dmg from {sourceName}";
        }
    }
}
