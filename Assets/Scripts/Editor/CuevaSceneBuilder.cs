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

        public static readonly ChallengeSpec[] MandatoryChallenges =
        {
            new ChallengeSpec
            {
                name = "Acto 1 (Enseñar): Abismo Gancho 20.0u",
                type = ChallengeType.SeccionGanchoHorizontal,
                xStart = 1f,
                xEnd = 21f,
                size = 20.0f,
                requiredMechanic = "Mano con Gancho (2 anclajes)",
                theoreticalMaxReach = 24.0f
            },
            new ChallengeSpec
            {
                name = "Acto 2 (Practicar): Subida Gancho 12.0u",
                type = ChallengeType.SeccionGanchoVertical,
                xStart = 45f,
                xEnd = 53f,
                size = 12.0f,
                requiredMechanic = "Mano con Gancho (3 anclajes)",
                theoreticalMaxReach = 14.0f
            },
            new ChallengeSpec
            {
                name = "Acto 3 (Examen): Abismo Gancho 24.0u + Estalactitas",
                type = ChallengeType.SeccionGanchoHorizontal,
                xStart = 69f,
                xEnd = 93f,
                size = 24.0f,
                requiredMechanic = "Mano con Gancho + Doble Salto + Dash",
                theoreticalMaxReach = 27.0f
            }
        };

        // 45 monedas normales en la ruta principal
        private static readonly Vector3[] NORMAL_COINS =
        {
            // Acto 1: Inicio y Abismo Gancho 20u (12)
            new Vector3(-9.0f, -1.2f, 0f),
            new Vector3(-7.5f, -1.2f, 0f),
            new Vector3(-4.0f, -1.2f, 0f),
            new Vector3( 0.0f, -1.2f, 0f),
            new Vector3( 3.5f,  1.2f, 0f),
            new Vector3( 6.0f,  2.2f, 0f),
            new Vector3( 8.5f,  2.4f, 0f),
            new Vector3(11.0f,  2.4f, 0f),
            new Vector3(13.5f,  3.2f, 0f),
            new Vector3(16.0f,  1.8f, 0f),
            new Vector3(18.5f,  0.8f, 0f),
            new Vector3(21.5f, -1.2f, 0f),

            // Acto 2: Corredor estalactitas, Subida 12u y Tramo hielo (19)
            new Vector3(26.0f, -1.2f, 0f),
            new Vector3(28.5f, -1.2f, 0f),
            new Vector3(31.0f, -1.2f, 0f),
            new Vector3(33.5f, -1.2f, 0f),
            new Vector3(36.0f, -1.2f, 0f),
            new Vector3(38.5f, -1.2f, 0f),
            new Vector3(41.0f, -1.2f, 0f),
            new Vector3(44.5f, -1.2f, 0f),
            new Vector3(46.0f,  1.5f, 0f),
            new Vector3(48.0f,  6.2f, 0f),
            new Vector3(49.5f,  6.2f, 0f),
            new Vector3(51.0f,  8.8f, 0f),
            new Vector3(53.0f, 11.2f, 0f),
            new Vector3(57.5f, 11.2f, 0f),
            new Vector3(60.0f, 11.2f, 0f),
            new Vector3(62.0f, 11.2f, 0f),
            new Vector3(64.0f, 11.2f, 0f),
            new Vector3(65.5f, 11.2f, 0f),
            new Vector3(68.0f, 11.2f, 0f),

            // Acto 3: Examen Abismo Gancho 24u + Salto final (14)
            new Vector3(71.5f, 12.2f, 0f),
            new Vector3(73.5f, 12.8f, 0f),
            new Vector3(75.5f, 12.6f, 0f),
            new Vector3(77.5f, 12.8f, 0f),
            new Vector3(79.5f, 12.6f, 0f),
            new Vector3(81.5f, 12.8f, 0f),
            new Vector3(83.5f, 12.6f, 0f),
            new Vector3(85.5f, 12.8f, 0f),
            new Vector3(87.5f, 12.6f, 0f),
            new Vector3(89.5f, 12.8f, 0f),
            new Vector3(91.5f, 12.2f, 0f),
            new Vector3(94.0f, 11.2f, 0f),
            new Vector3(95.5f, 11.2f, 0f),
            new Vector3(96.5f, 11.2f, 0f),
        };

        // 4 monedas secretas (20 valor total) en túnel superior sobre el corredor (x=28..41)
        private static readonly Vector3[] SECRET_COINS =
        {
            new Vector3(31.0f, 6.2f, 0f),
            new Vector3(33.0f, 6.8f, 0f),
            new Vector3(37.5f, 6.8f, 0f),
            new Vector3(39.5f, 6.2f, 0f),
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

                var globalLight = Object.FindAnyObjectByType<Light2D>();
                if (globalLight != null && globalLight.lightType == Light2D.LightType.Global)
                {
                    globalLight.color = new Color(0.06f, 0.09f, 0.18f, 1f);
                    globalLight.intensity = 0.22f;
                    globalLight.targetSortingLayers = allLayerIds;
                }

                var player = GameObject.FindWithTag("Player");
                if (player != null)
                {
                    player.transform.position = new Vector3(-11.0f, -1.0f, 0f);
                    EditorUtility.SetDirty(player);
                }

                BuildCaveTilemap();
                SetupMerchant(allLayerIds);
                BuildStalactites();
                BuildGrapplePoints();
                BuildCoins(allLayerIds);
                BuildCheckpoints(allLayerIds);
                BuildSignsAndIcicles();
                SetupGoal();
                SetupCameraAndKillZone();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();

                Debug.Log("[CuevaSceneBuilder] SUCCESS: Cueva (3 actos, Gancho protagonista, 45 monedas + 4 secretas, 4 checkpoints iluminados, 11 estalactitas, 8 GrapplePoints).");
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

            foreach (var otherTm in Object.FindObjectsByType<Tilemap>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (otherTm.gameObject != tmObj)
                {
                    otherTm.ClearAllTiles();
                    otherTm.CompressBounds();
                    otherTm.RefreshAllTiles();
                    EditorUtility.SetDirty(otherTm);
                }
            }

            var tilemap = tmObj.GetComponent<Tilemap>();
            tilemap.ClearAllTiles();

            // Acto 1: Inicio x=-15..0 (sup -2.0) -> Abismo Gancho 20u (x=1..20) -> Aterrizaje x=21..27
            for (int x = -15; x <= 0; x++) { tilemap.SetTile(new Vector3Int(x, -3, 0), iceTile); tilemap.SetTile(new Vector3Int(x, -4, 0), iceTile); }
            for (int x = 21; x <= 46; x++) { tilemap.SetTile(new Vector3Int(x, -3, 0), iceTile); tilemap.SetTile(new Vector3Int(x, -4, 0), iceTile); }

            // Túnel superior opcional sobre corredor (x=30..33 y x=37..40, sup 5.0)
            for (int x = 30; x <= 33; x++) { tilemap.SetTile(new Vector3Int(x, 4, 0), iceTile); tilemap.SetTile(new Vector3Int(x, 3, 0), iceTile); }
            for (int x = 37; x <= 40; x++) { tilemap.SetTile(new Vector3Int(x, 4, 0), iceTile); tilemap.SetTile(new Vector3Int(x, 3, 0), iceTile); }

            // Acto 2: Subida Gancho 12u (sup -2.0 -> sup 5.0 -> sup 10.0) + Tramo hielo x=52..68
            for (int x = 47; x <= 50; x++) { tilemap.SetTile(new Vector3Int(x, 4, 0), iceTile); tilemap.SetTile(new Vector3Int(x, 3, 0), iceTile); }
            for (int x = 52; x <= 68; x++) { tilemap.SetTile(new Vector3Int(x, 9, 0), iceTile); tilemap.SetTile(new Vector3Int(x, 8, 0), iceTile); }

            // Acto 3: Abismo Gancho 24u (x=69..92) -> Plataforma final x=93..100 (sup 10.0)
            for (int x = 93; x <= 100; x++) { tilemap.SetTile(new Vector3Int(x, 9, 0), iceTile); tilemap.SetTile(new Vector3Int(x, 8, 0), iceTile); }

            // Techo de la cueva (y=19, 20 para cubrir todo el ascenso)
            for (int x = -15; x <= 100; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 19, 0), iceTile);
                tilemap.SetTile(new Vector3Int(x, 20, 0), iceTile);
            }

            tilemap.RefreshAllTiles();
            var tmCol = tmObj.GetComponent<TilemapCollider2D>();
            if (tmCol != null) { if (iceMat != null) tmCol.sharedMaterial = iceMat; tmCol.ProcessTilemapChanges(); }
            var comp = tmObj.GetComponent<CompositeCollider2D>();
            if (comp != null) { if (iceMat != null) comp.sharedMaterial = iceMat; comp.GenerateGeometry(); }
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
            l.intensity = 1.2f;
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
                // Acto 2: Corredor de estalactitas (4)
                new Vector3(29.5f, 18.85f, 0f),
                new Vector3(33.5f, 18.85f, 0f),
                new Vector3(37.5f, 18.85f, 0f),
                new Vector3(41.5f, 18.85f, 0f),

                // Tramo de hielo (2)
                new Vector3(60.5f, 18.85f, 0f),
                new Vector3(64.5f, 18.85f, 0f),

                // Acto 3: Examen sobre Abismo 24u (3)
                new Vector3(76.5f, 18.85f, 0f),
                new Vector3(83.5f, 18.85f, 0f),
                new Vector3(90.5f, 18.85f, 0f),

                // Túnel superior opcional (2)
                new Vector3(31.5f, 18.85f, 0f),
                new Vector3(38.5f, 18.85f, 0f),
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
                // Acto 1: Abismo 20u (2 anclajes a 7u <= 8u)
                new Vector3( 7.0f,  5.5f, 0f),
                new Vector3(14.0f,  5.5f, 0f),

                // Ruta alternativa túnel superior (2)
                new Vector3(27.0f,  7.2f, 0f),
                new Vector3(35.0f,  8.0f, 0f),

                // Acto 2: Subida 12u en zigzag (3)
                new Vector3(45.5f,  4.5f, 0f),
                new Vector3(49.5f, 10.0f, 0f),
                new Vector3(52.5f, 14.5f, 0f),

                // Acto 3: Abismo 24u (3 anclajes a 7u <= 8u)
                new Vector3(75.0f, 14.8f, 0f),
                new Vector3(82.0f, 15.2f, 0f),
                new Vector3(89.0f, 14.8f, 0f),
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
                new Vector3(23.0f, -1.05f, 0f), // CP1: tras Abismo 20u
                new Vector3(42.5f, -1.05f, 0f), // CP2: tras corredor (19.5u de CP1)
                new Vector3(55.0f, 10.95f, 0f), // CP3: tras Subida 12u (17.3u de CP2)
                new Vector3(67.0f, 10.95f, 0f), // CP4: antes de Examen 24u (12.0u de CP3)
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

        private static void BuildSignsAndIcicles()
        {
            foreach (var s in Object.FindObjectsByType<SignPost>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(s.gameObject);
            }

            // Limpiar marcadores de peligro sueltos previos
            var oldInd = GameObject.Find("Indicators_Container");
            if (oldInd != null) Object.DestroyImmediate(oldInd);
            foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (sr.gameObject.name.Contains("Danger_Indicator") || sr.gameObject.name.Contains("DropZone_Warning"))
                {
                    if (sr.transform.parent == null || sr.transform.parent.GetComponent<FallingStalactite>() == null)
                        Object.DestroyImmediate(sr.gameObject);
                }
            }

            var cartelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CARTEL_PREFAB_PATH);
            if (cartelPrefab != null)
            {
                var c1 = (GameObject)PrefabUtility.InstantiatePrefab(cartelPrefab);
                c1.name = "Cartel_Gancho";
                c1.transform.position = new Vector3(-1.5f, -2.0f, 0f);
                c1.GetComponent<SignPost>()?.ConfigureInEditor(c1.GetComponentInChildren<TMPro.TextMeshProUGUI>(true), "R = Gancho\n(aro más cercano)");
            }

            // Variantes visuales carambano_01..04 en el techo
            var oldIcicles = GameObject.Find("Icicles_Decor_Container");
            if (oldIcicles != null) Object.DestroyImmediate(oldIcicles);
            var iciclesContainer = new GameObject("Icicles_Decor_Container");
            string[] icicleNames = { "carambano_01", "carambano_02", "carambano_03", "carambano_04" };
            for (int i = 0; i < 16; i++)
            {
                string spName = icicleNames[i % icicleNames.Length];
                var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprites/Clean/Decor/{spName}.png");
                if (sp == null) continue;
                var obj = new GameObject($"Carambano_{i + 1}");
                obj.transform.SetParent(iciclesContainer.transform, false);
                obj.transform.position = new Vector3(-10f + i * 7.0f, 19.0f, 0f);
                var sr = obj.AddComponent<SpriteRenderer>();
                sr.sprite = sp;
                sr.sortingLayerName = "Environment";
                sr.sortingOrder = 1;
            }
        }

        private static void SetupGoal()
        {
            var goal = Object.FindAnyObjectByType<LevelGoal>(FindObjectsInactive.Include);
            var level3Data = AssetDatabase.LoadAssetAtPath<LevelData>(LEVEL_DATA_PATH);
            if (goal != null)
            {
                goal.transform.position = new Vector3(98.0f, 11.45f, 0f);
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
                        new Vector2(104f, -6f),
                        new Vector2(104f, 22f),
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
                killZone.transform.position = new Vector3(42f, -10f, 0f);
                var box = killZone.GetComponent<BoxCollider2D>();
                if (box != null) box.size = new Vector2(200f, 4f);
                EditorUtility.SetDirty(killZone);
            }
        }
    }
}
