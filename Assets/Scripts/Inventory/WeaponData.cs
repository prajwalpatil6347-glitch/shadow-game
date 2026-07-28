using UnityEngine;

namespace ShadowEscape.Inventory
{
    public enum WeaponType
    {
        Melee,
        Pistol,
        Shotgun,
        AssaultRifle,
        Sniper,
        Energy
    }

    [CreateAssetMenu(fileName = "New Weapon", menuName = "ShadowEscape/Inventory/Weapon")]
    public class WeaponData : ItemData
    {
        public WeaponType weaponType;
        public float baseDamage;
        public float fireRate;
        public float reloadTime;
        public int maxAmmo;
        public float noiseRadius = 15f; // For stealth detection
        
        [Header("Durability")]
        public bool hasDurability;
        public float maxDurability = 100f;
    }
}
