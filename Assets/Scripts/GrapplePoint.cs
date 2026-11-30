using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Peakingu
{
    /// <summary>
    /// Componente que marca un punto de agarre para el Gancho Cyborg de Pingu.
    /// Coloca este componente (con su Rigidbody2D estático) en cada punto del nivel
    /// donde Pingu pueda engancharse.
    ///
    /// Visualmente permanece tenue mientras el jugador no tenga la mejora "Mano con Gancho",
    /// se enciende con brillo y pulso al desbloquearla, y se resalta cuando es el punto
    /// más cercano en rango.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class GrapplePoint : MonoBehaviour
    {
        // ─────────────────────────── Inspector ───────────────────────────

        [Header("── Estado ──")]
        [Tooltip("¿Está este punto activo y disponible para el gancho?")]
        [SerializeField] private bool isActive = true;

        [Header("── Visuales ──")]
        [Tooltip("Color tenue cuando el jugador aún no compró el gancho.")]
        [SerializeField] private Color lockedColor = new Color(0.35f, 0.55f, 0.7f, 0.22f);

        [Tooltip("Color del punto cuando está disponible.")]
        [SerializeField] private Color idleColor = new Color(0.4f, 0.9f, 1f, 0.95f);

        [Tooltip("Color del punto cuando es el objetivo más cercano en rango.")]
        [SerializeField] private Color targetedColor = new Color(0.85f, 1f, 1f, 1f);

        [Tooltip("Color del punto cuando Pingu está enganchado a él.")]
        [SerializeField] private Color activeColor = new Color(1f, 0.85f, 0.2f, 1f);

        [Tooltip("Velocidad de la animación de pulso.")]
        [SerializeField] private float pulseSpeed = 2.5f;

        [Tooltip("Amplitud del pulso de escala.")]
        [SerializeField] private float pulseAmplitude = 0.12f;

        [Tooltip("Multiplicador de escala cuando es el punto más cercano en rango.")]
        [SerializeField] private float targetedScaleMultiplier = 1.22f;

        [Header("── Luz 2D (URP) ──")]
        [Tooltip("Light2D opcional (se auto-detecta en este objeto o sus hijos).")]
        [SerializeField] private Light2D pointLight;

        [Tooltip("Intensidad de la luz en estado disponible.")]
        [SerializeField] private float idleLightIntensity = 0.65f;

        [Tooltip("Intensidad de la luz cuando es el punto más cercano en rango.")]
        [SerializeField] private float targetedLightIntensity = 1.25f;

        [Tooltip("Intensidad de la luz cuando Pingu está enganchado.")]
        [SerializeField] private float activeLightIntensity = 1.15f;

        // ─────────────────────────── Estado interno ───────────────────────────

        private SpriteRenderer sr;
        private Vector3 baseScale;
        private bool grappled = false;
        private bool targeted = false;
        private bool hookUnlocked = false;

        // ─────────────────────────── Propiedades públicas ───────────────────────────

        /// <summary>¿Está este punto activo y disponible para el gancho?</summary>
        public bool IsActive => isActive;

        // ─────────────────────────── Unity Lifecycle ───────────────────────────

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            if (pointLight == null) pointLight = GetComponentInChildren<Light2D>();
            baseScale = transform.localScale;

            // El Rigidbody2D debe ser estático: el punto no se mueve
            var rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Static;

            // El CircleCollider2D solo necesita detectar overlaps (trigger)
            var col = GetComponent<CircleCollider2D>();
            col.isTrigger = true;
        }

        private void Start()
        {
            RefreshHookState();
        }

        private void OnEnable()
        {
            PlayerStats.OnStatsChanged += RefreshHookState;
            PlayerStats.OnUpgradeUnlocked += HandleUpgradeUnlocked;
            RefreshHookState();
        }

        private void OnDisable()
        {
            PlayerStats.OnStatsChanged -= RefreshHookState;
            PlayerStats.OnUpgradeUnlocked -= HandleUpgradeUnlocked;
        }

        private void Update()
        {
            bool unlockedNow = IsHookUnlocked();
            if (unlockedNow != hookUnlocked)
            {
                RefreshHookState();
            }

            if (!isActive || !hookUnlocked)
            {
                transform.localScale = baseScale;
                return;
            }

            AnimatePulse();
        }

        // ─────────────────────────── API Pública ───────────────────────────

        /// <summary>
        /// Llamado por GrappleController cuando Pingu se engancha aquí.
        /// </summary>
        public void OnGrappleAttach()
        {
            grappled = true;
            targeted = false;
            ApplyVisualState();
        }

        /// <summary>
        /// Llamado por GrappleController cuando Pingu suelta el gancho.
        /// </summary>
        public void OnGrappleRelease()
        {
            grappled = false;
            ApplyVisualState();
        }

        /// <summary>
        /// Marca o desmarca este punto como el objetivo más cercano en rango.
        /// </summary>
        public void SetTargeted(bool isTargeted)
        {
            if (targeted == isTargeted) return;
            targeted = isTargeted;
            ApplyVisualState();
        }

        /// <summary>
        /// Activa o desactiva este punto de agarre en tiempo de ejecución.
        /// </summary>
        public void SetActive(bool active)
        {
            isActive = active;
            ApplyVisualState();
        }

        // ─────────────────────────── Helpers ───────────────────────────

        private void HandleUpgradeUnlocked(UpgradeType upgrade)
        {
            RefreshHookState();
        }

        private bool IsHookUnlocked()
        {
            return PlayerStats.Instance != null && PlayerStats.Instance.hasGrapplingHook;
        }

        private void RefreshHookState()
        {
            hookUnlocked = IsHookUnlocked();
            if (!hookUnlocked)
            {
                targeted = false;
            }
            ApplyVisualState();
        }

        private void AnimatePulse()
        {
            if (grappled)
            {
                transform.localScale = baseScale * 1.1f;
                return;
            }

            float speed = targeted ? pulseSpeed * 1.6f : pulseSpeed;
            float baseMult = targeted ? targetedScaleMultiplier : 1f;
            float scale = baseMult + Mathf.Sin(Time.time * speed) * pulseAmplitude;
            transform.localScale = baseScale * scale;
        }

        private void ApplyVisualState()
        {
            if (!isActive)
            {
                if (sr != null) sr.color = new Color(lockedColor.r, lockedColor.g, lockedColor.b, 0.15f);
                if (pointLight != null) pointLight.enabled = false;
                return;
            }

            if (!hookUnlocked)
            {
                if (sr != null) sr.color = lockedColor;
                if (pointLight != null) pointLight.enabled = false;
                return;
            }

            if (grappled)
            {
                if (sr != null) sr.color = activeColor;
                if (pointLight != null)
                {
                    pointLight.enabled = true;
                    pointLight.color = activeColor;
                    pointLight.intensity = activeLightIntensity;
                }
                return;
            }

            if (targeted)
            {
                if (sr != null) sr.color = targetedColor;
                if (pointLight != null)
                {
                    pointLight.enabled = true;
                    pointLight.color = targetedColor;
                    pointLight.intensity = targetedLightIntensity;
                }
                return;
            }

            if (sr != null) sr.color = idleColor;
            if (pointLight != null)
            {
                pointLight.enabled = true;
                pointLight.color = idleColor;
                pointLight.intensity = idleLightIntensity;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = isActive ? new Color(0f, 1f, 1f, 0.5f) : new Color(0.5f, 0.5f, 0.5f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, 0.28f);
        }
    }
}
