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

        public static readonly ChallengeSpec[] MandatoryChallenges =
        {
            new ChallengeSpec
            {
                name = "Acto 1 (Enseñar): Hueco Hidrodash 19.0u",
                type = ChallengeType.HuecoHorizontal,
                xStart = 1f,
                xEnd = 20f,
                size = 19.0f,
                requiredMechanic = "Hidrodash (2 dashes en 1 salto)",
                theoreticalMaxReach = 22.0f
            },
            new ChallengeSpec
            {
                name = "Acto 2 (Practicar): Subida Doble Salto 7.0u",
                type = ChallengeType.EscalonVertical,
                xStart = 28f,
                xEnd = 33f,
                size = 7.0f,
                requiredMechanic = "Jet-Boots (doble salto)",
                theoreticalMaxReach = 9.44f
            },
            new ChallengeSpec
            {
                name = "Acto 2 (Practicar): Abismo Gancho 22.0u",
                type = ChallengeType.SeccionGanchoHorizontal,
                xStart = 39f,
                xEnd = 61f,
                size = 22.0f,
                requiredMechanic = "Mano con Gancho (3 anclajes)",
                theoreticalMaxReach = 25.0f
            },
            new ChallengeSpec
            {
                name = "Acto 2 (Practicar): Hueco Hidrodash 19.0u",
                type = ChallengeType.HuecoHorizontal,
                xStart = 75f,
                xEnd = 94f,
                size = 19.0f,
                requiredMechanic = "Hidrodash (2 dashes)",
                theoreticalMaxReach = 22.0f
            },
            new ChallengeSpec
            {
                name = "Acto 3 (Examen): Gancho 22.0u",
                type = ChallengeType.SeccionGanchoHorizontal,
                xStart = 104f,
                xEnd = 126f,
                size = 22.0f,
                requiredMechanic = "Mano con Gancho + Doble Salto",
                theoreticalMaxReach = 25.0f
            },
            new ChallengeSpec
            {
                name = "Acto 3 (Examen): Doble Hidrodash 19.0u a hielo estrecho",
                type = ChallengeType.HuecoHorizontal,
                xStart = 130f,
                xEnd = 149f,
                size = 19.0f,
                requiredMechanic = "Hidrodash",
                theoreticalMaxReach = 22.0f
            }
        };

        private static readonly string[] SUELO_NAMES =
        {
            "suelo_esq_sup_izq", "suelo_borde_sup", "suelo_esq_sup_der",
            "suelo_borde_izq",   "suelo_relleno",   "suelo_borde_der",
            "suelo_esq_inf_izq", "suelo_borde_inf", "suelo_esq_inf_der"
        };

        // 50 monedas normales en la ruta principal
        private static readonly Vector3[] NORMAL_COINS =
        {
            // Acto 1: Inicio + Hueco Hidrodash 19u (10)
            new Vector3(-9.0f, -1.2f, 0f),
            new Vector3(-3.0f, -1.2f, 0f),
            new Vector3( 3.0f,  0.5f, 0f),
            new Vector3( 6.0f,  1.8f, 0f),
            new Vector3( 9.0f,  2.4f, 0f),
            new Vector3(12.0f,  2.4f, 0f),
            new Vector3(15.0f,  1.8f, 0f),
            new Vector3(18.0f,  0.5f, 0f),
            new Vector3(21.0f, -1.2f, 0f),
            new Vector3(25.0f, -1.2f, 0f),

            // Acto 2: Subida + Gancho 22u + Hielo + Hidrodash 19u (23)
            new Vector3(29.5f,  4.8f, 0f),
            new Vector3(31.5f,  4.8f, 0f),
            new Vector3(34.5f, 11.8f, 0f),
            new Vector3(37.5f, 11.8f, 0f),
            new Vector3(41.5f, 13.5f, 0f),
            new Vector3(44.5f, 14.2f, 0f),
            new Vector3(47.5f, 14.0f, 0f),
            new Vector3(50.5f, 14.5f, 0f),
            new Vector3(53.5f, 14.0f, 0f),
            new Vector3(56.5f, 14.2f, 0f),
            new Vector3(59.0f, 13.5f, 0f),
            new Vector3(64.5f, 11.8f, 0f),
            new Vector3(67.0f, 11.8f, 0f),
            new Vector3(69.5f, 11.8f, 0f),
            new Vector3(72.5f, 11.8f, 0f),
            new Vector3(77.5f, 13.2f, 0f),
            new Vector3(81.0f, 14.2f, 0f),
            new Vector3(84.5f, 14.6f, 0f),
            new Vector3(88.0f, 14.2f, 0f),
            new Vector3(91.5f, 13.2f, 0f),
            new Vector3(95.0f, 11.8f, 0f),
            new Vector3(97.0f, 11.8f, 0f),
            new Vector3(99.5f, 15.0f, 0f),

            // Acto 3: Examen (Saliente 7u -> Gancho 22u -> Hidrodash 19u -> Hielo estrecho) (17)
            new Vector3(101.5f, 18.8f, 0f),
            new Vector3(103.0f, 18.8f, 0f),
            new Vector3(106.5f, 20.5f, 0f),
            new Vector3(109.5f, 21.2f, 0f),
            new Vector3(112.5f, 21.0f, 0f),
            new Vector3(115.5f, 21.5f, 0f),
            new Vector3(118.5f, 21.0f, 0f),
            new Vector3(121.5f, 21.2f, 0f),
            new Vector3(124.0f, 20.5f, 0f),
            new Vector3(127.5f, 18.8f, 0f),
            new Vector3(132.5f, 20.0f, 0f),
            new Vector3(136.0f, 21.0f, 0f),
            new Vector3(139.5f, 21.4f, 0f),
            new Vector3(143.0f, 21.0f, 0f),
            new Vector3(146.5f, 20.0f, 0f),
            new Vector3(150.0f, 18.8f, 0f),
            new Vector3(153.0f, 18.8f, 0f),
        };

        // 4 monedas secretas (20 valor total) en ruta superior sobre hielo x=62..74
        private static readonly Vector3[] SECRET_COINS =
        {
            new Vector3(64.0f, 17.5f, 0f),
            new Vector3(67.5f, 18.5f, 0f),
            new Vector3(70.5f, 18.5f, 0f),
            new Vector3(73.5f, 17.5f, 0f),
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
                BuildGrapplePoints();
                BuildStalactitesAndIcicles();
                RebuildCoins();
                RebuildCheckpoints();
                BuildSigns();
                SetupGoal();
                SetupCameraAndBounds();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();

                Debug.Log("[Nivel4SceneBuilder] SUCCESS: Nivel 4 (3 actos, Hidrodash protagonista, 50 monedas + 4 secretas, 5 checkpoints, 6 estalactitas).");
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
                // Acto 1: Inicio x=-15..0 (sup -2.0) -> Hueco Hidrodash 19u (x=1..19) -> Aterrizaje x=20..27
                Build2RowPlatform(tmGround, sueloTiles, -15, 0, -3);
                Build2RowPlatform(tmGround, sueloTiles, 20, 27, -3);

                // Acto 2: Subida Doble Salto (6u + 7u) -> Abismo Gancho 22u (x=39..60) -> Hielo -> Hidrodash 19u (x=75..93)
                Build2RowPlatform(tmGround, sueloTiles, 28, 32,  3); // sup 4.0 (+6u)
                Build2RowPlatform(tmGround, sueloTiles, 33, 38, 10); // sup 11.0 (+7u)
                Build2RowPlatform(tmGround, sueloTiles, 61, 64, 10); // sup 11.0 (aterrizaje gancho)
                Build2RowPlatform(tmGround, sueloTiles, 71, 74, 10); // sup 11.0 (despegue firme Hidrodash)
                Build2RowPlatform(tmGround, sueloTiles, 94, 99, 10); // sup 11.0 (aterrizaje Hidrodash)

                // Acto 3 (Examen): Saliente +7u (sup 18.0) -> Gancho 22u (x=104..125) -> Hidrodash 19u (x=130..148) -> Hielo estrecho (3u) -> Meta
                Build2RowPlatform(tmGround, sueloTiles, 100, 103, 17); // sup 18.0
                Build2RowPlatform(tmGround, sueloTiles, 126, 129, 17); // sup 18.0
                Build2RowPlatform(tmGround, sueloTiles, 152, 157, 17); // sup 18.0 (Meta)

                // Ruta alternativa superior (sobre hielo x=62..74, si cae vuelve a ruta principal)
                Build2RowPlatform(tmGround, sueloTiles, 63, 65, 15); // sup 16.0
                Build2RowPlatform(tmGround, sueloTiles, 72, 74, 15); // sup 16.0

                // Soportes superiores para estalactitas
                Build2RowPlatform(tmGround, sueloTiles, 65, 70, 22);
                Build2RowPlatform(tmGround, sueloTiles, 111, 118, 25);
            }

            if (tmIce != null && iceTile != null)
            {
                BuildIcePlatform(tmIce, iceTile, 65, 70, 10);   // Acto 2: hielo bajo estalactitas (6u)
                BuildIcePlatform(tmIce, iceTile, 149, 151, 17); // Acto 3: hielo estrecho 3u >= 3u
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
                // Acto 2: Abismo Gancho 22u (3 anclajes a 6u <= 8u)
                new Vector3(44.5f, 16.5f, 0f),
                new Vector3(50.5f, 17.0f, 0f),
                new Vector3(56.5f, 16.5f, 0f),

                // Ruta alternativa superior (1)
                new Vector3(68.5f, 19.8f, 0f),

                // Acto 3: Examen Gancho 22u (3 anclajes a 6u <= 8u)
                new Vector3(109.5f, 23.5f, 0f),
                new Vector3(115.5f, 24.0f, 0f),
                new Vector3(121.5f, 23.5f, 0f),
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var gp = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
                gp.name = $"GrapplePoint_{i + 1}";
                gp.transform.position = positions[i];
            }
        }

        private static void BuildStalactitesAndIcicles()
        {
            var old = GameObject.Find("Stalactites_Container");
            if (old != null) Object.DestroyImmediate(old);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(STALACTITE_PREFAB_PATH);
            if (prefab != null)
            {
                var container = new GameObject("Stalactites_Container");
                Vector3[] positions =
                {
                    new Vector3( 66.0f, 21.85f, 0f),
                    new Vector3( 69.0f, 21.85f, 0f),
                    new Vector3(112.0f, 24.85f, 0f),
                    new Vector3(114.5f, 24.85f, 0f),
                    new Vector3(116.5f, 24.85f, 0f),
                    new Vector3(118.0f, 24.85f, 0f),
                };

                for (int i = 0; i < positions.Length; i++)
                {
                    var st = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
                    st.name = $"Stalactite_{i + 1}";
                    st.transform.position = positions[i];
                }
            }

            var oldIcicles = GameObject.Find("Icicles_Decor_Container");
            if (oldIcicles != null) Object.DestroyImmediate(oldIcicles);
            var icContainer = new GameObject("Icicles_Decor_Container");
            string[] icNames = { "carambano_01", "carambano_02", "carambano_03", "carambano_04" };
            for (int i = 0; i < 4; i++)
            {
                var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprites/Clean/Decor/{icNames[i]}.png");
                if (sp == null) continue;
                var obj = new GameObject($"Carambano_{i + 1}");
                obj.transform.SetParent(icContainer.transform, false);
                obj.transform.position = new Vector3(65.5f + i * 1.5f, 22.0f, 0f);
                var sr = obj.AddComponent<SpriteRenderer>();
                sr.sprite = sp;
                sr.sortingLayerName = "Environment";
                sr.sortingOrder = 1;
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
                new Vector3(23.0f, -1.05f, 0f), // CP1: tras Acto 1
                new Vector3(36.0f, 11.95f, 0f), // CP2: tras Subida Doble Salto (18.4u de CP1)
                new Vector3(62.5f, 11.95f, 0f), // CP3: tras Gancho 22u (26.5u <= 28u)
                new Vector3(73.0f, 11.95f, 0f), // CP4: tras Hielo y antes de Hidrodash 19u (10.5u de CP3)
                new Vector3(96.5f, 11.95f, 0f), // CP5: tras Hidrodash 19u y antes de Examen (23.5u <= 25u)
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
            c1.GetComponent<SignPost>()?.ConfigureInEditor(c1.GetComponentInChildren<TMPro.TextMeshProUGUI>(true), "L dos veces\nseguidas en el aire");
        }

        private static void SetupGoal()
        {
            var goal = Object.FindAnyObjectByType<LevelGoal>(FindObjectsInactive.Include);
            var level4Data = AssetDatabase.LoadAssetAtPath<LevelData>(LEVEL_DATA_PATH);
            if (goal != null)
            {
                goal.transform.position = new Vector3(155.5f, 19.45f, 0f);
                if (level4Data != null) goal.Configure(level4Data);
                EditorUtility.SetDirty(goal.gameObject);
            }
        }

        private static void SetupCameraAndBounds()
        {
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.backgroundColor = new Color(0.16f, 0.12f, 0.24f, 1f);
                EditorUtility.SetDirty(mainCam);
            }

            var confinerObj = GameObject.Find("CameraConfiner_Level4") ?? GameObject.Find("CameraConfiner_Level1") ?? GameObject.Find("CameraConfiner");
            if (confinerObj != null)
            {
                confinerObj.name = "CameraConfiner_Level4";
                var poly = confinerObj.GetComponent<PolygonCollider2D>();
                if (poly != null)
                {
                    poly.points = new[]
                    {
                        new Vector2(-18f, -6f),
                        new Vector2(162f, -6f),
                        new Vector2(162f, 30f),
                        new Vector2(-18f, 30f),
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
                killZone.transform.position = new Vector3(72f, -10f, 0f);
                var box = killZone.GetComponent<BoxCollider2D>();
                if (box != null) box.size = new Vector2(220f, 4f);
                EditorUtility.SetDirty(killZone);
            }

            var bg = GameObject.Find("Background_Mountains");
            if (bg != null)
            {
                bg.transform.position = new Vector3(10.0f, 0.5f, 5f);
                bg.transform.localScale = new Vector3(1.65f, 1.65f, 1f);
                var sr = bg.GetComponent<SpriteRenderer>();
                if (sr != null) sr.color = new Color(0.72f, 0.56f, 0.78f, 1f);
                var parallax = bg.GetComponent<ParallaxBackground>() ?? bg.AddComponent<ParallaxBackground>();
                parallax.Configure(0.80f, 0.85f, mainCam != null ? mainCam.transform : null);
                EditorUtility.SetDirty(bg);
            }
        }
    }
}
