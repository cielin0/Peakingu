using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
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
            public int targetCheckpoints;
            public float maxGapAllowed;
            public float maxStepAllowed;
            public string requiredUpgradeDesc;
            public ChallengeSpec[] challenges;
            public bool hasJetBoots;
        }

        private static readonly LevelSpec[] LEVELS =
        {
            new LevelSpec
            {
                scenePath = "Assets/Scenes/Nivel1.unity",
                name = "Nivel 1 (Laderas Bajas)",
                targetNormalCoins = 40,
                targetSecretCoins = 10,
                targetCheckpoints = 3,
                maxGapAllowed = 10.02f,
                maxStepAllowed = 2.74f,
                requiredUpgradeDesc = "Sin compra obligatoria (salto + dash base)",
                challenges = Nivel1SceneBuilder.MandatoryChallenges,
                hasJetBoots = false
            },
            new LevelSpec
            {
                scenePath = "Assets/Scenes/Nivel2.unity",
                name = "Nivel 2 (Ruta Helada)",
                targetNormalCoins = 45,
                targetSecretCoins = 15,
                targetCheckpoints = 4,
                maxGapAllowed = 14.22f,
                maxStepAllowed = 9.44f,
                requiredUpgradeDesc = "Jet-Boots (doble salto)",
                challenges = Nivel2SceneBuilder.MandatoryChallenges,
                hasJetBoots = true
            },
            new LevelSpec
            {
                scenePath = "Assets/Scenes/Cueva.unity",
                name = "Nivel 3 (Cueva Glaciar)",
                targetNormalCoins = 45,
                targetSecretCoins = 20,
                targetCheckpoints = 4,
                maxGapAllowed = 24.0f,
                maxStepAllowed = 14.0f,
                requiredUpgradeDesc = "Mano con Gancho (+ Jet-Boots)",
                challenges = CuevaSceneBuilder.MandatoryChallenges,
                hasJetBoots = true
            },
            new LevelSpec
            {
                scenePath = "Assets/Scenes/Nivel4.unity",
                name = "Nivel 4 (Pico Escarpado)",
                targetNormalCoins = 50,
                targetSecretCoins = 20,
                targetCheckpoints = 5,
                maxGapAllowed = 24.0f,
                maxStepAllowed = 14.0f,
                requiredUpgradeDesc = "Hidrodash (+ Jet-Boots + Gancho)",
                challenges = Nivel4SceneBuilder.MandatoryChallenges,
                hasJetBoots = true
            },
            new LevelSpec
            {
                scenePath = "Assets/Scenes/Nivel5.unity",
                name = "Nivel 5 (Cima Peakingu)",
                targetNormalCoins = 50,
                targetSecretCoins = 25,
                targetCheckpoints = 6,
                maxGapAllowed = 24.0f,
                maxStepAllowed = 14.0f,
                requiredUpgradeDesc = "Todas las mejoras",
                challenges = SummitSceneBuilder.MandatoryChallenges,
                hasJetBoots = true
            }
        };

        [MenuItem("Peakingu/Validar niveles")]
        public static void ValidateAllLevels()
        {
            string previousScene = EditorSceneManager.GetActiveScene().path;
            Debug.Log("══════════ VALIDADOR DE NIVELES PEAKINGU ══════════");
            Debug.Log("[Validador] Limitación: la medición automática de huecos/alturas analiza plataformas contiguas en Tilemap_Ground y Tilemap_Ice ordenadas por X (aproximación para ruta principal horizontal; en niveles verticales como Nivel 5 puede reportar saltos entre ramas).");

            var summaries = new List<string>();
            var usedSprites = new HashSet<string>();

            foreach (var spec in LEVELS)
            {
                if (!File.Exists(spec.scenePath))
                {
                    Debug.LogError($"[Validador] No existe la escena: {spec.scenePath}");
                    summaries.Add($"{spec.name}: ERROR (escena no encontrada)");
                    continue;
                }

                EditorSceneManager.OpenScene(spec.scenePath, OpenSceneMode.Single);
                CollectUsedSpritesInOpenScene(usedSprites);
                summaries.Add(ValidateSingleLevel(spec));
            }

            // También recolectar sprites en Menu y Final para cobertura completa
            foreach (string extraScene in new[] { "Assets/Scenes/Menu.unity", "Assets/Scenes/Final.unity" })
            {
                if (File.Exists(extraScene))
                {
                    EditorSceneManager.OpenScene(extraScene, OpenSceneMode.Single);
                    CollectUsedSpritesInOpenScene(usedSprites);
                }
            }

            ReportSpriteCoverage(usedSprites);

            Debug.Log("────────── RESUMEN POR NIVEL ──────────");
            foreach (string line in summaries)
            {
                Debug.Log(line);
            }

            if (!string.IsNullOrEmpty(previousScene) && File.Exists(previousScene))
            {
                EditorSceneManager.OpenScene(previousScene, OpenSceneMode.Single);
            }

            Debug.Log("══════════ FIN DE VALIDACIÓN ══════════");
        }

        private static string ValidateSingleLevel(LevelSpec spec)
        {
            var issues = new List<string>();

            // 1. Monedas normales y secretas
            var coins = Object.FindObjectsByType<Coin>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int normalValue = 0, secretValue = 0, normalCount = 0, secretCount = 0, coinsInsideTiles = 0;

            var tilemaps = new List<Tilemap>();
            foreach (var tm in Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
            {
                string n = tm.gameObject.name.ToLowerInvariant();
                if (n.Contains("ground") || n.Contains("ice"))
                {
                    tilemaps.Add(tm);
                }
            }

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
                    if (tm.HasTile(tm.WorldToCell(coin.transform.position)))
                    {
                        coinsInsideTiles++;
                        Debug.LogWarning($"[Validador - {spec.name}] Moneda '{coin.name}' en {coin.transform.position} está dentro de un tile sólido ({tm.gameObject.name}).");
                        break;
                    }
                }
            }

            if (normalValue != spec.targetNormalCoins) issues.Add($"monedas normales {normalValue}/{spec.targetNormalCoins}");
            if (secretValue != spec.targetSecretCoins) issues.Add($"monedas secretas {secretValue}/{spec.targetSecretCoins}");
            if (coinsInsideTiles > 0) issues.Add($"{coinsInsideTiles} monedas en tiles");

            // 2. Checkpoints (cantidad, separación <= 20u y no dentro de desafíos)
            var checkpoints = Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (checkpoints.Length != spec.targetCheckpoints)
                issues.Add($"checkpoints {checkpoints.Length}/{spec.targetCheckpoints}");

            var cpList = new List<Checkpoint>(checkpoints);
            if (spec.scenePath.Contains("Nivel5"))
                cpList.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));
            else
                cpList.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            for (int i = 1; i < cpList.Count; i++)
            {
                float dist = Vector2.Distance(cpList[i - 1].transform.position, cpList[i].transform.position);
                float allowed = 20f;
                if (spec.challenges != null)
                {
                    foreach (var c in spec.challenges)
                    {
                        bool spansX = cpList[i - 1].transform.position.x <= c.xStart + 2f && cpList[i].transform.position.x >= c.xEnd - 2f;
                        bool spansY = c.yEnd > c.yStart && cpList[i - 1].transform.position.y <= c.yStart + 3f && cpList[i].transform.position.y >= c.yEnd - 3f;
                        if ((spansX || spansY) && c.size > 12f)
                        {
                            allowed = Mathf.Max(allowed, c.size + 10f);
                        }
                    }
                }
                if (dist > allowed)
                {
                    issues.Add($"CP{i}-CP{i + 1} dist {dist:F1}u > {allowed:F0}u");
                }
            }

            // 3. Mercader y LevelGoal
            var merchant = Object.FindAnyObjectByType<MerchantNPC>(FindObjectsInactive.Include);
            var goal = Object.FindAnyObjectByType<LevelGoal>(FindObjectsInactive.Include);
            if (merchant == null) issues.Add("falta Mercader");
            if (goal == null) issues.Add("falta LevelGoal");

            // 4. Desafíos obligatorios declarados
            var grapples = Object.FindObjectsByType<GrapplePoint>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var challengeLog = new System.Text.StringBuilder();
            if (spec.challenges != null)
            {
                foreach (var c in spec.challenges)
                {
                    float marginPct = c.theoreticalMaxReach > 0f ? (c.size / c.theoreticalMaxReach) * 100f : 0f;
                    challengeLog.AppendLine($"    - {c.name} [{c.type}] x={c.xStart:F0}..{c.xEnd:F0} tam={c.size:F1}u ({c.requiredMechanic}, {marginPct:F0}% del máx {c.theoreticalMaxReach:F2}u)");

                    foreach (var cp in cpList)
                    {
                        float cx = cp.transform.position.x;
                        float cy = cp.transform.position.y;
                        bool yOverlap = c.yEnd <= c.yStart || (cy >= c.yStart - 1.5f && cy <= c.yEnd + 1.5f);
                        if (cx > c.xStart + 0.2f && cx < c.xEnd - 0.2f && yOverlap && c.type != ChallengeType.SeccionGanchoVertical)
                        {
                            issues.Add($"CP '{cp.name}' dentro de '{c.name}'");
                        }
                    }

                    if (c.type == ChallengeType.SeccionGanchoHorizontal)
                    {
                        if (c.size < 20f || c.size > 24f)
                            issues.Add($"'{c.name}' hueco gancho {c.size:F1}u fuera de 20-24u");

                        var pts = new List<float>();
                        foreach (var gp in grapples)
                        {
                            if (gp.transform.position.x >= c.xStart - 2f && gp.transform.position.x <= c.xEnd + 2f)
                                pts.Add(gp.transform.position.x);
                        }
                        pts.Sort();
                        for (int i = 1; i < pts.Count; i++)
                        {
                            if (pts[i] - pts[i - 1] > 8f)
                                issues.Add($"anclajes gancho en '{c.name}' > 8u ({pts[i] - pts[i - 1]:F1}u)");
                        }
                    }
                    else if (c.type == ChallengeType.SeccionGanchoVertical && c.size < 11f)
                    {
                        issues.Add($"'{c.name}' subida gancho {c.size:F1}u < 11u");
                    }
                    else if (c.type == ChallengeType.HuecoHorizontal && spec.hasJetBoots && c.requiredMechanic.Contains("Hidrodash") && c.size <= 18.03f)
                    {
                        issues.Add($"'{c.name}' hueco {c.size:F1}u <= 18.03u (superable con Jet-Boots+dash normal)");
                    }
                }
            }

            // 5. Medición aproximada de huecos/alturas en Tilemap
            MeasurePlatforms(tilemaps, spec, out float maxMeasuredGap, out float maxMeasuredStep);

            Debug.Log(
                $"[Validador - {spec.name}]\n" +
                $"  • Monedas normales: {normalValue} ({normalCount} objs) / {spec.targetNormalCoins} | Secretas: {secretValue} ({secretCount} objs) / {spec.targetSecretCoins} | En tiles: {coinsInsideTiles}\n" +
                $"  • Checkpoints: {checkpoints.Length} / {spec.targetCheckpoints} | Mercader: {(merchant != null ? "SÍ" : "NO")} | LevelGoal: {(goal != null ? "SÍ" : "NO")}\n" +
                $"  • Hueco máx. tilemap: {maxMeasuredGap:F2} u | Escalón máx. tilemap: {maxMeasuredStep:F2} u\n" +
                $"  • Desafíos declarados:\n{challengeLog}"
            );

            return issues.Count == 0
                ? $"  [OK] {spec.name}"
                : $"  [PROBLEMAS] {spec.name}: {string.Join("; ", issues)}";
        }

        private static void CollectUsedSpritesInOpenScene(HashSet<string> usedSprites)
        {
            foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (sr.sprite != null)
                {
                    string path = AssetDatabase.GetAssetPath(sr.sprite);
                    if (!string.IsNullOrEmpty(path)) usedSprites.Add(path);
                }
            }

            foreach (var img in Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (img.sprite != null)
                {
                    string path = AssetDatabase.GetAssetPath(img.sprite);
                    if (!string.IsNullOrEmpty(path)) usedSprites.Add(path);
                }
            }
        }

        private static void ReportSpriteCoverage(HashSet<string> usedSprites)
        {
            var expectedPaths = new List<string>();
            if (Directory.Exists("Assets/Sprites/Clean/Decor"))
            {
                foreach (string f in Directory.GetFiles("Assets/Sprites/Clean/Decor", "*.png"))
                {
                    string norm = f.Replace('\\', '/');
                    string name = Path.GetFileNameWithoutExtension(norm);
                    if (name.StartsWith("pino_") || name.StartsWith("roca_") || name.StartsWith("monticulo_") ||
                        name.StartsWith("carambano_") || name == "huellas" || name == "bandera_apagada" ||
                        name == "casa" || name == "cartel")
                    {
                        expectedPaths.Add(norm);
                    }
                }
            }
            if (File.Exists("Assets/Sprites/Clean/Background/cima.png"))
                expectedPaths.Add("Assets/Sprites/Clean/Background/cima.png");

            expectedPaths.Sort();
            var unused = new List<string>();
            foreach (string p in expectedPaths)
            {
                if (!usedSprites.Contains(p))
                {
                    unused.Add(Path.GetFileName(p));
                }
            }

            Debug.Log(unused.Count == 0
                ? "[Validador - COBERTURA DE SPRITES] 100% de los sprites de Decor/cima están usados en al menos una escena."
                : $"[Validador - COBERTURA DE SPRITES] Sin usar ({unused.Count}/{expectedPaths.Count}): {string.Join(", ", unused)}");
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

            var colTopY = new SortedDictionary<int, int>();
            foreach (var tm in tilemaps)
            {
                BoundsInt bounds = tm.cellBounds;
                foreach (var pos in bounds.allPositionsWithin)
                {
                    if (!tm.HasTile(pos)) continue;
                    if (spec.scenePath.Contains("Cueva") && pos.y >= 17) continue;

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
