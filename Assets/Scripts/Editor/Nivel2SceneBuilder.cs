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

        private static readonly string[] SUELO_NAMES =
        {
            "suelo_esq_sup_izq", "suelo_borde_sup", "suelo_esq_sup_der",
            "suelo_borde_izq",   "suelo_relleno",   "suelo_borde_der",
            "suelo_esq_inf_izq", "suelo_borde_inf", "suelo_esq_inf_der"
        };

        // 45 monedas normales en la ruta principal
        private static readonly Vector3[] NORMAL_COINS =
        {
            // Tramo A-B (14)
            new Vector3(-3.0f, -1.2f, 0f),
            new Vector3(-1.0f, -0.2f, 0f),
            new Vector3( 2.0f, -1.2f, 0f),
            new Vector3( 4.0f, -1.2f, 0f),
            new Vector3( 6.0f, -1.2f, 0f),
            new Vector3( 8.0f,  0.2f, 0f),
            new Vector3(11.0f, -0.2f, 0f),
            new Vector3(13.0f, -0.2f, 0f),
            new Vector3(15.0f, -0.2f, 0f),
            new Vector3(17.5f,  0.5f, 0f),
            new Vector3(20.0f, -0.2f, 0f),
            new Vector3(22.0f, -0.2f, 0f),
            new Vector3(23.5f, -0.2f, 0f),
            new Vector3(24.5f,  1.2f, 0f),

            // Desafío 1 Jet-Boots y plataforma post-salto (9)
            new Vector3(25.2f,  2.8f, 0f),
            new Vector3(26.5f,  3.8f, 0f),
            new Vector3(28.0f,  3.8f, 0f),
            new Vector3(31.5f,  3.8f, 0f),
            new Vector3(33.2f,  2.8f, 0f),
            new Vector3(35.0f,  1.8f, 0f),
            new Vector3(37.0f,  1.8f, 0f),
            new Vector3(39.5f,  2.2f, 0f),
            new Vector3(42.0f,  1.8f, 0f),

            // Desafío 2 Dash (x=46..53, hueco 8u) y post-dash (11)
            new Vector3(45.5f,  2.2f, 0f),
            new Vector3(47.0f,  2.8f, 0f),
            new Vector3(48.5f,  3.2f, 0f),
            new Vector3(50.0f,  3.2f, 0f),
            new Vector3(51.5f,  2.8f, 0f),
            new Vector3(53.0f,  2.2f, 0f),
            new Vector3(55.0f,  1.8f, 0f),
            new Vector3(58.5f,  1.8f, 0f),
            new Vector3(60.5f,  3.2f, 0f),
            new Vector3(62.5f,  3.8f, 0f),
            new Vector3(64.5f,  3.8f, 0f),

            // Tramo final E hasta la meta (11)
            new Vector3(66.0f,  5.2f, 0f),
            new Vector3(67.5f,  5.8f, 0f),
            new Vector3(69.5f,  5.8f, 0f),
            new Vector3(71.0f,  6.8f, 0f),
            new Vector3(72.5f,  5.8f, 0f),
            new Vector3(73.5f,  5.8f, 0f),
            new Vector3(57.0f,  3.0f, 0f),
            new Vector3(59.0f,  3.8f, 0f),
            new Vector3(65.5f,  6.2f, 0f),
            new Vector3(70.5f,  7.4f, 0f),
            new Vector3(71.8f,  6.2f, 0f),
        };

        // 3 monedas secretas (valor 5 c/u = 15) en la ruta alternativa elevada
        private static readonly Vector3[] SECRET_COINS =
        {
            new Vector3(35.0f, 8.2f, 0f),
            new Vector3(39.5f, 8.6f, 0f),
            new Vector3(43.5f, 8.2f, 0f),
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

                // 1. Pingu y Mercader al inicio
                var player = GameObject.FindWithTag("Player");
                if (player != null)
                {
                    player.transform.position = new Vector3(-10.0f, -1.0f, 0f);
                    EditorUtility.SetDirty(player);
                }

                var merchant = Object.FindAnyObjectByType<MerchantNPC>(FindObjectsInactive.Include);
                if (merchant != null)
                {
                    merchant.transform.position = new Vector3(-5.5f, -2.0f, 0f);
                    EditorUtility.SetDirty(merchant.gameObject);
                }

                // 2. Tilemaps (Ground + Ice)
                BuildTilemaps();

                // 3. Monedas, Checkpoints, Carteles, Meta
                RebuildCoins();
                RebuildCheckpoints();
                BuildSigns();
                SetupGoal();

                // 4. Cámara, Confiner, KillZone y Fondo Parallax
                SetupCameraAndBounds();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();

                Debug.Log("[Nivel2SceneBuilder] SUCCESS: Nivel 2 'Ruta Helada' construido (~91u, 45 monedas normales, 3 secretas, 3 checkpoints, 2 desafíos obligatorios).");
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
                // A) Inicio con Mercader: x=-15..-2 (sup -2.0)
                Build2RowPlatform(tmGround, sueloTiles, -15, -2, -3);

                // B) Plataformas con huecos <= 5u (Ground)
                Build2RowPlatform(tmGround, sueloTiles, 10, 15, -2); // sup -1.0
                // Despegue Desafío 1 (Ground, nunca hielo): x=19..24 (sup -1.0)
                Build2RowPlatform(tmGround, sueloTiles, 19, 24, -2);

                // C) Saliente obligatorio Jet-Boots: +4.0u de alto (sup 3.0)
                Build2RowPlatform(tmGround, sueloTiles, 26, 32,  2);

                // Despegue Desafío 2 (Ground, nunca hielo): x=41..45 (sup 1.0)
                Build2RowPlatform(tmGround, sueloTiles, 41, 45,  0);

                // Hueco obligatorio Dash: x=46..53 (8.0u, imposible sin dash)

                // Aterrizaje Desafío 2 (Ground): x=54..59 (sup 1.0)
                Build2RowPlatform(tmGround, sueloTiles, 54, 59,  0);

                // E) Tramo final estrecho hasta la meta
                Build2RowPlatform(tmGround, sueloTiles, 67, 69,  4); // sup 5.0
                Build2RowPlatform(tmGround, sueloTiles, 72, 76,  4); // sup 5.0 (Meta)

                // Ruta alternativa elevada (doble salto + dash, cae a ruta principal si falla)
                Build2RowPlatform(tmGround, sueloTiles, 34, 36,  6); // sup 7.0
                Build2RowPlatform(tmGround, sueloTiles, 42, 45,  6); // sup 7.0
            }

            if (tmIce != null && iceTile != null)
            {
                // Tramo de hielo 1 (B)
                BuildIcePlatform(tmIce, iceTile, 1, 6, -3);    // sup -2.0
                // Tramo de hielo 2 (entre C y D)
                BuildIcePlatform(tmIce, iceTile, 34, 38, 0);   // sup 1.0
                // Plataforma estrecha final en hielo (E)
                BuildIcePlatform(tmIce, iceTile, 62, 64, 2);   // sup 3.0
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

            // Decoración
            if (tmDecor != null)
            {
                var pino1 = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Tilemaps/Tiles/Decor/pino_01.asset");
                var pino2 = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Tilemaps/Tiles/Decor/pino_02.asset");
                var roca1 = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Tilemaps/Tiles/Decor/roca_01.asset");
                if (pino1 != null) tmDecor.SetTile(new Vector3Int(-13, -2, 0), pino1);
                if (roca1 != null) tmDecor.SetTile(new Vector3Int(12, -1, 0), roca1);
                if (pino2 != null) tmDecor.SetTile(new Vector3Int(35, 7, 0), pino2);
                if (roca1 != null) tmDecor.SetTile(new Vector3Int(44, 7, 0), roca1);
                if (pino1 != null) tmDecor.SetTile(new Vector3Int(75, 5, 0), pino1);
                EditorUtility.SetDirty(tmDecor);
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
                new Vector3(29.5f, 3.95f, 0f), // CP1: tras Desafío 1 (Jet-Boots)
                new Vector3(56.5f, 1.95f, 0f), // CP2: tras Desafío 2 (Dash)
                new Vector3(63.0f, 3.95f, 0f), // CP3: ~80% del nivel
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
            c1.name = "Cartel_JetBoots";
            c1.transform.position = new Vector3(22.0f, -1.0f, 0f);
            c1.GetComponent<SignPost>()?.ConfigureInEditor(c1.GetComponentInChildren<TMPro.TextMeshProUGUI>(true), "Espacio x2\nJet-Boots");

            var c2 = (GameObject)PrefabUtility.InstantiatePrefab(cartelPrefab);
            c2.name = "Cartel_Dash";
            c2.transform.position = new Vector3(44.0f, 1.0f, 0f);
            c2.GetComponent<SignPost>()?.ConfigureInEditor(c2.GetComponentInChildren<TMPro.TextMeshProUGUI>(true), "F = Dash");
        }

        private static void SetupGoal()
        {
            var goal = Object.FindAnyObjectByType<LevelGoal>(FindObjectsInactive.Include);
            var level2Data = AssetDatabase.LoadAssetAtPath<LevelData>(LEVEL_DATA_PATH);
            if (goal != null)
            {
                goal.transform.position = new Vector3(74.5f, 6.45f, 0f);
                if (level2Data != null) goal.Configure(level2Data);
                EditorUtility.SetDirty(goal.gameObject);
            }
        }

        private static void SetupCameraAndBounds()
        {
            var confinerObj = GameObject.Find("CameraConfiner_Level1") ?? GameObject.Find("CameraConfiner");
            if (confinerObj != null)
            {
                confinerObj.name = "CameraConfiner_Level2";
                var poly = confinerObj.GetComponent<PolygonCollider2D>();
                if (poly != null)
                {
                    poly.points = new[]
                    {
                        new Vector2(-18f, -6f),
                        new Vector2( 80f, -6f),
                        new Vector2( 80f, 18f),
                        new Vector2(-18f, 18f),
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
                killZone.transform.position = new Vector3(30f, -10f, 0f);
                var box = killZone.GetComponent<BoxCollider2D>();
                if (box != null) box.size = new Vector2(160f, 4f);
                EditorUtility.SetDirty(killZone);
            }

            var bg = GameObject.Find("Background_Mountains");
            if (bg != null)
            {
                bg.transform.position = new Vector3(5.5f, 0f, 5f);
                bg.transform.localScale = new Vector3(1.45f, 1.45f, 1f);
                var parallax = bg.GetComponent<ParallaxBackground>() ?? bg.AddComponent<ParallaxBackground>();
                parallax.Configure(0.65f, 0.85f, Camera.main != null ? Camera.main.transform : null);
                EditorUtility.SetDirty(bg);
            }
        }
    }
}
