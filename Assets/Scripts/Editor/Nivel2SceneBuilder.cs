using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.Cinemachine;

namespace Peakingu.EditorTools
{
    public static class Nivel2SceneBuilder
    {
        private const string SCENE_PATH = "Assets/Scenes/Nivel2.unity";
        private const string LEVEL_DATA_PATH = "Assets/Resources/Levels/Level_2.asset";
        private const string TILES_DIR = "Assets/Tilemaps/Tiles";
        private const string ICE_TILE_PATH = "Assets/Tilemaps/Ice_RandomTile.asset";
        private const string ICE_PHYSICS_MAT_PATH = "Assets/Physics/Ice_Material2D.physicsMaterial2D";
        private const string COIN_PREFAB_PATH = "Assets/Prefabs/Coin.prefab";
        private const string COIN_SECRET_PREFAB_PATH = "Assets/Prefabs/Coin_Secret.prefab";
        private const string CHECKPOINT_PREFAB_PATH = "Assets/Prefabs/Checkpoint.prefab";
        private const string CARTEL_PREFAB_PATH = "Assets/Prefabs/Cartel.prefab";
        private const string GOAL_PREFAB_PATH = "Assets/Prefabs/LevelGoal.prefab";

        public static readonly ChallengeSpec[] MandatoryChallenges =
        {
            new ChallengeSpec
            {
                name = "Acto 1 (Enseñar): Saliente Jet-Boots 3.0u",
                type = ChallengeType.EscalonVertical,
                xStart = 0f,
                xEnd = 2f,
                size = 3.0f,
                requiredMechanic = "Jet-Boots (1 salto)",
                theoreticalMaxReach = 4.35f
            },
            new ChallengeSpec
            {
                name = "Acto 2 (Practicar): Escalera Doble Salto (5/6/7u)",
                type = ChallengeType.EscalonVertical,
                xStart = 8f,
                xEnd = 13f,
                size = 7.0f,
                requiredMechanic = "Jet-Boots (doble salto)",
                theoreticalMaxReach = 9.44f
            },
            new ChallengeSpec
            {
                name = "Acto 2 (Practicar): Hueco Doble Salto 12.0u",
                type = ChallengeType.HuecoHorizontal,
                xStart = 20f,
                xEnd = 32f,
                size = 12.0f,
                requiredMechanic = "Jet-Boots (doble salto)",
                theoreticalMaxReach = 14.22f
            },
            new ChallengeSpec
            {
                name = "Acto 3 (Examen): Hueco Combinado 14.0u",
                type = ChallengeType.HuecoHorizontal,
                xStart = 53f,
                xEnd = 67f,
                size = 14.0f,
                requiredMechanic = "Jet-Boots + Dash normal",
                theoreticalMaxReach = 18.03f
            },
            new ChallengeSpec
            {
                name = "Acto 3 (Examen): Salto Final Preciso 11.0u",
                type = ChallengeType.HuecoHorizontal,
                xStart = 73f,
                xEnd = 84f,
                size = 11.0f,
                requiredMechanic = "Jet-Boots (doble salto)",
                theoreticalMaxReach = 14.22f
            }
        };

        private static readonly string[] SUELO_NAMES =
        {
            "suelo_esq_sup_izq", "suelo_borde_sup", "suelo_esq_sup_der",
            "suelo_borde_izq",   "suelo_relleno",   "suelo_borde_der",
            "suelo_esq_inf_izq", "suelo_borde_inf", "suelo_esq_inf_der"
        };

        // 45 monedas normales en la ruta principal
        private static readonly Vector3[] NORMAL_COINS =
        {
            // Acto 1: Enseñar (6)
            new Vector3(-8.5f, -1.2f, 0f),
            new Vector3(-3.5f, -1.2f, 0f),
            new Vector3( 0.5f,  0.2f, 0f),
            new Vector3( 2.5f,  1.8f, 0f),
            new Vector3( 4.0f,  1.8f, 0f),
            new Vector3( 5.5f,  1.8f, 0f),

            // Acto 2: Escalera doble salto + hueco 12u (18)
            new Vector3(10.5f,  6.8f, 0f),
            new Vector3(11.5f,  6.8f, 0f),
            new Vector3( 7.5f, 12.8f, 0f),
            new Vector3( 8.5f, 12.8f, 0f),
            new Vector3(15.5f, 19.8f, 0f),
            new Vector3(17.5f, 19.8f, 0f),
            // Arco sobre Hueco 12u (x=20..31)
            new Vector3(21.0f, 21.0f, 0f),
            new Vector3(23.0f, 22.0f, 0f),
            new Vector3(25.0f, 22.5f, 0f),
            new Vector3(27.0f, 22.5f, 0f),
            new Vector3(29.0f, 22.0f, 0f),
            new Vector3(31.0f, 21.0f, 0f),
            new Vector3(35.0f, 19.8f, 0f),
            new Vector3(37.0f, 19.8f, 0f),
            new Vector3(40.5f, 19.8f, 0f),
            new Vector3(42.5f, 19.8f, 0f),
            new Vector3(44.0f, 19.8f, 0f),
            new Vector3(48.0f, 19.8f, 0f),

            // Acto 3: Examen (hueco 14u + salto final 11u) (21)
            new Vector3(54.0f, 20.8f, 0f),
            new Vector3(56.0f, 22.0f, 0f),
            new Vector3(58.0f, 22.8f, 0f),
            new Vector3(60.0f, 23.0f, 0f),
            new Vector3(62.0f, 22.8f, 0f),
            new Vector3(64.0f, 22.0f, 0f),
            new Vector3(66.0f, 20.8f, 0f),
            new Vector3(68.0f, 19.8f, 0f),
            new Vector3(70.0f, 19.8f, 0f),
            new Vector3(71.5f, 19.8f, 0f),
            // Salto final 11u (x=73..83)
            new Vector3(74.0f, 20.8f, 0f),
            new Vector3(76.0f, 21.8f, 0f),
            new Vector3(78.0f, 22.2f, 0f),
            new Vector3(80.0f, 21.8f, 0f),
            new Vector3(82.0f, 20.8f, 0f),
            new Vector3(84.5f, 19.8f, 0f),
            new Vector3(86.0f, 19.8f, 0f),
            new Vector3(24.0f, 20.8f, 0f),
            new Vector3(28.0f, 20.8f, 0f),
            new Vector3(59.0f, 21.2f, 0f),
            new Vector3(61.0f, 21.2f, 0f),
        };

        // 3 monedas secretas (15 valor total) en cadena alta sobre ruta principal
        private static readonly Vector3[] SECRET_COINS =
        {
            new Vector3(37.5f, 25.2f, 0f),
            new Vector3(43.5f, 29.2f, 0f),
            new Vector3(49.5f, 25.2f, 0f),
        };

        [MenuItem("Tools/Peakingu/Construir Nivel 2 (Ruta Helada)")]
        public static void BuildNivel2()
        {
            try
            {
                if (!File.Exists(SCENE_PATH))
                {
                    Debug.LogError($"[Nivel2SceneBuilder] No existe {SCENE_PATH}");
                    return;
                }

                var scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);

                var root = GameObject.Find("[Scene] Nivel 1");
                if (root != null) root.name = "[Scene] Nivel 2: Ruta Helada";

                var player = GameObject.FindWithTag("Player");
                if (player != null)
                {
                    player.transform.position = new Vector3(-11.0f, -1.0f, 0f);
                    EditorUtility.SetDirty(player);
                }

                var merchant = Object.FindAnyObjectByType<MerchantNPC>(FindObjectsInactive.Include);
                if (merchant != null)
                {
                    merchant.transform.position = new Vector3(-6.0f, -2.0f, 0f);
                    EditorUtility.SetDirty(merchant.gameObject);
                }

                BuildTilemaps();
                RebuildCoins();
                RebuildCheckpoints();
                BuildSigns();
                SetupGoal();
                SetupCameraAndBounds();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();

                Debug.Log("[Nivel2SceneBuilder] SUCCESS: Nivel 2 (3 actos, doble salto Jet-Boots, 45 monedas + 3 secretas, 4 checkpoints).");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[Nivel2SceneBuilder] Error: {ex}");
            }
        }

        private static void BuildTilemaps()
        {
            Tile[] sueloTiles = new Tile[SUELO_NAMES.Length];
            for (int i = 0; i < SUELO_NAMES.Length; i++)
            {
                sueloTiles[i] = AssetDatabase.LoadAssetAtPath<Tile>($"{TILES_DIR}/{SUELO_NAMES[i]}.asset");
            }

            var iceTile = AssetDatabase.LoadAssetAtPath<TileBase>(ICE_TILE_PATH);
            var iceMat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(ICE_PHYSICS_MAT_PATH);

            var groundObj = GameObject.Find("Grid/Ground") ?? GameObject.Find("Ground");
            var iceObj = GameObject.Find("Grid/Ice") ?? GameObject.Find("Ice");
            var decorObj = GameObject.Find("Grid/Decoration") ?? GameObject.Find("Decoration");

            Tilemap tmGround = groundObj != null ? groundObj.GetComponent<Tilemap>() : null;
            Tilemap tmIce = iceObj != null ? iceObj.GetComponent<Tilemap>() : null;
            Tilemap tmDecor = decorObj != null ? decorObj.GetComponent<Tilemap>() : null;

            if (tmGround != null) tmGround.ClearAllTiles();
            if (tmIce != null) tmIce.ClearAllTiles();
            if (tmDecor != null)
            {
                tmDecor.ClearAllTiles();
                tmDecor.tileAnchor = new Vector3(0.5f, 0f, 0f);
            }

            if (tmGround != null)
            {
                // Acto 1 (Enseñar): Inicio x=-15..0 (sup -2.0) -> saliente +3.0u x=2..8 (sup 1.0)
                Build2RowPlatform(tmGround, sueloTiles, -15, 0, -3);
                Build2RowPlatform(tmGround, sueloTiles,   2, 8,  0);

                // Acto 2 (Practicar): Escalera zigzag doble salto (5u, 6u, 7u)
                Build2RowPlatform(tmGround, sueloTiles,  9, 12,  5); // sup 6.0 (+5u)
                Build2RowPlatform(tmGround, sueloTiles,  6,  9, 11); // sup 12.0 (+6u)
                Build2RowPlatform(tmGround, sueloTiles, 12, 19, 18); // sup 19.0 (+7u)

                // Hueco Doble Salto 12.0u: x=20..31 -> Aterrizaje x=32..38 (sup 19.0)
                Build2RowPlatform(tmGround, sueloTiles, 32, 38, 18);

                // Despegue firme (nieve, nunca hielo) para Examen: x=47..52 (sup 19.0)
                Build2RowPlatform(tmGround, sueloTiles, 47, 52, 18);

                // Hueco Combinado 14.0u: x=53..66 -> aterriza en hielo x=67..72 (6u >= 3u)
                // Salto Final 11.0u: x=73..83 -> Meta x=84..90 (sup 19.0)
                Build2RowPlatform(tmGround, sueloTiles, 84, 90, 18);

                // Ruta alternativa alta (doble salto en secuencia, cae a ruta principal x=35..52)
                Build2RowPlatform(tmGround, sueloTiles, 36, 39, 23); // sup 24.0
                Build2RowPlatform(tmGround, sueloTiles, 42, 45, 27); // sup 28.0
                Build2RowPlatform(tmGround, sueloTiles, 48, 51, 23); // sup 24.0
            }

            // Hielo solo en 2 tramos (nunca en despegues de desafíos obligatorios)
            if (tmIce != null && iceTile != null)
            {
                BuildIcePlatform(tmIce, iceTile, 40, 44, 18); // Tramo 1: x=40..44 (5u)
                BuildIcePlatform(tmIce, iceTile, 67, 72, 18); // Tramo 2: x=67..72 (6u >= 3u)
            }

            if (iceObj != null && iceMat != null)
            {
                var iceTmCol = iceObj.GetComponent<TilemapCollider2D>();
                if (iceTmCol != null) iceTmCol.sharedMaterial = iceMat;
                var iceComp = iceObj.GetComponent<CompositeCollider2D>();
                if (iceComp != null) iceComp.sharedMaterial = iceMat;
                var iceRb = iceObj.GetComponent<Rigidbody2D>();
                if (iceRb != null) iceRb.sharedMaterial = iceMat;
            }

            RefreshTilemapAndCollider(groundObj, tmGround);
            RefreshTilemapAndCollider(iceObj, tmIce);
        }

        private static void Build2RowPlatform(Tilemap tm, Tile[] tiles, int xStart, int xEnd, int yTop)
        {
            if (tiles == null || tiles.Length < 9) return;
            tm.SetTile(new Vector3Int(xStart, yTop, 0), tiles[0]);
            for (int x = xStart + 1; x < xEnd; x++) tm.SetTile(new Vector3Int(x, yTop, 0), tiles[1]);
            tm.SetTile(new Vector3Int(xEnd, yTop, 0), tiles[2]);

            int yBot = yTop - 1;
            tm.SetTile(new Vector3Int(xStart, yBot, 0), tiles[6]);
            for (int x = xStart + 1; x < xEnd; x++) tm.SetTile(new Vector3Int(x, yBot, 0), tiles[7]);
            tm.SetTile(new Vector3Int(xEnd, yBot, 0), tiles[8]);
        }

        private static void BuildIcePlatform(Tilemap tm, TileBase iceTile, int xStart, int xEnd, int yTop)
        {
            for (int x = xStart; x <= xEnd; x++)
            {
                tm.SetTile(new Vector3Int(x, yTop, 0), iceTile);
                tm.SetTile(new Vector3Int(x, yTop - 1, 0), iceTile);
            }
        }

        private static void RefreshTilemapAndCollider(GameObject obj, Tilemap tm)
        {
            if (obj == null || tm == null) return;
            tm.RefreshAllTiles();
            var tmCol = obj.GetComponent<TilemapCollider2D>();
            if (tmCol != null) tmCol.ProcessTilemapChanges();
            var comp = obj.GetComponent<CompositeCollider2D>();
            if (comp != null) comp.GenerateGeometry();
            EditorUtility.SetDirty(obj);
        }

        private static void RebuildCoins()
        {
            var oldContainer = GameObject.Find("Coins_Container");
            if (oldContainer != null) Object.DestroyImmediate(oldContainer);
            foreach (var c in Object.FindObjectsByType<Coin>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(c.gameObject);
            }

            var coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(COIN_PREFAB_PATH);
            var secretPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(COIN_SECRET_PREFAB_PATH);
            var container = new GameObject("Coins_Container");

            if (coinPrefab != null)
            {
                for (int i = 0; i < NORMAL_COINS.Length; i++)
                {
                    var c = (GameObject)PrefabUtility.InstantiatePrefab(coinPrefab, container.transform);
                    c.name = $"Coin_{i + 1}";
                    c.transform.position = NORMAL_COINS[i];
                }
            }

            if (secretPrefab != null)
            {
                for (int i = 0; i < SECRET_COINS.Length; i++)
                {
                    var s = (GameObject)PrefabUtility.InstantiatePrefab(secretPrefab, container.transform);
                    s.name = $"Coin_Secret_{i + 1}";
                    s.transform.position = SECRET_COINS[i];
                }
            }
        }

        private static void RebuildCheckpoints()
        {
            var oldContainer = GameObject.Find("Checkpoints_Container");
            if (oldContainer != null) Object.DestroyImmediate(oldContainer);
            foreach (var cp in Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(cp.gameObject);
            }

            var cpPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CHECKPOINT_PREFAB_PATH);
            if (cpPrefab == null) return;

            var container = new GameObject("Checkpoints_Container");
            Vector3[] positions =
            {
                new Vector3( 7.0f,  1.95f, 0f), // CP1: tras Enseñar
                new Vector3(13.5f, 19.95f, 0f), // CP2: tras Escalera doble salto (19.1u de CP1)
                new Vector3(33.0f, 19.95f, 0f), // CP3: tras Hueco 12u (19.5u de CP2)
                new Vector3(51.0f, 19.95f, 0f), // CP4: antes de Examen (18.0u de CP3)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var cp = (GameObject)PrefabUtility.InstantiatePrefab(cpPrefab, container.transform);
                cp.name = $"Checkpoint_{i + 1}";
                cp.transform.position = positions[i];
            }
        }

        private static void BuildSigns()
        {
            foreach (var s in Object.FindObjectsByType<SignPost>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(s.gameObject);
            }

            var cartelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CARTEL_PREFAB_PATH);
            if (cartelPrefab == null) return;

            var c1 = (GameObject)PrefabUtility.InstantiatePrefab(cartelPrefab);
            c1.name = "Cartel_DobleSalto";
            c1.transform.position = new Vector3(-1.5f, -2.0f, 0f);
            c1.GetComponent<SignPost>()?.ConfigureInEditor(c1.GetComponentInChildren<TMPro.TextMeshProUGUI>(true), "Espacio x2\n= Doble Salto");
        }

        private static void SetupGoal()
        {
            var goal = Object.FindAnyObjectByType<LevelGoal>(FindObjectsInactive.Include);
            var level2Data = AssetDatabase.LoadAssetAtPath<LevelData>(LEVEL_DATA_PATH);
            if (goal != null)
            {
                goal.transform.position = new Vector3(88.0f, 20.45f, 0f);
                if (level2Data != null) goal.Configure(level2Data);
                EditorUtility.SetDirty(goal.gameObject);
            }
        }

        private static void SetupCameraAndBounds()
        {
            var confinerObj = GameObject.Find("CameraConfiner_Level2") ?? GameObject.Find("CameraConfiner_Level1") ?? GameObject.Find("CameraConfiner");
            if (confinerObj != null)
            {
                confinerObj.name = "CameraConfiner_Level2";
                var poly = confinerObj.GetComponent<PolygonCollider2D>();
                if (poly != null)
                {
                    poly.points = new[]
                    {
                        new Vector2(-18f, -6f),
                        new Vector2( 95f, -6f),
                        new Vector2( 95f, 36f),
                        new Vector2(-18f, 36f),
                    };
                    EditorUtility.SetDirty(poly);
                }

                var cmCam = Object.FindAnyObjectByType<CinemachineConfiner2D>();
                if (cmCam != null)
                {
                    cmCam.InvalidateBoundingShapeCache();
                    EditorUtility.SetDirty(cmCam);
                }
            }

            var killZone = GameObject.Find("KillZone");
            if (killZone != null)
            {
                killZone.transform.position = new Vector3(38f, -10f, 0f);
                var box = killZone.GetComponent<BoxCollider2D>();
                if (box != null) box.size = new Vector2(180f, 4f);
                EditorUtility.SetDirty(killZone);
            }

            var bg = GameObject.Find("Background_Mountains");
            if (bg != null)
            {
                bg.transform.position = new Vector3(7.5f, 0f, 5f);
                bg.transform.localScale = new Vector3(1.55f, 1.55f, 1f);
                var parallax = bg.GetComponent<ParallaxBackground>() ?? bg.AddComponent<ParallaxBackground>();
                parallax.Configure(0.70f, 0.85f, Camera.main != null ? Camera.main.transform : null);
                EditorUtility.SetDirty(bg);
            }
        }
    }
}
