using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

namespace LightNShadowSurvivor
{
    public class GameCycleManager : MonoBehaviour
    {
        public static GameCycleManager Instance { get; private set; }

        [Header("UI References")]
public GameObject upgradePanel;
        public Transform cardContainer;
        public GameObject upgradeCardPrefab;

        [Header("Upgrade Assets")]
        public List<UpgradeData> allUpgrades;
        
        [Header("Stage Progression")]
        public GameObject[] stageAssets;
        private int currentStageIndex = 0;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) Destroy(gameObject);
        }

        private GameObject cachedPlayer;

        private void Start()
        {
            if (upgradePanel != null) upgradePanel.SetActive(false);
            
            foreach (var asset in stageAssets) if(asset != null) asset.SetActive(false);

            cachedPlayer = GameObject.Find("Player_Main");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += HandleStateChanged;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
        }

        private void HandleStateChanged(GameState state)
        {
            if (state == GameState.Upgrade)
            {
                OpenUpgradeUI();
            }
        }

        // Removed Update() method with redundant timer logic

        private void OpenUpgradeUI()
        {
            if (upgradePanel == null) return;

            upgradePanel.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            foreach (Transform child in cardContainer)
            {
                Destroy(child.gameObject);
            }

            List<UpgradeData> selectedUpgrades = GetRandomUpgrades(4);

            foreach (var data in selectedUpgrades)
            {
                GameObject cardObj = Instantiate(upgradeCardPrefab, cardContainer);
                var cardUI = cardObj.GetComponent<UpgradeCardUI>();
                if (cardUI != null)
                {
                    cardUI.Setup(data, OnUpgradeSelected);
                }
            }
        }

        private List<UpgradeData> GetRandomUpgrades(int count)
        {
            List<UpgradeData> pool = new List<UpgradeData>(allUpgrades);
            List<UpgradeData> result = new List<UpgradeData>();

            for (int i = 0; i < count && pool.Count > 0; i++)
            {
                int index = Random.Range(0, pool.Count);
                result.Add(pool[index]);
                pool.RemoveAt(index);
            }
            return result;
        }

        private void OnUpgradeSelected(UpgradeData data)
{
            ApplyUpgrade(data);
            AdvanceStage();
            
            if (RoundManager.Instance != null)
            {
                RoundManager.Instance.ProceedToNextRound();
            }

            if (upgradePanel != null) upgradePanel.SetActive(false);
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void ApplyUpgrade(UpgradeData data)
{
            if (cachedPlayer == null) cachedPlayer = GameObject.Find("Player_Main");
            if (cachedPlayer == null) return;

            switch (data.upgradeType)
            {
                case UpgradeType.MoveSpeed:
                    var controller = cachedPlayer.GetComponent<PlayerController>();
                    if (controller != null) controller.MoveSpeed += data.increaseValue;
                    break;

                case UpgradeType.Durability:
                    var health = cachedPlayer.GetComponent<PlayerHealth>();
                    if (health != null) health.IncreaseMaxHealth(data.increaseValue);
                    break;

                case UpgradeType.LightIntensity:
                    Light light = cachedPlayer.GetComponentInChildren<Light>();
                    if (light != null) light.intensity += data.increaseValue;
                    break;

                case UpgradeType.LightRadius:
                    Light spotLight = cachedPlayer.GetComponentInChildren<Light>();
                    if (spotLight != null) spotLight.range += data.increaseValue;

                    var attack = cachedPlayer.GetComponentInChildren<FlashLightAttack>();
                    if (attack != null)
                    {
                        attack.range += data.increaseValue;
                        attack.angle += 5f;
                    }
                    break;
            }
        }

        private void AdvanceStage()
        {
            if (currentStageIndex < stageAssets.Length)
            {
                if (stageAssets[currentStageIndex] != null)
                {
                    stageAssets[currentStageIndex].SetActive(true);
                }
                currentStageIndex++;
            }
        }
    }
}
