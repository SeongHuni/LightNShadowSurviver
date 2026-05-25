using UnityEngine;
using System.Collections;

namespace LightNShadowSurvivor
{
    public class RoundManager : MonoBehaviour
    {
        public static RoundManager Instance { get; private set; }

        [Header("Round Settings (Seconds)")]
        [SerializeField] private float round1Duration = 60f;
        [SerializeField] private float round2Duration = 60f;
        [SerializeField] private float round3Duration = 120f;

        private int currentRound = 1;
        private float timer;
        private bool isTimerRunning = false;

        public int CurrentRound => currentRound;
        public float TimeRemaining => timer;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private AudioSource bgmSource;

        private void Start()
        {
            GameObject bgmObj = GameObject.Find("BGMManager");
            if (bgmObj != null) bgmSource = bgmObj.GetComponent<AudioSource>();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += HandleStateChanged;
                // Handle initial state
                HandleStateChanged(GameManager.Instance.CurrentState);
            }
        }

        private void OnDestroy()
{
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
        }

        private void HandleStateChanged(GameState state)
        {
            if (state == GameState.Intro)
            {
                // Start round 1 immediately or after 1 frame to ensure other systems are ready
                StartCoroutine(ImmediateStart());
            }
            else if (state == GameState.Round)
            {
                StartRoundTimer();
            }
        }

        private IEnumerator ImmediateStart()
        {
            yield return null;
            GameManager.Instance.StartRound();
        }

        [Header("BGM Settings")]
        [SerializeField] private AudioClip round1BGM;
        [SerializeField] private AudioClip round2BGM;
        [SerializeField] private AudioClip round3BGM;

        private MonsterSpawner cachedSpawner;

        private void StartRoundTimer()
        {
            switch (currentRound)
            {
                case 1: 
                    timer = round1Duration; 
                    PlayRoundBGM(round1BGM);
                    break;
                case 2: 
                    timer = round2Duration; 
                    PlayRoundBGM(round2BGM);
                    break;
                case 3: 
                    timer = round3Duration; 
                    PlayRoundBGM(round3BGM);
                    break;
            }
            isTimerRunning = true;
            
            // Cache and Update Spawner
            if (cachedSpawner == null)
            {
                cachedSpawner = FindAnyObjectByType<MonsterSpawner>();
            }
            
            if (cachedSpawner != null)
            {
                cachedSpawner.SetRound(currentRound);
            }
        }

        private void PlayRoundBGM(AudioClip clip)
        {
            if (clip == null || bgmSource == null) return;

            if (bgmSource.clip != clip)
            {
                bgmSource.clip = clip;
                bgmSource.Play();
            }
            else if (!bgmSource.isPlaying)
            {
                bgmSource.Play();
            }
        }

        private void Update()
        {
            if (!isTimerRunning) return;

            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                timer = 0;
                EndRound();
            }
        }

        private void EndRound()
        {
            isTimerRunning = false;

            if (currentRound < 3)
            {
                GameManager.Instance.OpenUpgrade();
            }
            else
            {
                GameManager.Instance.TriggerEnding();
            }
        }

        public void ProceedToNextRound()
        {
            currentRound++;
            GameManager.Instance.StartRound();
        }
    }
}
