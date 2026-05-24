using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace LightNShadowSurvivor
{
    public class UIManager : MonoBehaviour
    {
        [Header("HUD")]
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private Slider hpBar;
        [SerializeField] private Slider expBar;
        [SerializeField] private TMP_Text levelText;

        [Header("Level Up Popup")]
        [SerializeField] private GameObject levelUpPopup;
        [SerializeField] private Button[] upgradeButtons;

        private void OnEnable()
        {
            CharacterStatsManager.OnHealthChanged += UpdateHPBar;
            CharacterStatsManager.OnExpChanged += UpdateExpBar;
            CharacterStatsManager.OnLevelUp += ShowLevelUpPopup;
        }

        private void OnDisable()
        {
            CharacterStatsManager.OnHealthChanged -= UpdateHPBar;
            CharacterStatsManager.OnExpChanged -= UpdateExpBar;
            CharacterStatsManager.OnLevelUp -= ShowLevelUpPopup;
        }

        private void UpdateHPBar(int current, int max)
        {
            if (hpBar != null) hpBar.value = (float)current / max;
        }

        private void UpdateExpBar(float current, float max)
        {
            if (expBar != null) expBar.value = current / max;
        }

        public void UpdateTimer(float time)
        {
            if (timerText == null) return;
            int minutes = Mathf.FloorToInt(time / 60);
            int seconds = Mathf.FloorToInt(time % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        private void ShowLevelUpPopup(int level)
        {
            if (levelText != null) levelText.text = $"LV. {level}";
            if (levelUpPopup != null) levelUpPopup.SetActive(true);
            
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SetupUpgradeButtons();
        }

        private void SetupUpgradeButtons()
        {
            string[] stats = { "Intensity", "Angle", "Health", "Speed" };
            
            for (int i = 0; i < upgradeButtons.Length; i++)
            {
                if (upgradeButtons[i] == null) continue;
                
                string selectedStat = stats[UnityEngine.Random.Range(0, stats.Length)];
                float upgradeValue = selectedStat == "Health" ? 20f : 1f;

                upgradeButtons[i].GetComponentInChildren<TMP_Text>().text = $"{selectedStat} +{upgradeValue}";
                
                upgradeButtons[i].onClick.RemoveAllListeners();
                upgradeButtons[i].onClick.AddListener(() => {
                    CharacterStatsManager.Instance.ApplyUpgrade(selectedStat, upgradeValue);
                    CloseLevelUpPopup();
                });
            }
        }

        public void CloseLevelUpPopup()
        {
            if (levelUpPopup != null) levelUpPopup.SetActive(false);
            Time.timeScale = 1f;
            
            // Assuming Person A handles cursor relock in their player controller, 
            // but we'll reset it here for safety.
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
