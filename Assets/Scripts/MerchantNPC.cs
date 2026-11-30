using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

namespace Peakingu
{
    [RequireComponent(typeof(Collider2D))]
    public class MerchantNPC : MonoBehaviour
    {
        [Header("Configuración de Interacción")]
        [Tooltip("Texto o cartel flotante que muestra 'Presiona E' o '[E] Comprar Mejoras'.")]
        [SerializeField] private GameObject interactPrompt;
        [Tooltip("Texto del prompt (opcional si se desea cambiar dinámicamente).")]
        [SerializeField] private TextMeshPro promptTextMesh;

        [Header("Audio y Retroalimentación")]
        [Tooltip("Efecto de sonido o voz al interactuar con el mercader cyborg.")]
        [SerializeField] private AudioClip greetingSfx;

        [Header("Visual y Animación")]
        [SerializeField] private SpriteRenderer visualRenderer;
        [SerializeField] private FrameAnimator frameAnimator;
        [Tooltip("8 cuadros del spritesheet: 0-3 fila 1 (tranquilo), 4-7 fila 2 (gruñón).")]
        [SerializeField] private Sprite[] allFrames;
        [SerializeField] private float idleFps = 2.0f;
        [SerializeField] private float grumpyFps = 4.0f;
        [SerializeField] private float grumpyDuration = 2.5f;

        private bool isPlayerInRange = false;
        private PlayerController nearbyPlayer;
        private Transform playerTransform;
        private float grumpyTimer = 0f;

        public bool IsPlayerInRange => isPlayerInRange;

        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }

            gameObject.tag = "Merchant";
            int merchantLayer = LayerMask.NameToLayer("Merchant");
            if (merchantLayer != -1)
            {
                gameObject.layer = merchantLayer;
            }
        }

        private void Awake()
        {
            var col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }

            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }

            ResolveVisualComponents();
        }

        private void Start()
        {
            ResolveVisualComponents();
            PlayIdle();
        }

        private void ResolveVisualComponents()
        {
            if (visualRenderer == null || frameAnimator == null)
            {
                var visualTf = transform.Find("Visual");
                if (visualTf != null)
                {
                    if (visualRenderer == null) visualRenderer = visualTf.GetComponent<SpriteRenderer>();
                    if (frameAnimator == null) frameAnimator = visualTf.GetComponent<FrameAnimator>();
                }
            }
        }

        private void Update()
        {
            UpdateFacing();

            if (grumpyTimer > 0f)
            {
                grumpyTimer -= Time.deltaTime;
                if (grumpyTimer <= 0f)
                {
                    if (isPlayerInRange) ShowGreeting();
                    else PlayIdle();
                }
            }

            if (!isPlayerInRange) return;

            // Detección de la tecla E con el nuevo Input System
            bool ePressed = false;
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                ePressed = true;
            }

            var gamepad = Gamepad.current;
            if (gamepad != null && gamepad.buttonNorth.wasPressedThisFrame) // Botón Y / Triángulo
            {
                ePressed = true;
            }

            if (ePressed)
            {
                Interact();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null)
            {
                isPlayerInRange = true;
                nearbyPlayer = other.GetComponent<PlayerController>();
                playerTransform = other.transform;

                if (interactPrompt != null)
                {
                    interactPrompt.SetActive(true);
                }

                if (grumpyTimer <= 0f)
                {
                    ShowGreeting();
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null)
            {
                isPlayerInRange = false;
                nearbyPlayer = null;

                if (interactPrompt != null)
                {
                    interactPrompt.SetActive(false);
                }

                if (grumpyTimer <= 0f)
                {
                    PlayIdle();
                }

                // Si el jugador se aleja, cerrar la tienda automáticamente
                if (ShopManager.Instance != null && ShopManager.Instance.IsOpen)
                {
                    ShopManager.Instance.CloseShop();
                }
            }
        }

        private void UpdateFacing()
        {
            if (visualRenderer == null) return;
            if (playerTransform == null)
            {
                var p = GameObject.FindWithTag("Player");
                if (p != null) playerTransform = p.transform;
            }
            if (playerTransform != null)
            {
                visualRenderer.flipX = playerTransform.position.x < transform.position.x;
            }
        }

        public void PlayIdle()
        {
            if (frameAnimator == null || allFrames == null || allFrames.Length < 3) return;
            frameAnimator.SetFramesAndPlay(new[] { allFrames[0], allFrames[1], allFrames[0], allFrames[2] }, idleFps, true);
        }

        public void ShowGreeting()
        {
            if (frameAnimator == null || allFrames == null || allFrames.Length < 4) return;
            frameAnimator.SetFramesAndPlay(new[] { allFrames[3] }, 1f, false);
        }

        public void TriggerGrumpy()
        {
            grumpyTimer = grumpyDuration;
            if (frameAnimator == null || allFrames == null || allFrames.Length < 8) return;
            frameAnimator.SetFramesAndPlay(new[] { allFrames[4], allFrames[5], allFrames[6], allFrames[7] }, grumpyFps, true);
        }

        public void Interact()
        {
            ShopManager shop = ShopManager.Instance != null
                ? ShopManager.Instance
                : GetComponentInChildren<ShopManager>(true);

            if (shop == null)
            {
                Debug.LogWarning("[MerchantNPC] No se encontró una instancia de ShopManager en la escena.");
                return;
            }

            if (shop.IsOpen)
            {
                // Si la tienda ya está abierta, presionar E la cierra
                shop.CloseShop();
            }
            else
            {
                // Abre la tienda y bloquea el movimiento del jugador
                if (greetingSfx != null)
                {
                    AudioSource.PlayClipAtPoint(greetingSfx, transform.position);
                }

                shop.OpenShop(this);
            }
        }

        public void SetPromptActive(bool active)
        {
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(active);
            }
        }

#if UNITY_EDITOR
        public void SetupInEditor(GameObject prompt, TextMeshPro textMesh = null)
        {
            interactPrompt = prompt;
            promptTextMesh = textMesh;
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
