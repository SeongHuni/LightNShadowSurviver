using UnityEngine;
using System;

namespace LightNShadowSurvivor
{
    public class CharacterStatsManager : MonoBehaviour
    {
        public static CharacterStatsManager Instance { get; private set; }

        [Header("Player Stats")]
        public float flashlightIntensity = 10f;
        public float flashlightAngle = 45f;
        public int maxHealth = 100;
        public int currentHealth;
        public float moveSpeed = 6f;

        [Header("Leveling")]
        public int level = 1;
        public float currentExp = 0;
        public float expToNextLevel = 100f;

        // Events for UI and Player integration
        public static event Action<float> OnIntensityChanged;
        public static event Action<float> OnAngleChanged;
        public static event Action<int, int> OnHealthChanged; // Current, Max
        public static event Action<float> OnMoveSpeedChanged;
        public static event Action<float, float> OnExpChanged; // Current, Max
        public static event Action<int> OnLevelUp;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            currentHealth = maxHealth;
        }

        private void Start()
        {
            // Initial UI Update
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            OnExpChanged?.Invoke(currentExp, expToNextLevel);
        }

        public void AddExp(float amount)
        {
            currentExp += amount;
            if (currentExp >= expToNextLevel)
            {
                LevelUp();
            }
            OnExpChanged?.Invoke(currentExp, expToNextLevel);
        }

        private void LevelUp()
        {
            level++;
            currentExp -= expToNextLevel;
            expToNextLevel *= 1.3f;
            
            OnLevelUp?.Invoke(level);
        }

        public void TakeDamage(int damage)
        {
            currentHealth = Mathf.Max(0, currentHealth - damage);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void ApplyUpgrade(string statType, float value)
        {
            switch (statType)
            {
                case "Intensity":
                    flashlightIntensity += value;
                    OnIntensityChanged?.Invoke(flashlightIntensity);
                    break;
                case "Angle":
                    flashlightAngle += value;
                    OnAngleChanged?.Invoke(flashlightAngle);
                    break;
                case "Health":
                    maxHealth += (int)value;
                    currentHealth += (int)value;
                    OnHealthChanged?.Invoke(currentHealth, maxHealth);
                    break;
                case "Speed":
                    moveSpeed += value;
                    OnMoveSpeedChanged?.Invoke(moveSpeed);
                    break;
            }
        }
    }
}
