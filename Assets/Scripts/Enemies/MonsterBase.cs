using UnityEngine;

namespace LightNShadowSurvivor
{
    public class MonsterBase : MonoBehaviour
    {
        [SerializeField] protected float maxHealth = 100f;
        [SerializeField] protected float expReward = 20f;
        protected float currentHealth;

        public event System.Action OnDeath;

        protected virtual void Awake()
        {
            currentHealth = maxHealth;
        }

        public virtual void ModifyHealth(float amount)
        {
            currentHealth += amount;
            if (currentHealth <= 0)
            {
                Die();
            }
        }

        protected virtual void Die()
        {
            if (CharacterStatsManager.Instance != null)
            {
                CharacterStatsManager.Instance.AddExp(expReward);
            }

            if (OnDeath != null)
            {
                OnDeath.Invoke();
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
