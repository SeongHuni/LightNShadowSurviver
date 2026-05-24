using UnityEngine;
using System;

namespace LightNShadowSurvivor
{
    public class StageManager : MonoBehaviour
    {
        public static event Action<int> OnStageChanged;
        
        private float gameTimer = 0;
        private int currentStage = 1;
        private UIManager uiManager;

        private void Start()
        {
            uiManager = FindAnyObjectByType<UIManager>();
            OnStageChanged?.Invoke(1);
        }

        private void Update()
        {
            gameTimer += Time.deltaTime;
            
            if (uiManager == null)
            {
                uiManager = FindAnyObjectByType<UIManager>();
            }

            if (uiManager != null) uiManager.UpdateTimer(gameTimer);

            CheckStageTransition();
        }

        private void CheckStageTransition()
        {
            if (currentStage == 1 && gameTimer >= 120f) TransitionToStage(2);
            else if (currentStage == 2 && gameTimer >= 240f) TransitionToStage(3);
        }

        private void TransitionToStage(int stage)
        {
            currentStage = stage;
            OnStageChanged?.Invoke(currentStage);
            Debug.Log($"Stage {stage} Started at {gameTimer}s");
        }
    }
}
