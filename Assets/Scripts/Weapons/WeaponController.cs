using UnityEngine;
using ShadowEscape.Core;
using ShadowEscape.Inventory;

namespace ShadowEscape.Weapons
{
    public class WeaponController : MonoBehaviour
    {
        public WeaponData currentWeapon;
        public Transform firePoint;
        public GameObject projectilePrefab; // Used if not hitscan

        private float nextFireTime = 0f;

        private void Update()
        {
            if (currentWeapon == null) return;

            if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
            {
                Fire();
                nextFireTime = Time.time + currentWeapon.fireRate;
            }
        }

        private void Fire()
        {
            // Publish sound event for AI hearing
            EventBus.Publish(new AI.SoundEvent { position = transform.position, radius = currentWeapon.noiseRadius });

            if (currentWeapon.weaponType == WeaponType.Melee)
            {
                MeleeAttack();
            }
            else
            {
                // Simple implementation, check if we want hitscan or projectile
                ShootProjectile();
            }
        }

        private void MeleeAttack()
        {
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(firePoint.position, 1f);
            foreach (var enemy in hitEnemies)
            {
                IDamageable damageable = enemy.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    damageable.TakeDamage(currentWeapon.baseDamage);
                }
            }
        }

        private void ShootProjectile()
        {
            if (projectilePrefab != null)
            {
                GameObject proj = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
                Projectile p = proj.GetComponent<Projectile>();
                if (p != null)
                {
                    p.damage = currentWeapon.baseDamage;
                }
            }
        }
    }
}
