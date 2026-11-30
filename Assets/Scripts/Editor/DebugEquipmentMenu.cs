using UnityEditor;
using UnityEngine;

namespace Peakingu.EditorTools
{
    public static class DebugEquipmentMenu
    {
        [MenuItem("Peakingu/Debug/Dar equipamiento Nivel 1")]
        public static void GiveLevel1Equipment()
        {
            ApplyEquipment(1, hook: false, boots: false, gloves: false, dash: false, coins: 0);
        }

        [MenuItem("Peakingu/Debug/Dar equipamiento Nivel 2")]
        public static void GiveLevel2Equipment()
        {
            ApplyEquipment(2, hook: false, boots: true, gloves: false, dash: false, coins: 25);
        }

        [MenuItem("Peakingu/Debug/Dar equipamiento Nivel 3")]
        public static void GiveLevel3Equipment()
        {
            ApplyEquipment(3, hook: true, boots: true, gloves: false, dash: false, coins: 45);
        }

        [MenuItem("Peakingu/Debug/Dar equipamiento Nivel 4")]
        public static void GiveLevel4Equipment()
        {
            // N4: Jet-Boots y Gancho activos + 45 monedas para comprar Hidrodash en la tienda del inicio
            ApplyEquipment(4, hook: true, boots: true, gloves: false, dash: false, coins: 45);
        }

        [MenuItem("Peakingu/Debug/Dar equipamiento Nivel 5")]
        public static void GiveLevel5Equipment()
        {
            ApplyEquipment(5, hook: true, boots: true, gloves: true, dash: true, coins: 25);
        }

        private static void ApplyEquipment(int level, bool hook, bool boots, bool gloves, bool dash, int coins)
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[DebugEquipmentMenu] Entra en Play Mode antes de usar 'Peakingu > Debug > Dar equipamiento'.");
                return;
            }

            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.ApplyLoadedUpgrades(hook, boots, gloves, dash);
            }
            else
            {
                Debug.LogWarning("[DebugEquipmentMenu] PlayerStats.Instance no encontrado.");
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResetCoins();
                if (coins > 0) GameManager.Instance.AddCoins(coins);
            }
            else
            {
                Debug.LogWarning("[DebugEquipmentMenu] GameManager.Instance no encontrado.");
            }

            Debug.Log($"[DebugEquipmentMenu] Equipamiento Nivel {level} aplicado: JetBoots={boots}, Gancho={hook}, Hidrodash={dash}, Guantes={gloves}, Monedas={coins}.");
        }
    }
}
