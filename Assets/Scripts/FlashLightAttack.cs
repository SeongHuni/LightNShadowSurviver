/*
2026-05-16 AI-Tag
This was created with the help of Assistant, a Unity Artificial Intelligence product.
*/
using UnityEngine;
using System.Collections.Generic;

using UnityEngine;
using System.Collections.Generic;

namespace LightNShadowSurvivor
{
    public class FlashLightAttack : MonoBehaviour
    {
        public float damagePerSecond = 100.0f;
        public float range = 25f;
        public float angle = 90f;
        public LayerMask targetLayer;

        private Light lightComponent;

        void Awake()
        {
            lightComponent = GetComponent<Light>();
            if (lightComponent == null) lightComponent = GetComponentInChildren<Light>();
            targetLayer = 1 << LayerMask.NameToLayer("Enemy");
        }

        private Collider[] results = new Collider[50];
        private bool isPaused = false;

        void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += HandleStateChanged;
                HandleStateChanged(GameManager.Instance.CurrentState);
            }
        }

        void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
        }

        private void HandleStateChanged(GameState state)
        {
            isPaused = (state != GameState.Round);
        }

        void Update()
        {
            if (isPaused) return;

            Vector3 attackDir = lightComponent != null ? lightComponent.transform.forward : transform.forward;
            Vector3 attackPos = lightComponent != null ? lightComponent.transform.position : transform.position;

            int count = Physics.OverlapSphereNonAlloc(attackPos, range, results, targetLayer);

            for (int i = 0; i < count; i++)
            {
                Collider col = results[i];
                Vector3 targetPoint = col.bounds.center;
                Vector3 dirToTarget = (targetPoint - attackPos).normalized;
                
                if (Vector3.Angle(attackDir, dirToTarget) < angle * 0.5f)
                {
                    // Use a faster way to get the receiver
                    if (col.TryGetComponent(out LightDamageReceiver receiver))
                    {
                        receiver.TakeLightDamage(damagePerSecond * Time.deltaTime);
                    }
                    else if (col.transform.parent != null && col.transform.parent.TryGetComponent(out receiver))
                    {
                        receiver.TakeLightDamage(damagePerSecond * Time.deltaTime);
                    }
                }
            }
        }
}
}

