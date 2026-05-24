using UnityEngine;

namespace LightNShadowSurvivor
{
    public class GhostAI : MonoBehaviour
    {
        [Header("Movement")]
        public float baseSpeed = 3f;
        public float currentSpeed;
        public float stopDistance = 1f;

        [Header("Combat")]
        public int damagePerHit = 5;
        public float attackCooldown = 1.5f;
        private float lastAttackTime;

        private Transform player;
        private bool isSlowed;
        private float slowTimer;

        private void Start()
        {
            currentSpeed = baseSpeed;
            var playerGo = GameObject.Find("Player_Main");
            if (playerGo != null) player = playerGo.transform;
        }

        private void Update()
        {
            if (player == null) return;

            float distance = Vector3.Distance(transform.position, player.position);

            if (distance > stopDistance)
            {
                MoveTowardsPlayer();
            }
            else
            {
                TryAttack();
            }

            HandleSlowEffect();
        }

        private void MoveTowardsPlayer()
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0; // Keep on ground
            transform.position += direction * currentSpeed * Time.deltaTime;
            
            if (direction != Vector3.zero)
            {
                transform.forward = direction;
            }
        }

        private void TryAttack()
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                if (CharacterStatsManager.Instance != null)
                {
                    CharacterStatsManager.Instance.TakeDamage(damagePerHit);
                    lastAttackTime = Time.time;
                    Debug.Log("Ghost attacked player!");
                }
            }
        }

        public void ApplySlow()
        {
            isSlowed = true;
            slowTimer = 0.5f;
            currentSpeed = baseSpeed * 0.4f;
        }

        private void HandleSlowEffect()
        {
            if (isSlowed)
            {
                slowTimer -= Time.deltaTime;
                if (slowTimer <= 0)
                {
                    isSlowed = false;
                    currentSpeed = baseSpeed;
                }
            }
        }
    }
}
