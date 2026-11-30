using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

namespace Peakingu
{
    public class ShopManager : MonoBehaviour
    {
        public static ShopManager Instance { get; private set; }

        [Header("Precios de Mejoras (Progresión)")]
        public const int PriceJetBoots = 25;
        public const int PriceGrapplingHook = 45;
        public const int PriceHydrodash = 45;
        public const int PriceAntiSlipGloves = 25;

        [Header("Contenedores de UI")]
        [Tooltip("Panel principal de la tienda en el Canvas.")]
        [SerializeField] private GameObject shopPanel;
        [Tooltip("Texto para mostrar las monedas actuales disponibles.")]
        [SerializeField] private TextMeshProUGUI coinsBalanceText;

        [Header("Botones de Mejoras")]
        [SerializeField] private Button buyGrapplingHookButton;
        [SerializeField] private TextMeshProUGUI grapplingHookStatusText;

        [SerializeField] private Button buyJetBootsButton;
        [SerializeField] private TextMeshProUGUI jetBootsStatusText;

        [SerializeField] private Button buyAntiSlipGlovesButton;
        [SerializeField] private TextMeshProUGUI antiSlipGlovesStatusText;

        [SerializeField] private Button buyHydrodashButton;
        [SerializeField] private TextMeshProUGUI hydrodashStatusText;

        [SerializeField] private Button closeShopButton;

        [Header("Audio y Efectos")]
        [SerializeField] private AudioClip purchaseSuccessSfx;
        [SerializeField] private AudioClip purchaseFailedSfx;

        private bool isOpen = false;
        private MerchantNPC currentMerchant;

        public bool IsOpen => isOpen;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            if (shopPanel != null)
            {
                shopPanel.SetActive(false);
            }

            // Suscribirse a eventos de GameManager si las monedas cambian
            GameManager.OnCoinsChanged += OnCoinsChangedCallback;

            if (closeShopButton != null)
            {
                closeShopButton.onClick.AddListener(CloseShop);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            GameManager.OnCoinsChanged -= OnCoinsChangedCallback;
        }

        private void Update()
        {
            if (!isOpen) return;

            // Teclas para cerrar la tienda: Escape o E
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.escapeKey.wasPressedThisFrame)
                {
                    CloseShop();
                }
            }

            var gamepad = Gamepad.current;
            if (gamepad != null)
            {
                if (gamepad.buttonEast.wasPressedThisFrame) // Botón B / Círculo para cerrar
                {
                    CloseShop();
                }
            }
        }

        public void OpenShop(MerchantNPC merchant = null)
        {
            isOpen = true;
            currentMerchant = merchant;

            if (shopPanel != null)
            {
                shopPanel.SetActive(true);
            }

            // Bloquear el movimiento de Pingu mientras navega en la tienda
            LockPlayerMovement(true);

            // Refrescar saldo y estado de los botones
            RefreshShopUI();
            Debug.Log("[ShopManager] Tienda del Mercader abierta. Movimiento del jugador bloqueado.");
        }

        public void CloseShop()
        {
            if (!isOpen) return;

            isOpen = false;

            if (shopPanel != null)
            {
                shopPanel.SetActive(false);
            }

            // Desbloquear el movimiento de Pingu al salir de la tienda
            LockPlayerMovement(false);

            currentMerchant = null;
            Debug.Log("[ShopManager] Tienda cerrada. Movimiento del jugador restaurado.");
        }

        private void LockPlayerMovement(bool locked)
        {
            var playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                var controller = playerObj.GetComponent<PlayerController>();
                if (controller != null)
                {
                    controller.SetMovementLocked(locked);
                }
            }
        }

        private void OnCoinsChangedCallback(int newCoins)
        {
            if (isOpen)
            {
                RefreshShopUI();
            }
        }

        public void RefreshShopUI()
        {
            int currentCoins = GameManager.Instance != null ? GameManager.Instance.CurrentCoins : 0;

            if (coinsBalanceText != null)
            {
                coinsBalanceText.text = $"Monedas: {currentCoins}";
            }

            // Orden obligatorio: Jet-Boots (25) → Gancho (45) → Hidrodash (45) → Guantes (25)
            UpdateUpgradeButton(
                UpgradeType.JetBoots,
                PriceJetBoots,
                buyJetBootsButton,
                jetBootsStatusText,
                currentCoins
            );

            UpdateUpgradeButton(
                UpgradeType.GrapplingHook,
                PriceGrapplingHook,
                buyGrapplingHookButton,
                grapplingHookStatusText,
                currentCoins
            );

            UpdateUpgradeButton(
                UpgradeType.Hydrodash,
                PriceHydrodash,
                buyHydrodashButton,
                hydrodashStatusText,
                currentCoins
            );

            UpdateUpgradeButton(
                UpgradeType.AntiSlipGloves,
                PriceAntiSlipGloves,
                buyAntiSlipGlovesButton,
                antiSlipGlovesStatusText,
                currentCoins
            );
        }

        private void UpdateUpgradeButton(
            UpgradeType type,
            int cost,
            Button button,
            TextMeshProUGUI statusText,
            int currentCoins)
        {
            if (button == null) return;

            bool isPurchased = PlayerStats.Instance != null && PlayerStats.Instance.HasUpgrade(type);
            bool hasPrereq = PlayerStats.Instance == null || PlayerStats.Instance.HasPrerequisite(type);
            var btnImage = button.GetComponent<Image>();

            if (isPurchased)
            {
                button.interactable = false;
                if (btnImage != null) btnImage.color = new Color(0.80f, 0.95f, 0.85f, 0.9f);
                if (statusText != null)
                {
                    statusText.text = "COMPRADO";
                    statusText.color = new Color(0.4f, 0.95f, 0.45f);
                }
            }
            else if (!hasPrereq)
            {
                button.interactable = false;
                if (btnImage != null) btnImage.color = new Color(0.50f, 0.56f, 0.65f, 0.65f);
                if (statusText != null)
                {
                    var prereq = PlayerStats.GetPrerequisite(type);
                    string prereqName = prereq.HasValue ? PlayerStats.GetUpgradeDisplayName(prereq.Value) : "";
                    statusText.text = $"Requiere: {prereqName}";
                    statusText.color = new Color(0.68f, 0.78f, 0.88f, 0.9f);
                }
            }
            else
            {
                // Siguiente mejora disponible: resaltada
                bool canAfford = currentCoins >= cost;
                button.interactable = canAfford;
                if (btnImage != null)
                {
                    btnImage.color = canAfford
                        ? new Color(0.78f, 0.97f, 1f, 1f)
                        : new Color(0.92f, 0.96f, 1f, 0.95f);
                }

                if (statusText != null)
                {
                    statusText.text = $"{cost} Monedas";
                    statusText.color = canAfford ? new Color(1f, 0.85f, 0.25f) : new Color(0.95f, 0.35f, 0.35f);
                }
            }
        }

        #region Métodos de Compra para Botones
        public void BuyGrapplingHook()
        {
            TryBuyUpgrade(UpgradeType.GrapplingHook, PriceGrapplingHook);
        }

        public void BuyJetBoots()
        {
            TryBuyUpgrade(UpgradeType.JetBoots, PriceJetBoots);
        }

        public void BuyAntiSlipGloves()
        {
            TryBuyUpgrade(UpgradeType.AntiSlipGloves, PriceAntiSlipGloves);
        }

        public void BuyHydrodash()
        {
            TryBuyUpgrade(UpgradeType.Hydrodash, PriceHydrodash);
        }

        public bool TryBuyUpgrade(UpgradeType type, int cost)
        {
            if (PlayerStats.Instance == null)
            {
                Debug.LogError("[ShopManager] PlayerStats.Instance no encontrado.");
                return false;
            }

            // 1. Validar si ya está comprada
            if (PlayerStats.Instance.HasUpgrade(type))
            {
                Debug.LogWarning($"[ShopManager] La mejora {type} ya fue comprada anteriormente.");
                return false;
            }

            // 1b. Validar orden obligatorio de compra
            if (!PlayerStats.Instance.HasPrerequisite(type))
            {
                PlayAudio(purchaseFailedSfx);
                Debug.LogWarning($"[ShopManager] No puedes comprar {type} antes de desbloquear su requisito previo.");
                return false;
            }

            // 2. Validar si tiene suficientes monedas en GameManager
            if (GameManager.Instance == null || GameManager.Instance.CurrentCoins < cost)
            {
                PlayAudio(purchaseFailedSfx);
                if (currentMerchant != null) currentMerchant.TriggerGrumpy();
                Debug.LogWarning($"[ShopManager] Monedas insuficientes para {type}. Requiere {cost}, tiene {GameManager.Instance?.CurrentCoins ?? 0}.");
                return false;
            }

            // 3. Descontar monedas del GameManager
            bool spentSuccess = GameManager.Instance.SpendCoins(cost);
            if (!spentSuccess)
            {
                PlayAudio(purchaseFailedSfx);
                return false;
            }

            // 4. Marcar mejora como comprada y aplicar modificaciones de habilidad
            PlayerStats.Instance.UnlockUpgrade(type);

            // 5. Audio de éxito
            PlayAudio(purchaseSuccessSfx);

            // 6. Refrescar interfaz y deshabilitar botón
            RefreshShopUI();

            Debug.Log($"[ShopManager] ¡Compra exitosa! {type} adquirida por {cost} monedas.");
            return true;
        }

        private void PlayAudio(AudioClip clip)
        {
            // AudioManager tiene prioridad; los clips locales son fallback
            if (clip == purchaseSuccessSfx && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayPurchaseSuccess();
                return;
            }
            if (clip == purchaseFailedSfx && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayPurchaseFail();
                return;
            }

            if (clip != null)
            {
                AudioSource.PlayClipAtPoint(clip, Camera.main != null ? Camera.main.transform.position : transform.position);
            }
        }
        #endregion

#if UNITY_EDITOR
        public void SetupInEditor(
            GameObject panel,
            TextMeshProUGUI balanceText,
            Button btnHook, TextMeshProUGUI txtHook,
            Button btnBoots, TextMeshProUGUI txtBoots,
            Button btnGloves, TextMeshProUGUI txtGloves,
            Button btnDash, TextMeshProUGUI txtDash,
            Button btnClose)
        {
            shopPanel = panel;
            coinsBalanceText = balanceText;
            buyGrapplingHookButton = btnHook;
            grapplingHookStatusText = txtHook;
            buyJetBootsButton = btnBoots;
            jetBootsStatusText = txtBoots;
            buyAntiSlipGlovesButton = btnGloves;
            antiSlipGlovesStatusText = txtGloves;
            buyHydrodashButton = btnDash;
            hydrodashStatusText = txtDash;
            closeShopButton = btnClose;

            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
