using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Peakingu
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Vidas")]
        [Tooltip("Cantidad máxima e inicial de vidas.")]
        [SerializeField] private int maxLives = 5;
        [Tooltip("Cantidad actual de vidas.")]
        [SerializeField] private int currentLives = 5;

        [Header("Monedas")]
        [Tooltip("Cantidad actual de monedas acumuladas.")]
        [SerializeField] private int currentCoins = 0;

        [Header("Temporizador (Pescado en el horno)")]
        [Tooltip("Tiempo límite inicial en segundos (20 minutos = 1200 s por defecto).")]
        [SerializeField] private float initialTimeInSeconds = 1200f;
        [Tooltip("Multiplicador de velocidad de paso del tiempo (balanceado por LevelData).")]
        [SerializeField] private float timerSpeedMultiplier = 1.0f;
        [Tooltip("Indica si el temporizador regresivo se encuentra activo.")]
        [SerializeField] private bool timerIsRunning = true;
        [System.NonSerialized] private float currentTimeRemaining;
        private bool burnFishInsteadOfGameOver = false;

        public bool FishBurnt { get; private set; }

        public float TimerSpeedMultiplier
        {
            get => timerSpeedMultiplier;
            set => timerSpeedMultiplier = Mathf.Max(0.1f, value);
        }

        [Header("Checkpoint y Respawn")]
        [Tooltip("Punto inicial de aparición por defecto.")]
        [SerializeField] private Vector3 spawnPosition = new Vector3(-8f, -1f, 0f);
        private Vector3 currentCheckpoint;
        private bool hasCheckpoint;

        // Eventos públicos
        public static event Action<int> OnLivesChanged;
        public static event Action<int> OnCoinsChanged;
        public static event Action<float> OnTimerTick;
        public static event Action OnTimerExpired;
        public static event Action OnGameOver;
        public static event Action OnVictory;
        public static event Action<Vector3> OnPlayerRespawned;

        public int CurrentLives => currentLives;
        public int MaxLives => maxLives;
        public int CurrentCoins => currentCoins;
        public float InitialTimeInSeconds => initialTimeInSeconds;
        public float CurrentTimeRemaining => currentTimeRemaining;
        public bool TimerIsRunning => timerIsRunning;
        public Vector3 CurrentCheckpoint => hasCheckpoint ? currentCheckpoint : spawnPosition;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            currentLives = maxLives;
            currentTimeRemaining = initialTimeInSeconds;
            currentCheckpoint = spawnPosition;
        }

        private void Start()
        {
            FindPlayerAndRegisterSpawn();

            if (SaveSystem.HasPendingLoad)
            {
                var data = SaveSystem.ConsumePendingLoad();
                ApplyLoadedSaveData(data);
            }
            else
            {
                OnLivesChanged?.Invoke(currentLives);
                OnCoinsChanged?.Invoke(currentCoins);
                OnTimerTick?.Invoke(currentTimeRemaining);
            }
        }

        private void Update()
        {
            UpdateCountdownTimer();
        }

        private void UpdateCountdownTimer()
        {
            if (!timerIsRunning || currentLives <= 0) return;

            currentTimeRemaining -= Time.deltaTime * timerSpeedMultiplier;

            if (currentTimeRemaining <= 0f)
            {
                currentTimeRemaining = 0f;
                timerIsRunning = false;

                if (burnFishInsteadOfGameOver)
                {
                    FishBurnt = true;
                    OnTimerTick?.Invoke(currentTimeRemaining);
                    OnTimerExpired?.Invoke();
                    Debug.Log("[GameManager] ¡El tiempo llegó a 00:00! El pescado se ha quemado, pero el nivel continúa.");
                }
                else
                {
                    OnTimerTick?.Invoke(currentTimeRemaining);
                    OnTimerExpired?.Invoke();
                    Debug.Log("[GameManager] ¡El tiempo llegó a 00:00! El pescado se ha quemado.");
                    TriggerGameOver();
                }
            }
            else
            {
                OnTimerTick?.Invoke(currentTimeRemaining);
            }
        }

        /// <summary>
        /// Aplica los parámetros de dificultad, tiempo límite y velocidad del tiempo definidos en LevelData.
        /// </summary>
        public void ApplyLevelData(LevelData levelData)
        {
            if (levelData == null) return;

            timerSpeedMultiplier = levelData.timeSpeed;
            burnFishInsteadOfGameOver = levelData.burnFishInsteadOfGameOver;

            // Si es una partida fresca o no había tiempo establecido
            if (!SaveSystem.HasPendingLoad && (currentTimeRemaining <= 0f || currentTimeRemaining >= initialTimeInSeconds))
            {
                initialTimeInSeconds = levelData.timeLimit;
                currentTimeRemaining = levelData.timeLimit;
                OnTimerTick?.Invoke(currentTimeRemaining);
            }

            Debug.Log($"[GameManager] Nivel {levelData.levelNumber} ({levelData.levelName}) aplicado: Límite={levelData.timeLimit}s, Velocidad={timerSpeedMultiplier:F2}x, Dificultad={levelData.difficulty}");
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Time.timeScale = 1f; // Restaurar siempre la escala de tiempo para no romper la física ni el timer
            hasCheckpoint = false; // Cada nuevo nivel comienza con su propio spawn inicial
            RebuildTilemapColliders();
            FindPlayerAndRegisterSpawn();
            if (scene.name == "Menu" || scene.name == "Final")
            {
                timerIsRunning = false;
                if (scene.name == "Final")
                {
                    SaveSystem.ClearPendingLoad();
                }
                return;
            }
            else
            {
                if (SaveSystem.HasPendingLoad)
                {
                    var data = SaveSystem.ConsumePendingLoad();
                    ApplyLoadedSaveData(data);
                }
                else if (currentLives <= 0 || currentTimeRemaining <= 0f)
                {
                    ResetGame();
                }
                else
                {
                    timerIsRunning = true;
                }
            }
        }

        private void FindPlayerAndRegisterSpawn()
        {
            var player = GameObject.FindWithTag("Player");
            if (player != null && !hasCheckpoint)
            {
                spawnPosition = player.transform.position;
                currentCheckpoint = spawnPosition;
            }
        }

        private void RebuildTilemapColliders()
        {
            var tilemapColliders = FindObjectsByType<TilemapCollider2D>(FindObjectsSortMode.None);
            foreach (var tmCol in tilemapColliders)
            {
                if (tmCol != null && tmCol.enabled)
                {
                    tmCol.ProcessTilemapChanges();
                }
            }

            var compositeColliders = FindObjectsByType<CompositeCollider2D>(FindObjectsSortMode.None);
            foreach (var comp in compositeColliders)
            {
                if (comp != null && comp.enabled)
                {
                    comp.GenerateGeometry();
                }
            }

            Physics2D.SyncTransforms();
        }

        public void SetCheckpoint(Vector3 newCheckpoint)
        {
            currentCheckpoint = newCheckpoint;
            hasCheckpoint = true;
            Debug.Log($"[GameManager] Checkpoint alcanzado en: {newCheckpoint}");
        }

        #region Sistema de Monedas
        /// <summary>
        /// Agrega monedas a la reserva del jugador y notifica a los observadores (HUD).
        /// </summary>
        public void AddCoins(int amount = 1)
        {
            if (amount <= 0) return;

            currentCoins += amount;
            OnCoinsChanged?.Invoke(currentCoins);
            Debug.Log($"[GameManager] Monedas recolectadas: +{amount}. Total: {currentCoins}");
        }

        /// <summary>
        /// Gasta monedas si el jugador tiene suficiente saldo. Retorna true si tuvo éxito.
        /// </summary>
        public bool SpendCoins(int amount)
        {
            if (amount <= 0) return false;

            if (currentCoins >= amount)
            {
                currentCoins -= amount;
                OnCoinsChanged?.Invoke(currentCoins);
                Debug.Log($"[GameManager] Monedas gastadas: -{amount}. Saldo actual: {currentCoins}");
                return true;
            }

            Debug.LogWarning($"[GameManager] Fondos insuficientes: requiere {amount}, pero tiene {currentCoins}");
            return false;
        }

        public void ResetCoins()
        {
            currentCoins = 0;
            OnCoinsChanged?.Invoke(currentCoins);
        }
        #endregion

        #region Sistema de Temporizador
        public void SetTimerRunning(bool running)
        {
            timerIsRunning = running;
        }

        public void ResetTimer(float? newTimeInSeconds = null)
        {
            currentTimeRemaining = newTimeInSeconds ?? initialTimeInSeconds;
            timerIsRunning = true;
            OnTimerTick?.Invoke(currentTimeRemaining);
        }

        public void AddTime(float seconds)
        {
            currentTimeRemaining = Mathf.Max(0f, currentTimeRemaining + seconds);
            OnTimerTick?.Invoke(currentTimeRemaining);
        }
        #endregion

        #region Vidas y Daño
        /// <summary>
        /// Método público llamado por obstáculos, enemigos y KillZone para infligir daño.
        /// </summary>
        public void TakeDamage(int damage = 1)
        {
            if (currentLives <= 0) return;

            currentLives = Mathf.Max(0, currentLives - damage);
            OnLivesChanged?.Invoke(currentLives);
            Debug.Log($"[GameManager] Pingu recibió daño. Vidas restantes: {currentLives}");

            if (currentLives <= 0)
            {
                TriggerGameOver();
            }
            else
            {
                RespawnPlayer();
            }
        }

        public void RespawnPlayer()
        {
            var player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                Vector3 targetPos = CurrentCheckpoint;
                var controller = player.GetComponent<PlayerController>();
                if (controller != null)
                {
                    controller.Respawn(targetPos);
                }
                else
                {
                    var rb = player.GetComponent<Rigidbody2D>();
                    if (rb != null) rb.linearVelocity = Vector2.zero;
                    player.transform.position = targetPos;
                }

                OnPlayerRespawned?.Invoke(targetPos);
            }
        }

        public void TriggerGameOver()
        {
            timerIsRunning = false;
            Debug.Log("[GameManager] GAME OVER: Condición de derrota cumplida.");
            OnGameOver?.Invoke();
        }

        public void TriggerVictory()
        {
            timerIsRunning = false;
            Debug.Log("[GameManager] ¡VICTORIA! Condición de victoria alcanzada.");
            if (SceneManager.GetActiveScene().name != "Final")
            {
                SaveSystem.AutoSaveCurrentState();
            }
            OnVictory?.Invoke();
        }

        /// <summary>
        /// Aplica los datos cargados desde el archivo de guardado o PlayerPrefs.
        /// </summary>
        public void ApplyLoadedSaveData(SaveSystem.SaveData data)
        {
            if (data == null) return;

            currentCoins = data.currentCoins;
            currentLives = Mathf.Clamp(data.currentLives, 1, maxLives);
            if (data.timeRemaining > 0f)
            {
                currentTimeRemaining = data.timeRemaining;
            }
            timerIsRunning = true;

            OnCoinsChanged?.Invoke(currentCoins);
            OnLivesChanged?.Invoke(currentLives);
            OnTimerTick?.Invoke(currentTimeRemaining);

            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.ApplyLoadedUpgrades(
                    data.hasGrapplingHook,
                    data.hasJetBoots,
                    data.hasAntiSlipGloves,
                    data.hasHydrodash
                );
            }

            Debug.Log($"[GameManager] Datos de partida aplicados: Nivel={data.currentLevel}, Monedas={currentCoins}, Vidas={currentLives}, Tiempo={currentTimeRemaining:F1}s");
        }

        public void ResetLives()
        {
            currentLives = maxLives;
            OnLivesChanged?.Invoke(currentLives);
        }

        public void ResetGame(bool preserveTimer = false)
        {
            Time.timeScale = 1f; // Garantizar escala normal de tiempo
            hasCheckpoint = false;
            FishBurnt = false;
            ResetLives();
            ResetCoins();
            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.ResetStats();
            }
            if (preserveTimer && currentTimeRemaining > 0f)
            {
                if (initialTimeInSeconds <= currentTimeRemaining)
                {
                    initialTimeInSeconds = currentTimeRemaining + 0.01f;
                }
            }
            else
            {
                initialTimeInSeconds = 0f;
                currentTimeRemaining = 0f;
            }
            timerIsRunning = true;
            OnTimerTick?.Invoke(currentTimeRemaining);
            RespawnPlayer();
        }
        #endregion
    }
}
