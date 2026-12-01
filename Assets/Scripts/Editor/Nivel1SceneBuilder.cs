using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.Cinemachine;

namespace Peakingu.EditorTools
{
    public static class Nivel1SceneBuilder
    {
        private const string SCENE_PATH = "Assets/Scenes/Nivel1.unity";
        private const string LEVEL_DATA_PATH = "Assets/Resources/Levels/Level_1.asset";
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
                name = "Acto 1 (Enseñar): Hueco Dash 7.0u",
                type = ChallengeType.HuecoHorizontal,
                xStart = 4f,
                xEnd = 11f,
                size = 7.0f,
                requiredMechanic = "Salto + Dash normal",
                theoreticalMaxReach = 10.02f
            },
            new ChallengeSpec
            {
                name = "Acto 2 (Practicar): Hueco Dash 8.0u",
                type = ChallengeType.HuecoHorizontal,
                xStart = 17f,
                xEnd = 25f,
                size = 8.0f,
                requiredMechanic = "Salto + Dash normal",
                theoreticalMaxReach = 10.02f
            },
            new ChallengeSpec
            {
                name = "Acto 2 (Practicar): Hueco Dash 8.0u a cornisa +1u",
                type = ChallengeType.HuecoHorizontal,
                xStart = 34f,
                xEnd = 42f,
                size = 8.0f,
                requiredMechanic = "Salto + Dash normal",
                theoreticalMaxReach = 10.02f
            },
            new ChallengeSpec
            {
                name = "Acto 3 (Examen): Secuencia 3 Huecos Dash (8.0u)",
                type = ChallengeType.HuecoHorizontal,
                xStart = 50f,
                xEnd = 89f,
                size = 8.0f,
                requiredMechanic = "Salto + Dash normal",
                theoreticalMaxReach = 10.02f
            }
        };

        private static readonly string[] SUELO_NAMES =
        {
            "suelo_esq_sup_izq", "suelo_borde_sup", "suelo_esq_sup_der",
            "suelo_borde_izq",   "suelo_relleno",   "suelo_borde_der",
            "suelo_esq_inf_izq", "suelo_borde_inf", "suelo_esq_inf_der"
        };

        // 40 monedas normales (valor 1)
        private static readonly Vector3[] NORMAL_COINS =
        {
            // Acto 1: Enseñar (11)
            new Vector3(-8.5f, -1.2f, 0f),
            new Vector3(-6.5f,  0.8f, 0f),
            new Vector3(-5.5f,  0.8f, 0f),
            new Vector3(-4.5f,  0.8f, 0f),
            new Vector3(-2.5f, -1.2f, 0f),
            new Vector3( 1.0f, -1.2f, 0f),
            // Arco sobre Hueco 1 (x=4..10)
            new Vector3( 4.5f, -0.3f, 0f),
            new Vector3( 6.0f,  0.3f, 0f),
            new Vector3( 7.5f,  0.5f, 0f),
            new Vector3( 9.0f,  0.3f, 0f),
            new Vector3(10.5f, -0.3f, 0f),

            // Acto 2: Practicar (15)
            new Vector3(12.5f, -1.2f, 0f),
            new Vector3(15.5f, -1.2f, 0f),
            // Arco sobre Hueco 2 (x=17..24)
            new Vector3(18.0f, -0.2f, 0f),
            new Vector3(20.0f,  0.5f, 0f),
            new Vector3(22.0f,  0.5f, 0f),
            new Vector3(24.0f, -0.2f, 0f),
            // Línea de monedas en plataforma 9u para premiar dash en suelo
            new Vector3(26.0f, -1.2f, 0f),
            new Vector3(27.5f, -1.2f, 0f),
            new Vector3(29.0f, -1.2f, 0f),
            new Vector3(30.5f, -1.2f, 0f),
            new Vector3(32.0f, -1.2f, 0f),
            // Arco sobre Hueco 3 (x=34..41)
            new Vector3(36.0f,  0.2f, 0f),
            new Vector3(37.5f,  0.9f, 0f),
            new Vector3(39.5f,  0.9f, 0f),
            new Vector3(41.5f,  0.2f, 0f),

            // Acto 3: Examen (14)
            new Vector3(46.0f, -0.2f, 0f),
            new Vector3(48.0f, -0.2f, 0f),
            new Vector3(51.5f,  0.8f, 0f),
            new Vector3(53.5f,  1.2f, 0f),
            new Vector3(55.5f,  0.8f, 0f),
            new Vector3(59.0f, -0.2f, 0f),
            new Vector3(63.0f, -0.2f, 0f),
            new Vector3(67.5f,  0.8f, 0f),
            new Vector3(69.5f,  1.2f, 0f),
            new Vector3(71.5f,  0.8f, 0f),
            new Vector3(75.5f, -0.2f, 0f),
            new Vector3(79.5f, -0.2f, 0f),
            new Vector3(84.5f,  0.9f, 0f),
            new Vector3(87.0f,  0.9f, 0f),
        };

        // 2 monedas secretas (valor 5 c/u = 10) en ruta elevada sobre plataforma firme x=25..33
        private static readonly Vector3[] SECRET_COINS =
        {
            new Vector3(30.0f, 3.8f, 0f),
            new Vector3(34.0f, 3.2f, 0f),
        };

        [MenuItem("Tools/Peakingu/Construir Nivel 1 (Tutorial)")]
        public static void BuildNivel1()
        {
            try
            {
                if (!File.Exists(SCENE_PATH))
                {
                    Debug.LogError($"[Nivel1SceneBuilder] No existe {SCENE_PATH}");
                    return;
                }

                var scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);

                var player = GameObject.FindWithTag("Player");
                if (player != null)
                {
                    player.transform.position = new Vector3(-11.0f, -1.0f, 0f);
                    EditorUtility.SetDirty(player);
                }

                BuildTilemaps();
                RebuildCoins();
                RebuildCheckpoints();
                SetupMerchantAndSign();
                SetupGoal();
                SetupCameraAndBounds();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();

                Debug.Log("[Nivel1SceneBuilder] SUCCESS: Nivel 1 (3 actos: Enseñar/Practicar/Examen, 40 monedas + 2 secretas, 3 checkpoints).");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[Nivel1SceneBuilder] Error: {ex}");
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
                // Acto 1 (Enseñar): x=-15..3 (sup -2.0), escalón simple -7..-4 (sup 0.0)
                Build2RowPlatform(tmGround, sueloTiles, -15, 3, -3);
                Build2RowPlatform(tmGround, sueloTiles, -7, -4, -1);

                // Hueco 1 (7.0u): x=4..10

                // Aterrizaje Hueco 1 + despegue Hueco 2: x=11..16 (6u >= 4u, sup -2.0)
                Build2RowPlatform(tmGround, sueloTiles, 11, 16, -3);

                // Hueco 2 (8.0u): x=17..24

                // Plataforma 9u (>=8u cooldown) con línea de monedas: x=25..33 (sup -2.0)
                Build2RowPlatform(tmGround, sueloTiles, 25, 33, -3);

                // Ruta alternativa elevada sobre x=25..33 (si cae, aterriza en suelo x=25..33)
                Build2RowPlatform(tmGround, sueloTiles, 24, 26,  1); // sup 2.0 (acceso por escalón x=21..22? No, salto desde x=25 + plataforma intermedia x=24..26)
                Build2RowPlatform(tmGround, sueloTiles, 22, 23, -1); // sup 0.0 (escalón +2u desde x=25)
                Build2RowPlatform(tmGround, sueloTiles, 33, 35,  1); // sup 2.0 (dash aéreo x=27..32)

                // Hueco 3 (8.0u): x=34..41 -> aterriza +1.0u más alto en x=42..49 (8u)
                Build2RowPlatform(tmGround, sueloTiles, 42, 49, -2); // sup -1.0

                // Acto 3 (Examen): secuencia 3 huecos (8.0u) con plataformas 8u entre ellos
                // Hueco E1: x=50..57 -> Plat E1: x=58..65 (8u)
                Build2RowPlatform(tmGround, sueloTiles, 58, 65, -2); // sup -1.0
                // Hueco E2: x=66..73 -> Plat E2: x=74..81 (8u)
                Build2RowPlatform(tmGround, sueloTiles, 74, 81, -2); // sup -1.0
                // Hueco E3: x=82..89 -> Borde final: x=90..94 (5u)
                Build2RowPlatform(tmGround, sueloTiles, 90, 94, -2); // sup -1.0
            }

            // Hielo en 1-2 tramos opcionales (encima de superficie segura)
            if (tmIce != null && iceTile != null)
            {
                for (int x = 60; x <= 62; x++)
                {
                    tmIce.SetTile(new Vector3Int(x, -2, 0), iceTile);
                }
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
                new Vector3(13.5f, -1.05f, 0f), // CP1: tras Hueco 1
                new Vector3(29.5f, -1.05f, 0f), // CP2: tras Hueco 2 (16u de CP1)
                new Vector3(44.5f, -0.05f, 0f), // CP3: tras Hueco 3 (15u de CP2)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var cp = (GameObject)PrefabUtility.InstantiatePrefab(cpPrefab, container.transform);
                cp.name = $"Checkpoint_{i + 1}";
                cp.transform.position = positions[i];
            }
        }

        private static void SetupMerchantAndSign()
        {
            var merchant = Object.FindAnyObjectByType<MerchantNPC>(FindObjectsInactive.Include);
            if (merchant != null)
            {
                merchant.transform.position = new Vector3(-0.5f, -2.0f, 0f);
                EditorUtility.SetDirty(merchant.gameObject);
            }

            var oldCartel = GameObject.Find("Cartel_Dash");
            if (oldCartel != null) Object.DestroyImmediate(oldCartel);

            var cartelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CARTEL_PREFAB_PATH);
            if (cartelPrefab != null)
            {
                var cartel = (GameObject)PrefabUtility.InstantiatePrefab(cartelPrefab);
                cartel.name = "Cartel_Dash";
                cartel.transform.position = new Vector3(2.2f, -2.0f, 0f);
                var sign = cartel.GetComponent<SignPost>();
                if (sign != null)
                {
                    sign.ConfigureInEditor(cartel.GetComponentInChildren<TMPro.TextMeshProUGUI>(true), "L = Dash");
                }
            }
        }

        private static void SetupGoal()
        {
            var goal = Object.FindAnyObjectByType<LevelGoal>(FindObjectsInactive.Include);
            var level1Data = AssetDatabase.LoadAssetAtPath<LevelData>(LEVEL_DATA_PATH);
            if (goal != null)
            {
                goal.transform.position = new Vector3(92.5f, 0.45f, 0f);
                if (level1Data != null) goal.Configure(level1Data);
                EditorUtility.SetDirty(goal.gameObject);
            }
        }

        private static void SetupCameraAndBounds()
        {
            var confinerObj = GameObject.Find("CameraConfiner_Level1") ?? GameObject.Find("CameraConfiner");
            if (confinerObj != null)
            {
                var poly = confinerObj.GetComponent<PolygonCollider2D>();
                if (poly != null)
                {
                    poly.points = new[]
                    {
                        new Vector2(-18f, -6f),
                        new Vector2( 98f, -6f),
                        new Vector2( 98f, 18f),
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
                killZone.transform.position = new Vector3(40f, -10f, 0f);
                var box = killZone.GetComponent<BoxCollider2D>();
                if (box != null) box.size = new Vector2(160f, 4f);
                EditorUtility.SetDirty(killZone);
            }

            var bg = GameObject.Find("Background_Mountains");
            if (bg != null)
            {
                bg.transform.position = new Vector3(7.0f, 0f, 5f);
                bg.transform.localScale = new Vector3(1.55f, 1.55f, 1f);
                var parallax = bg.GetComponent<ParallaxBackground>() ?? bg.AddComponent<ParallaxBackground>();
                parallax.Configure(0.70f, 0.85f, Camera.main != null ? Camera.main.transform : null);
                EditorUtility.SetDirty(bg);
            }
        }
    }
}
