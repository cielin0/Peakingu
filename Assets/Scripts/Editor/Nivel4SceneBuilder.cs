using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.Cinemachine;

namespace Peakingu.EditorTools
{
    public static class Nivel4SceneBuilder
    {
        private const string SCENE_PATH = "Assets/Scenes/Nivel4.unity";
        private const string LEVEL_DATA_PATH = "Assets/Resources/Levels/Level_4.asset";
        private const string TILES_DIR = "Assets/Tilemaps/Tiles";
        private const string ICE_TILE_PATH = "Assets/Tilemaps/Ice_RandomTile.asset";
        private const string ICE_PHYSICS_MAT_PATH = "Assets/Physics/Ice_Material2D.physicsMaterial2D";
        private const string COIN_PREFAB_PATH = "Assets/Prefabs/Coin.prefab";
        private const string COIN_SECRET_PREFAB_PATH = "Assets/Prefabs/Coin_Secret.prefab";
        private const string CHECKPOINT_PREFAB_PATH = "Assets/Prefabs/Checkpoint.prefab";
        private const string GRAPPLE_PREFAB_PATH = "Assets/Prefabs/GrapplePoint.prefab";
        private const string STALACTITE_PREFAB_PATH = "Assets/Prefabs/Stalactite.prefab";
        private const string CARTEL_PREFAB_PATH = "Assets/Prefabs/Cartel.prefab";
        private const string GOAL_PREFAB_PATH = "Assets/Prefabs/LevelGoal.prefab";

        private static readonly string[] SUELO_NAMES =
        {
            "suelo_esq_sup_izq", "suelo_borde_sup", "suelo_esq_sup_der",
            "suelo_borde_izq",   "suelo_relleno",   "suelo_borde_der",
            "suelo_esq_inf_izq", "suelo_borde_inf", "suelo_esq_inf_der"
        };

        // 50 monedas normales en la ruta principal
        private static readonly Vector3[] NORMAL_COINS =
        {
            // A) Inicio (4)
            new Vector3(-9.0f, -1.2f, 0f),
            new Vector3(-7.5f, -1.2f, 0f),
            new Vector3(-4.0f, -1.2f, 0f),
            new Vector3(-2.5f, -1.2f, 0f),

            // B) Desafío Hidrodash 11u x=1..11 (9)
            new Vector3( 1.5f, -0.5f, 0f),
            new Vector3( 3.2f,  0.2f, 0f),
            new Vector3( 5.0f,  0.6f, 0f),
            new Vector3( 6.8f,  0.6f, 0f),
            new Vector3( 8.6f,  0.2f, 0f),
            new Vector3(10.5f, -0.5f, 0f),
            new Vector3(12.5f, -1.2f, 0f),
            new Vector3(14.0f, -1.2f, 0f),
            new Vector3(17.0f, -1.2f, 0f),

            // C) Sección vertical 12u con Gancho (9)
            new Vector3(20.0f, -1.2f, 0f),
            new Vector3(21.5f,  1.2f, 0f),
            new Vector3(23.0f,  3.5f, 0f),
            new Vector3(24.5f,  5.8f, 0f),
            new Vector3(26.0f,  5.8f, 0f),
            new Vector3(27.5f,  8.5f, 0f),
            new Vector3(29.0f, 10.8f, 0f),
            new Vector3(30.0f, 10.8f, 0f),
            new Vector3(32.5f, 10.8f, 0f),

            // D) Plataformas de hielo (10)
            new Vector3(34.5f, 11.2f, 0f),
            new Vector3(36.5f, 10.8f, 0f),
            new Vector3(38.5f, 10.8f, 0f),
            new Vector3(40.5f, 10.8f, 0f),
            new Vector3(43.0f, 11.2f, 0f),
            new Vector3(45.5f,  9.8f, 0f),
            new Vector3(47.5f,  9.8f, 0f),
            new Vector3(49.5f,  9.8f, 0f),
            new Vector3(51.5f, 10.2f, 0f),
            new Vector3(54.0f,  8.8f, 0f),

            // E) Doble Hidrodash x=58..67 y x=72..81 (12)
            new Vector3(58.5f,  9.6f, 0f),
            new Vector3(60.5f, 10.2f, 0f),
            new Vector3(62.5f, 10.4f, 0f),
            new Vector3(64.5f, 10.2f, 0f),
            new Vector3(66.5f,  9.6f, 0f),
            new Vector3(69.5f,  8.8f, 0f),
            new Vector3(72.5f,  9.6f, 0f),
            new Vector3(74.5f, 10.2f, 0f),
            new Vector3(76.5f, 10.4f, 0f),
            new Vector3(78.5f, 10.2f, 0f),
            new Vector3(80.5f,  9.6f, 0f),
            new Vector3(82.5f,  8.8f, 0f),

            // F) Tramo final hacia la meta (6)
            new Vector3(85.5f,  8.8f, 0f),
            new Vector3(87.0f,  9.8f, 0f),
            new Vector3(88.5f,  9.8f, 0f),
            new Vector3(91.0f,  9.8f, 0f),
            new Vector3(92.5f,  9.8f, 0f),
            new Vector3(93.5f,  9.8f, 0f),
        };

        // 4 monedas secretas (valor 5 c/u = 20) en ruta alta opcional
        private static readonly Vector3[] SECRET_COINS =
        {
            new Vector3(39.0f, 16.2f, 0f),
            new Vector3(43.0f, 17.0f, 0f),
            new Vector3(46.5f, 17.0f, 0f),
            new Vector3(50.0f, 16.2f, 0f),
        };

        [MenuItem("Tools/Peakingu/Construir Nivel 4 (Pico Escarpado)")]
        public static void BuildNivel4()
        {
            try
            {
                if (!File.Exists(SCENE_PATH))
                {
                    Debug.LogError($"[Nivel4SceneBuilder] No existe {SCENE_PATH}");
                    return;
                }

                var scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);

                var root = GameObject.Find("[Scene] Nivel 1");
                if (root != null) root.name = "[Scene] Nivel 4: Pico Escarpado";

                // 1. Pingu y Mercader al inicio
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

                // 2. Tilemaps (Ground + Ice)
                BuildTilemaps();

                // 3. GrapplePoints, Estalactitas, Monedas, Checkpoints, Carteles, Meta
                BuildGrapplePoints();
                BuildStalactites();
                RebuildCoins();
                RebuildCheckpoints();
                BuildSigns();
                SetupGoal();

                // 4. Cámara, Confiner, KillZone y Fondo atardecer con parallax
                SetupCameraAndBounds();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();

                Debug.Log("[Nivel4SceneBuilder] SUCCESS: Nivel 4 'Pico Escarpado' construido (~111u, 50 monedas + 4 secretas, 4 checkpoints, doble Hidrodash, sección vertical 12u).");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[Nivel4SceneBuilder] Error: {ex}");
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
                // A) Inicio con Mercader: x=-15..0 (sup -2.0)
                Build2RowPlatform(tmGround, sueloTiles, -15, 0, -3);

                // B) Desafío obligatorio 1 (Hidrodash): hueco x=1..11 (11.0u) -> aterrizaje x=12..18 (sup -2.0)
                Build2RowPlatform(tmGround, sueloTiles, 12, 18, -3);

                // C) Sección vertical ~12u con Gancho
                Build2RowPlatform(tmGround, sueloTiles, 19, 22, -3); // sup -2.0
                Build2RowPlatform(tmGround, sueloTiles, 24, 27,  4); // sup 5.0
                Build2RowPlatform(tmGround, sueloTiles, 28, 33,  9); // sup 10.0

                // Despegue D->E (nieve): x=53..57 (sup 8.0)
                Build2RowPlatform(tmGround, sueloTiles, 53, 57,  7);

                // E) Doble Hidrodash: hueco 1 (x=58..67, 10u) -> plataforma media 4u (x=68..71) -> hueco 2 (x=72..81, 10u) -> aterrizaje (x=82..86)
                Build2RowPlatform(tmGround, sueloTiles, 68, 71,  7); // sup 8.0
                Build2RowPlatform(tmGround, sueloTiles, 82, 86,  7); // sup 8.0

                // F) Tramo final y meta
                Build2RowPlatform(tmGround, sueloTiles, 88, 91,  8); // sup 9.0
                Build2RowPlatform(tmGround, sueloTiles, 92, 96,  8); // sup 9.0 (Meta)

                // Ruta alternativa alta (Gancho + Hidrodash)
                Build2RowPlatform(tmGround, sueloTiles, 38, 40, 14); // sup 15.0
                Build2RowPlatform(tmGround, sueloTiles, 49, 51, 14); // sup 15.0
            }

            if (tmIce != null && iceTile != null)
            {
                // D) Plataformas de hielo con huecos medianos
                BuildIcePlatform(tmIce, iceTile, 36, 41, 9); // sup 10.0
                BuildIcePlatform(tmIce, iceTile, 45, 50, 8); // sup 9.0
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

            if (tmDecor != null)
            {
                var pino1 = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Tilemaps/Tiles/Decor/pino_01.asset");
                var roca1 = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Tilemaps/Tiles/Decor/roca_01.asset");
                if (pino1 != null) tmDecor.SetTile(new Vector3Int(-13, -2, 0), pino1);
                if (roca1 != null) tmDecor.SetTile(new Vector3Int(17, -2, 0), roca1);
                if (pino1 != null) tmDecor.SetTile(new Vector3Int(95, 9, 0), pino1);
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

        private static void BuildGrapplePoints()
        {
            var old = GameObject.Find("GrapplePoints_Container");
            if (old != null) Object.DestroyImmediate(old);
            foreach (var g in Object.FindObjectsByType<GrapplePoint>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(g.gameObject);
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(GRAPPLE_PREFAB_PATH);
            if (prefab == null) return;

            var container = new GameObject("GrapplePoints_Container");
            Vector3[] positions =
            {
                // C) Sección vertical ~12u (4)
                new Vector3(21.5f,  3.5f, 0f),
                new Vector3(24.5f,  7.5f, 0f),
                new Vector3(27.5f, 11.5f, 0f),
                new Vector3(30.5f, 13.5f, 0f),

                // Ruta alternativa alta (2)
                new Vector3(35.5f, 14.5f, 0f),
                new Vector3(44.5f, 16.5f, 0f),
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var gp = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
                gp.name = $"GrapplePoint_{i + 1}";
                gp.transform.position = positions[i];
            }
        }

        private static void BuildStalactites()
        {
            var old = GameObject.Find("Stalactites_Container");
            if (old != null) Object.DestroyImmediate(old);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(STALACTITE_PREFAB_PATH);
            if (prefab == null) return;

            var container = new GameObject("Stalactites_Container");
            Vector3[] positions =
            {
                new Vector3(38.5f, 16.8f, 0f),
                new Vector3(47.5f, 16.8f, 0f),
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var st = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
                st.name = $"Stalactite_{i + 1}";
                st.transform.position = positions[i];
            }
        }

        private static void RebuildCoins()
        {
            var old = GameObject.Find("Coins_Container");
            if (old != null) Object.DestroyImmediate(old);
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
            var old = GameObject.Find("Checkpoints_Container");
            if (old != null) Object.DestroyImmediate(old);
            foreach (var cp in Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(cp.gameObject);
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CHECKPOINT_PREFAB_PATH);
            if (prefab == null) return;

            var container = new GameObject("Checkpoints_Container");
            Vector3[] positions =
            {
                new Vector3(15.0f, -1.05f, 0f), // CP1: tras B
                new Vector3(31.0f, 10.95f, 0f), // CP2: tras C
                new Vector3(84.0f,  8.95f, 0f), // CP3: tras E
                new Vector3(89.5f,  9.95f, 0f), // CP4: ~85%
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var cp = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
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
            c1.name = "Cartel_Hidrodash";
            c1.transform.position = new Vector3(-1.5f, -2.0f, 0f);
            c1.GetComponent<SignPost>()?.ConfigureInEditor(c1.GetComponentInChildren<TMPro.TextMeshProUGUI>(true), "F = Hidrodash");

            var c2 = (GameObject)PrefabUtility.InstantiatePrefab(cartelPrefab);
            c2.name = "Cartel_DobleHidrodash";
            c2.transform.position = new Vector3(55.5f, 8.0f, 0f);
            c2.GetComponent<SignPost>()?.ConfigureInEditor(c2.GetComponentInChildren<TMPro.TextMeshProUGUI>(true), "F x2\nHidrodash");
        }

        private static void SetupGoal()
        {
            var goal = Object.FindAnyObjectByType<LevelGoal>(FindObjectsInactive.Include);
            var level4Data = AssetDatabase.LoadAssetAtPath<LevelData>(LEVEL_DATA_PATH);
            if (goal != null)
            {
                goal.transform.position = new Vector3(94.5f, 10.45f, 0f);
                if (level4Data != null) goal.Configure(level4Data);
                EditorUtility.SetDirty(goal.gameObject);
            }
        }

        private static void SetupCameraAndBounds()
        {
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.backgroundColor = new Color(0.16f, 0.12f, 0.24f, 1f); // Atardecer oscuro
                EditorUtility.SetDirty(mainCam);
            }

            var confinerObj = GameObject.Find("CameraConfiner_Level1") ?? GameObject.Find("CameraConfiner");
            if (confinerObj != null)
            {
                confinerObj.name = "CameraConfiner_Level4";
                var poly = confinerObj.GetComponent<PolygonCollider2D>();
                if (poly != null)
                {
                    poly.points = new[]
                    {
                        new Vector2(-18f, -6f),
                        new Vector2(100f, -6f),
                        new Vector2(100f, 22f),
                        new Vector2(-18f, 22f),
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
                killZone.transform.position = new Vector3(40f, -10f, 0f);
                var box = killZone.GetComponent<BoxCollider2D>();
                if (box != null) box.size = new Vector2(180f, 4f);
                EditorUtility.SetDirty(killZone);
            }

            var bg = GameObject.Find("Background_Mountains");
            if (bg != null)
            {
                bg.transform.position = new Vector3(7.0f, 0.5f, 5f);
                bg.transform.localScale = new Vector3(1.55f, 1.55f, 1f);
                var sr = bg.GetComponent<SpriteRenderer>();
                if (sr != null) sr.color = new Color(0.72f, 0.56f, 0.78f, 1f); // Tinte atardecer más oscuro
                var parallax = bg.GetComponent<ParallaxBackground>() ?? bg.AddComponent<ParallaxBackground>();
                parallax.Configure(0.70f, 0.85f, mainCam != null ? mainCam.transform : null);
                EditorUtility.SetDirty(bg);
            }
        }
    }
}
