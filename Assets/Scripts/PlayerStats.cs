using System;
using UnityEngine;

namespace Peakingu
{
    public enum UpgradeType
    {
        GrapplingHook,   // Mano con Gancho (30 monedas)
        JetBoots,        // Propulsores de Salto (20 monedas)
        AntiSlipGloves,  // Guantes Antideslizantes (15 monedas)
        Hydrodash        // Módulo de Dash Mejorado (25 monedas)
    }

    public class PlayerStats : MonoBehaviour
    {
        public static PlayerStats Instance { get; private set; }

        [Header("Mejoras de Habilidad (Sin Inventario - Pasivas Permanentes)")]
        [Tooltip("Propulsores de Salto / Jet-Boots (Costo: 25). Incrementa salto y otorga doble salto.")]
        public bool hasJetBoots = false;

        [Tooltip("Mano con Gancho Cyborg (Costo: 45). Permite anclarse y escalar con gancho.")]
        public bool hasGrapplingHook = false;

        [Tooltip("Módulo de Dash Mejorado / Hidrodash (Costo: 45). Reduce el cooldown y alarga el dash.")]
        public bool hasHydrodash = false;

        [Tooltip("Guantes Antideslizantes (Costo: 25). Reduce la inercia y deslizamiento en hielo.")]
        public bool hasAntiSlipGloves = false;

        // Eventos públicos
        public static event Action<UpgradeType> OnUpgradeUnlocked;
        public static event Action OnStatsChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                // Destruir únicamente el componente duplicado, NUNCA el GameObject
                Destroy(this);
                return;
            }

            Instance = this;

            // Si es un objeto raíz y no está sobre GameManager (que ya gestiona DontDestroyOnLoad)
            if (transform.parent == null && GetComponent<GameManager>() == null)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        public bool HasUpgrade(UpgradeType upgrade)
        {
            return upgrade switch
            {
                UpgradeType.GrapplingHook => hasGrapplingHook,
                UpgradeType.JetBoots => hasJetBoots,
                UpgradeType.AntiSlipGloves => hasAntiSlipGloves,
                UpgradeType.Hydrodash => hasHydrodash,
                _ => false
            };
        }

        /// <summary>
        /// Orden obligatorio de compra: Jet-Boots → Gancho → Hidrodash → Guantes.
        /// </summary>
        public static UpgradeType? GetPrerequisite(UpgradeType upgrade)
        {
            return upgrade switch
            {
                UpgradeType.JetBoots => null,
                UpgradeType.GrapplingHook => UpgradeType.JetBoots,
                UpgradeType.Hydrodash => UpgradeType.GrapplingHook,
                UpgradeType.AntiSlipGloves => UpgradeType.Hydrodash,
                _ => null
            };
        }

        public static string GetUpgradeDisplayName(UpgradeType upgrade)
        {
            return upgrade switch
            {
                UpgradeType.JetBoots => "Jet-Boots",
                UpgradeType.GrapplingHook => "Mano con Gancho",
                UpgradeType.Hydrodash => "Hidrodash",
                UpgradeType.AntiSlipGloves => "Guantes",
                _ => upgrade.ToString()
            };
        }

        public bool HasPrerequisite(UpgradeType upgrade)
        {
            var prereq = GetPrerequisite(upgrade);
            return !prereq.HasValue || HasUpgrade(prereq.Value);
        }

        public void UnlockUpgrade(UpgradeType upgrade)
        {
            switch (upgrade)
            {
                case UpgradeType.GrapplingHook:
                    hasGrapplingHook = true;
                    break;
                case UpgradeType.JetBoots:
                    hasJetBoots = true;
                    break;
                case UpgradeType.AntiSlipGloves:
                    hasAntiSlipGloves = true;
                    break;
                case UpgradeType.Hydrodash:
                    hasHydrodash = true;
                    break;
            }

            // Aplicar de inmediato las modificaciones al PlayerController activo
            ApplyUpgradesToPlayer();

            OnUpgradeUnlocked?.Invoke(upgrade);
            OnStatsChanged?.Invoke();
            Debug.Log($"[PlayerStats] ¡Mejora desbloqueada permanentemente: {upgrade}!");
        }

        public void ApplyUpgradesToPlayer()
        {
            var playerObj = GameObject.FindWithTag("Player");
            if (playerObj == null) return;

            var controller = playerObj.GetComponent<PlayerController>();
            if (controller == null) return;

            controller.ApplyUpgrades(this);
        }

        public void ApplyLoadedUpgrades(bool hook, bool boots, bool gloves, bool dash)
        {
            hasGrapplingHook = hook;
            hasJetBoots = boots;
            hasAntiSlipGloves = gloves;
            hasHydrodash = dash;

            ApplyUpgradesToPlayer();
            OnStatsChanged?.Invoke();
            Debug.Log($"[PlayerStats] Mejoras restauradas desde guardado: Gancho={hasGrapplingHook}, JetBoots={hasJetBoots}, Guantes={hasAntiSlipGloves}, Hidrodash={hasHydrodash}");
        }

        public void ResetStats()
        {
            hasGrapplingHook = false;
            hasJetBoots = false;
            hasAntiSlipGloves = false;
            hasHydrodash = false;
            ApplyUpgradesToPlayer();
            OnStatsChanged?.Invoke();
        }
    }
}
