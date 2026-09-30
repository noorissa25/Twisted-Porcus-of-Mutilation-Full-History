namespace MagiciansForHire.Combat
{
    // Interface class for anything that is damageable. Damagable is anything that can be hurt like monsters, the player, other objects
    // Any class that claims to be IDamageable must have an isAlive variable and a TakeDamage() function.
    // If you want a class to inherit IDamageable, do what I did for Health.cs: public class Health : MonoBehaviour, IDamageable
    // Yash: When we add weapons (e.g. a gun), we should have weapons look for this instead of a specific class.

    public interface IDamageable
    {
        bool IsAlive 
        { 
            get; 
        }
        void TakeDamage(DamageInfo damage);
    }
}
