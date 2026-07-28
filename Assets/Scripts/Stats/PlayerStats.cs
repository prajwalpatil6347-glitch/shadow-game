using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.Stats
{
    public class PlayerStats : MonoBehaviour
    {
        [Header("Health")]
        public float maxHealth = 100f;
        public float currentHealth;

        [Header("Stamina")]
        public float maxStamina = 100f;
        public float currentStamina;
        public float staminaRegenRate = 10f;
        
        [Header("Energy (for abilities)")]
        public float maxEnergy = 100f;
        public float currentEnergy;

        private void Start()
        {
            currentHealth = maxHealth;
            currentStamina = maxStamina;
            currentEnergy = maxEnergy;
        }

        private void Update()
        {
            RegenerateStamina();
        }

        public void TakeDamage(float amount)
        {
            currentHealth -= amount;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            EventBus.Publish(new PlayerHealthChangedEvent { CurrentHealth = currentHealth, MaxHealth = maxHealth });

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        public void Heal(float amount)
        {
            currentHealth += amount;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
            
            EventBus.Publish(new PlayerHealthChangedEvent { CurrentHealth = currentHealth, MaxHealth = maxHealth });
        }

        public bool UseStamina(float amount)
        {
            if (currentStamina >= amount)
            {
                currentStamina -= amount;
                return true;
            }
            return false;
        }

        private void RegenerateStamina()
        {
            if (currentStamina < maxStamina)
            {
                currentStamina += staminaRegenRate * Time.deltaTime;
                currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
            }
        }

        private void Die()
        {
            Debug.Log("Player Died!");
            EventBus.Publish(new PlayerDiedEvent());
        }
    }
}
