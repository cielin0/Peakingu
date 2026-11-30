using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.Cinemachine;

namespace Peakingu.EditorTools
{
    public static class CuevaSceneBuilder
    {
        private const string SCENE_PATH = "Assets/Scenes/Cueva.unity";
        private const string LEVEL_DATA_PATH = "Assets/Resources/Levels/Level_3.asset";
        private const string ICE_MAT_PATH = "Assets/Physics/Ice_Material2D.physicsMaterial2D";
        private const string ICE_TILE_PATH = "Assets/Tilemaps/IceTile.asset";
        private const string COIN_PREFAB_PATH = "Assets/Prefabs/Coin.prefab";
        private const string COIN_SECRET_PREFAB_PATH = "Assets/Prefabs/Coin_Secret.prefab";
        private const string CHECKPOINT_PREFAB_PATH = "Assets/Prefabs/Checkpoint.prefab";
        private const string GRAPPLE_PREFAB_PATH = "Assets/Prefabs/GrapplePoint.prefab";
        private const string STALACTITE_PREFAB_PATH = "Assets/Prefabs/Stalactite.prefab";
        private const string MERCHANT_PREFAB_PATH = "Assets/Prefabs/Merchant.prefab";
        private const string CARTEL_PREFAB_PATH = "Assets/Prefabs/Cartel.prefab";
        private const string GOAL_PREFAB_PATH = "Assets/Prefabs/LevelGoal.prefab";
        private const string DANGER_SPRITE_PATH = "Assets/Sprites/Danger_Indicator.png";

        // 45 monedas normales en la ruta principal
        private static readonly Vector3[] NORMAL_COINS =
        {
            // A) Inicio (4)
            new Vector3(-9.0f, -1.2f, 0f),
            new Vector3(-7.5f, -1.2f, 0f),
            new Vector3(-4.0f, -1.2f, 0f),
            new Vector3(-2.5f, -1.2f, 0f),

            // B) Corredor con estalactitas (10)
            new Vector3( 2.5f, -1.2f, 0f),
            new Vector3( 4.5f, -1.2f, 0f),
            new Vector3( 6.5f, -1.2f, 0f),
            new Vector3( 8.5f, -1.2f, 0f),
            new Vector3(10.5f, -1.2f, 0f),
            new Vector3(12.5f, -1.2f, 0f),
            new Vector3(14.5f, -1.2f, 0f),
            new Vector3(16.5f, -1.2f, 0f),
            new Vector3(18.5f, -1.2f, 0f),
            new Vector3(20.5f, -1.2f, 0f),

            // C) Dash obligatorio bajo estalactitas x=25..32 (8)
            new Vector3(24.0f, -0.5f, 0f),
            new Vector3(25.8f,  0.2f, 0f),
            new Vector3(27.6f,  0.6f, 0f),
            new Vector3(29.4f,  0.6f, 0f),
            new Vector3(31.2f,  0.2f, 0f),
            new Vector3(33.0f, -0.5f, 0f),
            new Vector3(34.5f, -1.2f, 0f),
            new Vector3(38.5f, -1.2f, 0f),

            // D) Abismo de Gancho obligatorio x=44..56 (11)
            new Vector3(40.5f,  1.0f, 0f),
            new Vector3(42.5f,  1.0f, 0f),
            new Vector3(44.5f,  2.4f, 0f),
            new Vector3(46.5f,  2.8f, 0f),
            new Vector3(48.0f,  2.6f, 0f),
            new Vector3(49.5f,  2.8f, 0f),
            new Vector3(51.0f,  2.6f, 0f),
            new Vector3(52.5f,  2.8f, 0f),
            new Vector3(54.0f,  2.6f, 0f),
            new Vector3(55.5f,  2.4f, 0f),
            new Vector3(57.5f,  1.0f, 0f),

            // E) Subida/bajada final hasta la meta (12)
            new Vector3(61.5f,  1.0f, 0f),
            new Vector3(64.5f,  2.8f, 0f),
            new Vector3(66.0f,  2.8f, 0f),
            new Vector3(67.5f,  2.8f, 0f),
            new Vector3(69.5f,  3.6f, 0f),
            new Vector3(71.5f,  3.8f, 0f),
            new Vector3(73.0f,  3.8f, 0f),
            new Vector3(74.5f,  3.8f, 0f),
            new Vector3(76.5f,  2.8f, 0f),
            new Vector3(78.5f,  0.2f, 0f),
            new Vector3(80.0f, -0.2f, 0f),
            new Vector3(81.5f, -0.2f, 0f),
        };

        // 4 monedas secretas (valor 5 c/u = 20) en el túnel superior opcional
        private static readonly Vector3[] SECRET_COINS =
        {
            new Vector3( 7.5f, 6.2f, 0f),
            new Vector3(10.5f, 6.5f, 0f),
            new Vector3(14.5f, 6.2f, 0f),
            new Vector3(17.0f, 6.2f, 0f),
        };

        [MenuItem("Tools/Peakingu/Construir Escena Cueva Mejorada")]
        public static void BuildCueva()
        {
            try
            {
                if (!File.Exists(SCENE_PATH))
                {
                    Debug.LogError($"[CuevaSceneBuilder] No existe {SCENE_PATH}");
                    return;
                }

                var scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);
                int[] allLayerIds = GetAllSortingLayerIds();

                // 1. Luz global oscura
                var globalLight = Object.FindAnyObjectByType<Light2D>();
                if (globalLight != null && globalLight.lightType == Light2D.LightType.Global)
                {
                    globalLight.color = new Color(0.06f, 0.09f, 0.18f, 1f);
                    globalLight.intensity = 0.22f;
                    globalLight.targetSortingLayers = allLayerIds;
                }

                // 2. Pingu en spawn
                var player = GameObject.FindWithTag("Player");
                if (player != null)
                {
                    player.transform.position = new Vector3(-11.0f, -1.0f, 0f);
                    EditorUtility.SetDirty(player);
                }

                // 3. Tilemap de hielo (~101u: x=-15..86)
                BuildCaveTilemap();

                // 4. Mercader con Light2D al inicio
                SetupMerchant(allLayerIds);

                // 5. Estalactitas (B, C, E y ruta alternativa)
                BuildStalactites();

                // 6. GrapplePoints (D, E y ruta alternativa)
                BuildGrapplePoints();

                // 7. Monedas normales (45) y secretas (4) con luz para oscuridad
                BuildCoins(allLayerIds);

                // 8. Checkpoints (3) con luz propia
                BuildCheckpoints(allLayerIds);

                // 9. Carteles e indicadores de peligro
                BuildSignsAndIndicators();

                // 10. LevelGoal (Cueva -> Nivel4)
                SetupGoal();

                // 11. CameraConfiner y KillZone
                SetupCameraAndKillZone();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();

                Debug.Log("[CuevaSceneBuilder] SUCCESS: Cueva mejorada (~101u, Mercader con luz, 45 monedas + 4 secretas, 3 checkpoints iluminados, 11 estalactitas, 9 GrapplePoints).");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[CuevaSceneBuilder] Error: {ex}");
            }
        }

        private static int[] GetAllSortingLayerIds()
        {
            var sLayers = SortingLayer.layers;
            int[] ids = new int[sLayers.Length];
            for (int i = 0; i < sLayers.Length; i++) ids[i] = sLayers[i].id;
            return ids;
        }

        private static void BuildCaveTilemap()
        {
            var iceMat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(ICE_MAT_PATH);
            var iceTile = AssetDatabase.LoadAssetAtPath<Tile>(ICE_TILE_PATH);

            var tmObj = GameObject.Find("Grid/Tilemap_IceGround") ?? GameObject.Find("Tilemap_IceGround");
            if (tmObj == null || iceTile == null) return;

            var tilemap = tmObj.GetComponent<Tilemap>();
            tilemap.ClearAllTiles();

            // Suelo A-C antes del hueco de Dash: x=-15..24 (y=-3,-4 -> sup -2.0)
            for (int x = -15; x <= 24; x++)
            {
                tilemap.SetTile(new Vector3Int(x, -3, 0), iceTile);
                tilemap.SetTile(new Vector3Int(x, -4, 0), iceTile);
            }

            // Hueco Dash obligatorio C: x=25..32 (8u)

            // Suelo tras hueco C: x=33..39 (sup -2.0)
            for (int x = 33; x <= 39; x++)
            {
                tilemap.SetTile(new Vector3Int(x, -3, 0), iceTile);
                tilemap.SetTile(new Vector3Int(x, -4, 0), iceTile);
            }

            // Despegue D (Gancho obligatorio): x=40..43 (y=-1,-2 -> sup 0.0)
            for (int x = 40; x <= 43; x++)
            {
                tilemap.SetTile(new Vector3Int(x, -1, 0), iceTile);
                tilemap.SetTile(new Vector3Int(x, -2, 0), iceTile);
            }

            // Abismo Gancho obligatorio D: x=44..56 (13u)

            // Aterrizaje D: x=57..62 (y=-1,-2 -> sup 0.0)
            for (int x = 57; x <= 62; x++)
            {
                tilemap.SetTile(new Vector3Int(x, -1, 0), iceTile);
                tilemap.SetTile(new Vector3Int(x, -2, 0), iceTile);
            }

            // E) Subida/bajada final
            for (int x = 64; x <= 68; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 1, 0), iceTile); // sup 2.0
                tilemap.SetTile(new Vector3Int(x, 0, 0), iceTile);
            }
            for (int x = 71; x <= 75; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 2, 0), iceTile); // sup 3.0
                tilemap.SetTile(new Vector3Int(x, 1, 0), iceTile);
            }
            for (int x = 78; x <= 86; x++)
            {
                tilemap.SetTile(new Vector3Int(x, -2, 0), iceTile); // sup -1.0 (Meta)
                tilemap.SetTile(new Vector3Int(x, -3, 0), iceTile);
            }

            // Ruta alternativa superior (sobre B, gancho + doble salto)
            for (int x = 6; x <= 10; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 4, 0), iceTile); // sup 5.0
                tilemap.SetTile(new Vector3Int(x, 3, 0), iceTile);
            }
            for (int x = 14; x <= 18; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 4, 0), iceTile); // sup 5.0
                tilemap.SetTile(new Vector3Int(x, 3, 0), iceTile);
            }

            // Techo de la cueva (-15..86, y=8,9)
            for (int x = -15; x <= 86; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 8, 0), iceTile);
                tilemap.SetTile(new Vector3Int(x, 9, 0), iceTile);
            }

            tilemap.RefreshAllTiles();
            var tmCol = tmObj.GetComponent<TilemapCollider2D>();
            if (tmCol != null)
            {
                if (iceMat != null) tmCol.sharedMaterial = iceMat;
                tmCol.ProcessTilemapChanges();
            }
            var comp = tmObj.GetComponent<CompositeCollider2D>();
            if (comp != null)
            {
                if (iceMat != null) comp.sharedMaterial = iceMat;
                comp.GenerateGeometry();
            }
            EditorUtility.SetDirty(tmObj);
        }

        private static void SetupMerchant(int[] allLayerIds)
        {
            foreach (var old in Object.FindObjectsByType<MerchantNPC>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(old.gameObject);
            }

            var merchantPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MERCHANT_PREFAB_PATH);
            if (merchantPrefab == null) return;

            var m = (GameObject)PrefabUtility.InstantiatePrefab(merchantPrefab);
            m.name = "Merchant_NPC";
            m.transform.position = new Vector3(-6.0f, -2.0f, 0f);

            var lightObj = new GameObject("Merchant_Light2D");
            lightObj.transform.SetParent(m.transform, false);
            lightObj.transform.localPosition = new Vector3(0f, 1.0f, 0f);
            var l = lightObj.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.color = new Color(0.55f, 0.92f, 1f, 1f);
            l.intensity = 1.15f;
            l.pointLightInnerRadius = 0.8f;
            l.pointLightOuterRadius = 3.8f;
            l.targetSortingLayers = allLayerIds;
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
                // B) Corredor con 4 estalactitas
                new Vector3( 4.5f, 7.85f, 0f),
                new Vector3( 9.0f, 7.85f, 0f),
                new Vector3(13.5f, 7.85f, 0f),
                new Vector3(18.0f, 7.85f, 0f),

                // C) Zona Dash
                new Vector3(23.0f, 7.85f, 0f),
                new Vector3(34.0f, 7.85f, 0f),

                // E) Subida/bajada final
                new Vector3(66.0f, 7.85f, 0f),
                new Vector3(73.5f, 7.85f, 0f),
                new Vector3(80.5f, 7.85f, 0f),

                // Ruta alternativa superior
                new Vector3( 8.0f, 7.85f, 0f),
                new Vector3(16.0f, 7.85f, 0f),
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var st = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
                st.name = $"Stalactite_{i + 1}";
                st.transform.position = positions[i];
            }
        }

        private static void BuildGrapplePoints()
        {
            var old = GameObject.Find("GrapplePoints_Container");
            if (old != null) Object.DestroyImmediate(old);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(GRAPPLE_PREFAB_PATH);
            if (prefab == null) return;

            var container = new GameObject("GrapplePoints_Container");
            Vector3[] positions =
            {
                // Ruta alternativa superior (2)
                new Vector3( 3.5f, 6.0f, 0f),
                new Vector3(12.0f, 6.2f, 0f),

                // D) Abismo obligatorio de 13u con 5 puntos encadenados
                new Vector3(45.0f, 5.5f, 0f),
                new Vector3(48.0f, 6.0f, 0f),
                new Vector3(51.0f, 5.5f, 0f),
                new Vector3(54.0f, 6.0f, 0f),
                new Vector3(57.0f, 5.5f, 0f),

                // E) Subida/bajada final (2)
                new Vector3(70.0f, 6.2f, 0f),
                new Vector3(77.0f, 5.8f, 0f),
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var gp = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
                gp.name = $"GrapplePoint_{i + 1}";
                gp.transform.position = positions[i];
            }
        }

        private static void BuildCoins(int[] allLayerIds)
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
                    c.name = $"Coin_Cave_{i + 1}";
                    c.transform.position = NORMAL_COINS[i];

                    // Pequeña luz para visibilidad constante en la oscuridad
                    var glow = new GameObject("Coin_Glow");
                    glow.transform.SetParent(c.transform, false);
                    var l = glow.AddComponent<Light2D>();
                    l.lightType = Light2D.LightType.Point;
                    l.color = new Color(1f, 0.9f, 0.45f, 1f);
                    l.intensity = 0.55f;
                    l.pointLightInnerRadius = 0.1f;
                    l.pointLightOuterRadius = 0.95f;
                    l.targetSortingLayers = allLayerIds;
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

        private static void BuildCheckpoints(int[] allLayerIds)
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
                new Vector3(-1.0f, -1.05f, 0f), // CP1: antes de B
                new Vector3(36.5f, -1.05f, 0f), // CP2: después de C
                new Vector3(59.5f,  0.95f, 0f), // CP3: después de D
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var cp = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
                cp.name = $"Checkpoint_{i + 1}";
                cp.transform.position = positions[i];

                var lightObj = new GameObject("Checkpoint_Light2D");
                lightObj.transform.SetParent(cp.transform, false);
                var l = lightObj.AddComponent<Light2D>();
                l.lightType = Light2D.LightType.Point;
                l.color = new Color(0.45f, 1f, 0.75f, 1f);
                l.intensity = 0.95f;
                l.pointLightInnerRadius = 0.4f;
                l.pointLightOuterRadius = 2.6f;
                l.targetSortingLayers = allLayerIds;
            }
        }

        private static void BuildSignsAndIndicators()
        {
            foreach (var s in Object.FindObjectsByType<SignPost>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(s.gameObject);
            }

            var oldInd = GameObject.Find("Indicators_Container");
            if (oldInd != null) Object.DestroyImmediate(oldInd);

            var cartelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CARTEL_PREFAB_PATH);
            if (cartelPrefab != null)
            {
                var c1 = (GameObject)PrefabUtility.InstantiatePrefab(cartelPrefab);
                c1.name = "Cartel_DashCueva";
                c1.transform.position = new Vector3(22.0f, -2.0f, 0f);
                c1.GetComponent<SignPost>()?.ConfigureInEditor(c1.GetComponentInChildren<TMPro.TextMeshProUGUI>(true), "F = Dash\n¡Estalactitas!");

                var c2 = (GameObject)PrefabUtility.InstantiatePrefab(cartelPrefab);
                c2.name = "Cartel_Gancho";
                c2.transform.position = new Vector3(41.5f, 0.0f, 0f);
                c2.GetComponent<SignPost>()?.ConfigureInEditor(c2.GetComponentInChildren<TMPro.TextMeshProUGUI>(true), "R = Gancho");
            }

            var dangerSprite = AssetDatabase.LoadAssetAtPath<Sprite>(DANGER_SPRITE_PATH);
            if (false && dangerSprite != null) // alertas fijas desactivadas (sin propósito)
            {
                var container = new GameObject("Indicators_Container");
                Vector3[] indPos =
                {
                    new Vector3(24.5f, -1.3f, 0f),
                    new Vector3(33.2f, -1.3f, 0f),
                };
                for (int i = 0; i < indPos.Length; i++)
                {
                    var obj = new GameObject($"Danger_Indicator_{i + 1}");
                    obj.transform.SetParent(container.transform, false);
                    obj.transform.position = indPos[i];
                    var sr = obj.AddComponent<SpriteRenderer>();
                    sr.sprite = dangerSprite;
                    sr.sortingLayerName = "Foreground";
                    sr.sortingOrder = 5;
                }
            }
        }

        private static void SetupGoal()
        {
            var goal = Object.FindAnyObjectByType<LevelGoal>(FindObjectsInactive.Include);
            var level3Data = AssetDatabase.LoadAssetAtPath<LevelData>(LEVEL_DATA_PATH);
            if (goal != null)
            {
                goal.transform.position = new Vector3(83.5f, 0.45f, 0f);
                if (level3Data != null) goal.Configure(level3Data);
                EditorUtility.SetDirty(goal.gameObject);
            }
        }

        private static void SetupCameraAndKillZone()
        {
            var confinerObj = GameObject.Find("CameraConfiner_Cave") ?? GameObject.Find("CameraConfiner");
            if (confinerObj != null)
            {
                var poly = confinerObj.GetComponent<PolygonCollider2D>();
                if (poly != null)
                {
                    poly.points = new[]
                    {
                        new Vector2(-18f, -6f),
                        new Vector2( 90f, -6f),
                        new Vector2( 90f, 12f),
                        new Vector2(-18f, 12f),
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
                killZone.transform.position = new Vector3(35f, -9f, 0f);
                var box = killZone.GetComponent<BoxCollider2D>();
                if (box != null) box.size = new Vector2(180f, 4f);
                EditorUtility.SetDirty(killZone);
            }
        }
    }
}
