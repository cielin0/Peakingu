using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Peakingu.EditorTools
{
    public static class LevelValidator
    {
        private struct LevelSpec
        {
            public string scenePath;
            public string name;
            public int targetNormalCoins;
            public int targetSecretCoins;
            public float maxGapAllowed;
            public float maxStepAllowed;
            public string requiredUpgradeDesc;
        }

        private static readonly LevelSpec[] LEVELS =
        {
            new LevelSpec
            {
                scenePath = "Assets/Scenes/Nivel1.unity",
                name = "Nivel 1 (Laderas Bajas)",
                targetNormalCoins = 40,
                targetSecretCoins = 10,
                maxGapAllowed = 10.02f,
                maxStepAllowed = 2.74f,
                requiredUpgradeDesc = "Sin compra obligatoria (salto + dash base)"
            },
            new LevelSpec
            {
                scenePath = "Assets/Scenes/Nivel2.unity",
                name = "Nivel 2 (Ruta Helada)",
                targetNormalCoins = 45,
                targetSecretCoins = 15,
                maxGapAllowed = 14.22f,
                maxStepAllowed = 9.44f,
                requiredUpgradeDesc = "Jet-Boots (doble salto)"
            },
            new LevelSpec
            {
                scenePath = "Assets/Scenes/Cueva.unity",
                name = "Nivel 3 (Cueva Glaciar)",
                targetNormalCoins = 45,
                targetSecretCoins = 20,
                maxGapAllowed = 18.03f,
                maxStepAllowed = 9.44f,
                requiredUpgradeDesc = "Mano con Gancho (+ Jet-Boots)"
            },
            new LevelSpec
            {
                scenePath = "Assets/Scenes/Nivel4.unity",
                name = "Nivel 4 (Pico Escarpado)",
                targetNormalCoins = 50,
                targetSecretCoins = 20,
                maxGapAllowed = 20.75f,
                maxStepAllowed = 9.44f,
                requiredUpgradeDesc = "Hidrodash (+ Jet-Boots + Gancho)"
            },
            new LevelSpec
            {
                scenePath = "Assets/Scenes/Nivel5.unity",
                name = "Nivel 5 (Cima Peakingu)",
                targetNormalCoins = 50,
                targetSecretCoins = 25,
                maxGapAllowed = 20.75f,
                maxStepAllowed = 9.44f,
                requiredUpgradeDesc = "Todas las mejoras"
            }
        };

        [MenuItem("Peakingu/Validar niveles")]
        public static void ValidateAllLevels()
        {
            string previousScene = EditorSceneManager.GetActiveScene().path;
            Debug.Log("══════════ VALIDADOR DE NIVELES PEAKINGU ══════════");
            Debug.Log("[Validador] Limitación: la medición de huecos/alturas analiza plataformas contiguas en Tilemap_Ground y Tilemap_Ice ordenadas por X (aproximación para ruta principal horizontal; en niveles muy verticales como Nivel 5 puede reportar saltos entre ramas).");

            foreach (var spec in LEVELS)
            {
                if (!File.Exists(spec.scenePath))
                {
                    Debug.LogError($"[Validador] No existe la escena: {spec.scenePath}");
                    continue;
                }

                EditorSceneManager.OpenScene(spec.scenePath, OpenSceneMode.Single);
                ValidateSingleLevel(spec);
            }

            if (!string.IsNullOrEmpty(previousScene) && File.Exists(previousScene))
            {
                EditorSceneManager.OpenScene(previousScene, OpenSceneMode.Single);
            }

            Debug.Log("══════════ FIN DE VALIDACIÓN ══════════");
        }

        private static void ValidateSingleLevel(LevelSpec spec)
        {
            // 1. Monedas normales y secretas
            var coins = Object.FindObjectsByType<Coin>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int normalValue = 0;
            int secretValue = 0;
            int normalCount = 0;
            int secretCount = 0;

            var tilemaps = new List<Tilemap>();
            foreach (var tm in Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
            {
                string n = tm.gameObject.name.ToLowerInvariant();
                if (n.Contains("ground") || n.Contains("ice"))
                {
                    tilemaps.Add(tm);
                }
            }

            int coinsInsideTiles = 0;
            foreach (var coin in coins)
            {
                if (coin.Value > 1)
                {
                    secretCount++;
                    secretValue += coin.Value;
                }
                else
                {
                    normalCount++;
                    normalValue += coin.Value;
                }

                foreach (var tm in tilemaps)
                {
                    Vector3Int cell = tm.WorldToCell(coin.transform.position);
                    if (tm.HasTile(cell))
                    {
                        coinsInsideTiles++;
                        Debug.LogWarning($"[Validador - {spec.name}] Moneda '{coin.name}' en {coin.transform.position} está dentro de un tile sólido ({tm.gameObject.name}).");
                        break;
                    }
                }
            }

            // 2. Checkpoints
            var checkpoints = Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            // 3. Mercader y LevelGoal
            var merchant = Object.FindAnyObjectByType<MerchantNPC>(FindObjectsInactive.Include);
            var goal = Object.FindAnyObjectByType<LevelGoal>(FindObjectsInactive.Include);

            // 4. Medición aproximada de huecos y alturas entre plataformas
            MeasurePlatforms(tilemaps, spec, out float maxMeasuredGap, out float maxMeasuredStep);

            Debug.Log(
                $"[Validador - {spec.name}]\n" +
                $"  • Monedas normales: {normalValue} ({normalCount} objs) / objetivo {spec.targetNormalCoins}\n" +
                $"  • Monedas secretas: {secretValue} ({secretCount} objs) / objetivo {spec.targetSecretCoins}\n" +
                $"  • Monedas dentro de tiles: {coinsInsideTiles}\n" +
                $"  • Checkpoints: {checkpoints.Length}\n" +
                $"  • Mercader: {(merchant != null ? "SÍ" : "NO")} | LevelGoal: {(goal != null ? "SÍ" : "NO")}\n" +
                $"  • Requisito: {spec.requiredUpgradeDesc}\n" +
                $"  • Hueco máx. aprox.: {maxMeasuredGap:F2} u (límite {spec.maxGapAllowed:F2} u) | Escalón máx. aprox.: {maxMeasuredStep:F2} u (límite {spec.maxStepAllowed:F2} u)"
            );

            if (merchant == null)
                Debug.LogWarning($"[Validador - {spec.name}] Falta MerchantNPC en la escena.");
            if (goal == null)
                Debug.LogWarning($"[Validador - {spec.name}] Falta LevelGoal en la escena.");
            if (maxMeasuredGap > spec.maxGapAllowed)
                Debug.LogWarning($"[Validador - {spec.name}] Posible hueco horizontal ({maxMeasuredGap:F2} u) mayor al alcance ({spec.maxGapAllowed:F2} u).");
            if (maxMeasuredStep > spec.maxStepAllowed)
                Debug.LogWarning($"[Validador - {spec.name}] Posible escalón vertical ({maxMeasuredStep:F2} u) mayor al alcance ({spec.maxStepAllowed:F2} u).");
        }

        private struct PlatformSpan
        {
            public int minX;
            public int maxX;
            public int topY;
        }

        private static void MeasurePlatforms(List<Tilemap> tilemaps, LevelSpec spec, out float maxGap, out float maxStep)
        {
            maxGap = 0f;
            maxStep = 0f;

            // Mapear la Y máxima ocupada en cada columna X
            var colTopY = new SortedDictionary<int, int>();
            foreach (var tm in tilemaps)
            {
                BoundsInt bounds = tm.cellBounds;
                foreach (var pos in bounds.allPositionsWithin)
                {
                    if (!tm.HasTile(pos)) continue;
                    // Ignorar techo de la cueva (y >= 7 en Cueva)
                    if (spec.scenePath.Contains("Cueva") && pos.y >= 6) continue;

                    if (!colTopY.TryGetValue(pos.x, out int existingY) || pos.y > existingY)
                    {
                        colTopY[pos.x] = pos.y;
                    }
                }
            }

            if (colTopY.Count == 0) return;

            var spans = new List<PlatformSpan>();
            PlatformSpan current = default;
            bool hasCurrent = false;

            foreach (var kv in colTopY)
            {
                if (!hasCurrent)
                {
                    current = new PlatformSpan { minX = kv.Key, maxX = kv.Key, topY = kv.Value };
                    hasCurrent = true;
                }
                else if (kv.Key == current.maxX + 1 && Mathf.Abs(kv.Value - current.topY) <= 1)
                {
                    current.maxX = kv.Key;
                    current.topY = Mathf.Max(current.topY, kv.Value);
                }
                else
                {
                    spans.Add(current);
                    current = new PlatformSpan { minX = kv.Key, maxX = kv.Key, topY = kv.Value };
                }
            }
            if (hasCurrent) spans.Add(current);

            for (int i = 1; i < spans.Count; i++)
            {
                float gap = Mathf.Max(0f, (spans[i].minX - spans[i - 1].maxX - 1));
                float step = spans[i].topY - spans[i - 1].topY;
                if (gap > maxGap) maxGap = gap;
                if (step > maxStep) maxStep = step;
            }
        }
    }
}
