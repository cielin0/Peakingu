#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Unity.Cinemachine;
using TMPro;

namespace Peakingu.Editor
{
    public class ProjectSetup : EditorWindow
    {
        private static readonly string[] RequiredTags =
        {
            "Player",
            "Ground",
            "Hazard",
            "Coin",
            "Merchant",
            "Checkpoint"
        };

        private static readonly (int index, string name)[] RequiredLayers =
        {
            (6, "Player"),
            (7, "Ground"),
            (8, "Hazard"),
            (9, "Coin"),
            (10, "Merchant"),
            (11, "Checkpoint")
        };

        private static readonly string[] RequiredSortingLayers =
        {
            "Background",
            "Default",
            "Environment",
            "Collectibles",
            "Characters",
            "Foreground"
        };

        private Vector2 scrollPos;

        [MenuItem("Tools/Peakingu/1. Configurar Tags, Layers y Matriz 2D")]
        public static void SetupProjectSettings()
        {
            SetupTagsAndLayers();
            SetupCollisionMatrix();
            Debug.Log("[Peakingu] Tags, Layers, Sorting Layers y Matriz 2D configurados exitosamente.");
        }

        [MenuItem("Tools/Peakingu/[OBSOLETO] 2. Reparar y Poblar Escenas (Menu, Nivel1, Cueva)")]
        public static void SetupScenesWithURP2D()
        {
            CreateOrUpdateScene("Assets/Scenes/Menu.unity", "[Scene] Menu Principal");
            CreateOrUpdateScene("Assets/Scenes/Nivel1.unity", "[Scene] Nivel 1");
            CreateOrUpdateScene("Assets/Scenes/Cueva.unity", "[Scene] Cueva");

            EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Menu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Nivel1.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Cueva.unity", true)
            };
            EditorBuildSettings.scenes = scenes;

            EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity", OpenSceneMode.Single);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Peakingu] Escenas reparadas con Camara URP 2D, Luz Global 2D y registradas en Build Settings.");
        }

        [MenuItem("Tools/Peakingu/3. Visor de Matriz de Colisiones 2D")]
        public static void OpenMatrixViewer()
        {
            GetWindow<ProjectSetup>("Matriz Fisica 2D");
        }

        [MenuItem("Tools/Peakingu/4. Armar Prefab Pingu")]
        public static void BuildPinguPrefab()
        {
            string spritePath = "Assets/Sprites/Square.png";
            var importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 16;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);

            var existingPingu = GameObject.Find("Pingu");
            if (existingPingu != null) DestroyImmediate(existingPingu);

            GameObject pingu = new GameObject("Pingu");
            pingu.transform.position = new Vector3(0, 0, 0);
            pingu.tag = "Player";
            pingu.layer = LayerMask.NameToLayer("Player");

            var pinguSr = pingu.AddComponent<SpriteRenderer>();
            pinguSr.sprite = sprite;
            pinguSr.color = new Color(0.2f, 0.8f, 1f);
            pinguSr.sortingLayerName = "Characters";

            var rb = pingu.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            var col = pingu.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.8f, 1f);

            pingu.AddComponent<PlayerController>();

            PrefabUtility.SaveAsPrefabAsset(pingu, "Assets/Prefabs/Pingu.prefab");
            AssetDatabase.SaveAssets();
            Debug.Log("[Peakingu] Prefab Pingu actualizado en Assets/Prefabs/Pingu.prefab.");
        }

        [MenuItem("Tools/Peakingu/[OBSOLETO] 5. Configurar Nivel 1 (Tilemap y Cinemachine 2D)")]
        public static void SetupLevel1EnvironmentAndCamera()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Nivel1.unity", OpenSceneMode.Single);

            string spritePath = "Assets/Sprites/Square.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);

            // 1. Tilemap Tile asset con colisionador tipo Grid
            string tilePath = "Assets/Tilemaps/GroundTile.asset";
            Tile groundTile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
            if (groundTile == null)
            {
                groundTile = ScriptableObject.CreateInstance<Tile>();
                groundTile.sprite = sprite;
                groundTile.color = new Color(0.35f, 0.65f, 0.35f);
                groundTile.colliderType = Tile.ColliderType.Grid;
                AssetDatabase.CreateAsset(groundTile, tilePath);
            }
            else
            {
                groundTile.colliderType = Tile.ColliderType.Grid;
                EditorUtility.SetDirty(groundTile);
            }

            // 2. Limpiar objetos viejos temporales
            var oldGround = GameObject.Find("Ground_Test");
            if (oldGround != null) DestroyImmediate(oldGround);
            var oldPlat = GameObject.Find("Platform_Test");
            if (oldPlat != null) DestroyImmediate(oldPlat);

            // 3. Grid y Tilemap_Ground con CompositeCollider2D (API Unity 6)
            var existingGrid = GameObject.Find("Grid");
            if (existingGrid != null) DestroyImmediate(existingGrid);

            GameObject gridObj = new GameObject("Grid");
            gridObj.AddComponent<Grid>();

            GameObject tilemapObj = new GameObject("Tilemap_Ground");
            tilemapObj.transform.parent = gridObj.transform;
            tilemapObj.tag = "Ground";
            tilemapObj.layer = LayerMask.NameToLayer("Ground");

            var tilemap = tilemapObj.AddComponent<Tilemap>();
            var tmRenderer = tilemapObj.AddComponent<TilemapRenderer>();
            tmRenderer.sortingLayerName = "Environment";

            var tmCollider = tilemapObj.AddComponent<TilemapCollider2D>();
            tmCollider.compositeOperation = Collider2D.CompositeOperation.Merge;

            var rb2d = tilemapObj.GetComponent<Rigidbody2D>();
            if (rb2d == null) rb2d = tilemapObj.AddComponent<Rigidbody2D>();
            rb2d.bodyType = RigidbodyType2D.Static;

            var compCollider = tilemapObj.AddComponent<CompositeCollider2D>();
            compCollider.geometryType = CompositeCollider2D.GeometryType.Polygons;

            // Pintar suelo y plataformas de prueba variadas
            // Suelo continuo (-15 a 50)
            for (int x = -15; x <= 50; x++)
            {
                tilemap.SetTile(new Vector3Int(x, -3, 0), groundTile);
                tilemap.SetTile(new Vector3Int(x, -4, 0), groundTile);
            }
            // Plataforma A (inicio bajo: x = -5 a -2, y = -1)
            for (int x = -5; x <= -2; x++)
            {
                tilemap.SetTile(new Vector3Int(x, -1, 0), groundTile);
            }
            // Plataforma B (media: x = 2 a 7, y = 0)
            for (int x = 2; x <= 7; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 0, 0), groundTile);
            }
            // Plataforma C (mercader: x = 9 a 14, y = 3)
            for (int x = 9; x <= 14; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 3, 0), groundTile);
            }
            // Plataforma D (salto alto / doble salto: x = 16 a 20, y = 6)
            for (int x = 16; x <= 20; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 6, 0), groundTile);
            }
            // Plataforma E (pico mas alto / test altura: x = 22 a 26, y = 9)
            for (int x = 22; x <= 26; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 9, 0), groundTile);
            }
            // Plataforma F (gap largo / test hidrodash: x = 29 a 34, y = 6)
            for (int x = 29; x <= 34; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 6, 0), groundTile);
            }
            // Plataforma G (bajada media: x = 37 a 42, y = 3)
            for (int x = 37; x <= 42; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 3, 0), groundTile);
            }
            // Plataforma H (extremo derecho: x = 45 a 49, y = 0)
            for (int x = 45; x <= 49; x++)
            {
                tilemap.SetTile(new Vector3Int(x, 0, 0), groundTile);
            }

            // Forzar actualización inmediata de la geometría física en el Tilemap
            tilemap.RefreshAllTiles();
            tmCollider.ProcessTilemapChanges();
            compCollider.GenerateGeometry();

            // 4. Instanciar Pingu
            var pingu = GameObject.Find("Pingu");
            if (pingu == null)
            {
                var pinguPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pingu.prefab");
                if (pinguPrefab != null)
                {
                    pingu = (GameObject)PrefabUtility.InstantiatePrefab(pinguPrefab);
                }
                else
                {
                    BuildPinguPrefab();
                    pingu = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pingu.prefab"));
                }
            }
            pingu.transform.position = new Vector3(-8, -1, 0);

            // 5. Confiner 2D
            var existingConfiner = GameObject.Find("CameraConfiner_Level1");
            if (existingConfiner != null) DestroyImmediate(existingConfiner);

            GameObject confinerObj = new GameObject("CameraConfiner_Level1");
            var polyCollider = confinerObj.AddComponent<PolygonCollider2D>();
            polyCollider.isTrigger = true;
            Vector2[] confinerPoints = new Vector2[]
            {
                new Vector2(-20f, -6f),
                new Vector2(55f, -6f),
                new Vector2(55f, 16f),
                new Vector2(-20f, 16f)
            };
            polyCollider.SetPath(0, confinerPoints);

            // 6. Main Camera con CinemachineBrain
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                if (mainCam.GetComponent<CinemachineBrain>() == null)
                {
                    mainCam.gameObject.AddComponent<CinemachineBrain>();
                }
            }

            // 7. CinemachineCamera 2D (Unity 6 / Cinemachine 3)
            var existingCM = GameObject.Find("CM_Camera2D");
            if (existingCM != null) DestroyImmediate(existingCM);

            GameObject cmObj = new GameObject("CM_Camera2D");
            var cmCam = cmObj.AddComponent<CinemachineCamera>();
            cmCam.Target.TrackingTarget = pingu.transform;
            cmCam.Lens.OrthographicSize = 5f;

            // Position Composer (Dead Zone, Damping, Lookahead suave en Y)
            var composer = cmObj.AddComponent<CinemachinePositionComposer>();
            composer.Damping = new Vector3(0.8f, 1.2f, 0f);

            composer.Composition.DeadZone.Enabled = true;
            composer.Composition.DeadZone.Size = new Vector2(0.12f, 0.2f);

            composer.Lookahead.Enabled = true;
            composer.Lookahead.Time = 0.25f;
            composer.Lookahead.Smoothing = 4.0f;
            composer.Lookahead.IgnoreY = false;

            // Confiner 2D
            var confiner = cmObj.AddComponent<CinemachineConfiner2D>();
            confiner.BoundingShape2D = polyCollider;

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Peakingu] Nivel 1 configurado exitosamente: Grid con Tilemap + CompositeCollider2D, Confiner 2D y CinemachineCamera2D con seguimiento y look-ahead vertical.");
        }

        private void OnGUI()
        {
            GUILayout.Label("Matriz de Colisiones 2D - Peakingu", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "En Unity 6, la matriz nativa se encuentra en 'Edit > Project Settings > Physics 2D', bajando con el scroll hasta el final de la ventana.\n\nAquí puedes ver y alternar directamente las colisiones entre capas del juego:",
                MessageType.Info
            );

            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            string[] layers = { "Default", "Player", "Ground", "Hazard", "Coin", "Merchant", "Checkpoint" };

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("", GUILayout.Width(90));
            foreach (var l in layers)
            {
                GUILayout.Label(l, GUILayout.Width(75));
            }
            EditorGUILayout.EndHorizontal();

            for (int i = 0; i < layers.Length; i++)
            {
                int layerA = LayerMask.NameToLayer(layers[i]);
                if (layerA < 0) continue;

                EditorGUILayout.BeginHorizontal();
                GUILayout.Label(layers[i], GUILayout.Width(90));

                for (int j = 0; j < layers.Length; j++)
                {
                    int layerB = LayerMask.NameToLayer(layers[j]);
                    if (layerB < 0)
                    {
                        GUILayout.Label("-", GUILayout.Width(75));
                        continue;
                    }

                    if (j < i)
                    {
                        GUILayout.Label("", GUILayout.Width(75));
                        continue;
                    }

                    bool collides = !Physics2D.GetIgnoreLayerCollision(layerA, layerB);
                    bool newCollides = GUILayout.Toggle(collides, "", GUILayout.Width(75));
                    if (newCollides != collides)
                    {
                        Physics2D.IgnoreLayerCollision(layerA, layerB, !newCollides);
                        var physicsAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset");
                        if (physicsAsset != null && physicsAsset.Length > 0)
                        {
                            EditorUtility.SetDirty(physicsAsset[0]);
                            AssetDatabase.SaveAssets();
                        }
                    }
                }
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndScrollView();

            GUILayout.Space(15);
            if (GUILayout.Button("Restablecer Matriz Recomendada de Peakingu", GUILayout.Height(30)))
            {
                SetupCollisionMatrix();
            }
        }

        private static void CreateOrUpdateScene(string path, string identifierName)
        {
            Scene scene;
            string templatePath = "Assets/Settings/Scenes/URP2DSceneTemplate.unity";

            if (System.IO.File.Exists(templatePath))
            {
                scene = EditorSceneManager.OpenScene(templatePath, OpenSceneMode.Single);
            }
            else
            {
                scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            }

            GameObject idObj = new GameObject(identifierName);
            idObj.transform.position = Vector3.zero;

            // Asegurar que Global Light 2D ilumine todas las Sorting Layers
            var light2D = Object.FindAnyObjectByType<UnityEngine.Rendering.Universal.Light2D>();
            if (light2D != null)
            {
                var sLayers = SortingLayer.layers;
                int[] ids = new int[sLayers.Length];
                for (int i = 0; i < sLayers.Length; i++) ids[i] = sLayers[i].id;
                light2D.targetSortingLayers = ids;
                EditorUtility.SetDirty(light2D);
            }

            EditorSceneManager.SaveScene(scene, path);
        }

        private static void SetupTagsAndLayers()
        {
            var tagManagerAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (tagManagerAsset == null || tagManagerAsset.Length == 0)
            {
                Debug.LogError("No se pudo cargar TagManager.asset");
                return;
            }

            var tagManager = new SerializedObject(tagManagerAsset[0]);

            var tagsProp = tagManager.FindProperty("tags");
            foreach (var tag in RequiredTags)
            {
                bool exists = false;
                for (int i = 0; i < tagsProp.arraySize; i++)
                {
                    if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    int index = tagsProp.arraySize;
                    tagsProp.InsertArrayElementAtIndex(index);
                    tagsProp.GetArrayElementAtIndex(index).stringValue = tag;
                }
            }

            var layersProp = tagManager.FindProperty("layers");
            foreach (var (index, name) in RequiredLayers)
            {
                if (index < layersProp.arraySize)
                {
                    layersProp.GetArrayElementAtIndex(index).stringValue = name;
                }
            }

            var sortingLayersProp = tagManager.FindProperty("m_SortingLayers");
            if (sortingLayersProp != null)
            {
                foreach (var sLayer in RequiredSortingLayers)
                {
                    if (sLayer == "Default") continue;

                    bool exists = false;
                    for (int i = 0; i < sortingLayersProp.arraySize; i++)
                    {
                        var entry = sortingLayersProp.GetArrayElementAtIndex(i);
                        var nameProp = entry.FindPropertyRelative("name");
                        if (nameProp != null && nameProp.stringValue == sLayer)
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (!exists)
                    {
                        int newIdx = sortingLayersProp.arraySize;
                        sortingLayersProp.InsertArrayElementAtIndex(newIdx);
                        var newEntry = sortingLayersProp.GetArrayElementAtIndex(newIdx);
                        newEntry.FindPropertyRelative("name").stringValue = sLayer;
                        newEntry.FindPropertyRelative("uniqueID").intValue = newIdx + 1000;
                    }
                }
            }

            tagManager.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }

        public static void SetupCollisionMatrix()
        {
            var physicsAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset");

            int defaultL = LayerMask.NameToLayer("Default");
            int player = LayerMask.NameToLayer("Player");
            int ground = LayerMask.NameToLayer("Ground");
            int hazard = LayerMask.NameToLayer("Hazard");
            int coin = LayerMask.NameToLayer("Coin");
            int merchant = LayerMask.NameToLayer("Merchant");
            int checkpoint = LayerMask.NameToLayer("Checkpoint");

            Physics2D.IgnoreLayerCollision(coin, coin, true);
            Physics2D.IgnoreLayerCollision(coin, hazard, true);
            Physics2D.IgnoreLayerCollision(coin, merchant, true);
            Physics2D.IgnoreLayerCollision(coin, checkpoint, true);
            Physics2D.IgnoreLayerCollision(coin, ground, true);
            Physics2D.IgnoreLayerCollision(coin, defaultL, true);

            Physics2D.IgnoreLayerCollision(hazard, hazard, true);
            Physics2D.IgnoreLayerCollision(hazard, merchant, true);
            Physics2D.IgnoreLayerCollision(hazard, checkpoint, true);
            Physics2D.IgnoreLayerCollision(hazard, ground, false);

            Physics2D.IgnoreLayerCollision(checkpoint, checkpoint, true);
            Physics2D.IgnoreLayerCollision(checkpoint, merchant, true);
            Physics2D.IgnoreLayerCollision(checkpoint, hazard, true);
            Physics2D.IgnoreLayerCollision(checkpoint, ground, true);
            Physics2D.IgnoreLayerCollision(checkpoint, defaultL, true);

            Physics2D.IgnoreLayerCollision(merchant, merchant, true);
            Physics2D.IgnoreLayerCollision(merchant, ground, false);

            Physics2D.IgnoreLayerCollision(player, ground, false);
            Physics2D.IgnoreLayerCollision(player, hazard, false);
            Physics2D.IgnoreLayerCollision(player, coin, false);
            Physics2D.IgnoreLayerCollision(player, merchant, false);
            Physics2D.IgnoreLayerCollision(player, checkpoint, false);

            if (physicsAsset != null && physicsAsset.Length > 0)
            {
                EditorUtility.SetDirty(physicsAsset[0]);
            }
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Tools/Peakingu/6. Importar Sprites de UI y Coleccionables")]
        public static void ConfigureUISprites()
        {
            string[] paths = new string[]
            {
                "Assets/Sprites/Heart_Full.png",
                "Assets/Sprites/Heart_Empty.png",
                "Assets/Sprites/Coin.png",
                "Assets/Sprites/Height_Icon.png"
            };

            foreach (var path in paths)
            {
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spritePixelsPerUnit = 16;
                    importer.filterMode = FilterMode.Point;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.SaveAndReimport();
                }
            }

            AssetDatabase.Refresh();
            Debug.Log("[Peakingu] Sprites de UI y Coleccionables configurados como Pixel Art (Point filter, 16 PPU).");
        }

        [MenuItem("Tools/Peakingu/7. Armar Prefab Moneda (Coin)")]
        public static void BuildCoinPrefab()
        {
            ConfigureUISprites();

            string coinSpritePath = "Assets/Sprites/Coin.png";
            var coinSprite = AssetDatabase.LoadAssetAtPath<Sprite>(coinSpritePath);

            var existingTemp = GameObject.Find("Temp_Coin");
            if (existingTemp != null) DestroyImmediate(existingTemp);

            GameObject coinObj = new GameObject("Coin");
            coinObj.tag = "Coin";
            int coinLayer = LayerMask.NameToLayer("Coin");
            if (coinLayer != -1) coinObj.layer = coinLayer;

            var sr = coinObj.AddComponent<SpriteRenderer>();
            sr.sprite = coinSprite;
            sr.sortingLayerName = "Collectibles";

            var col = coinObj.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;

            coinObj.AddComponent<Coin>();

            PrefabUtility.SaveAsPrefabAsset(coinObj, "Assets/Prefabs/Coin.prefab");
            DestroyImmediate(coinObj);

            AssetDatabase.SaveAssets();
            Debug.Log("[Peakingu] Prefab Moneda armado en Assets/Prefabs/Coin.prefab.");
        }

        [MenuItem("Tools/Peakingu/8. Armar Prefab HUD (Canvas + TextMeshPro)")]
        public static void BuildHUDPrefab()
        {
            ConfigureUISprites();
            Peakingu.EditorTools.PauseAndGameOverBuilder.BuildHUDWithPauseGameOverVictory();
        }

        [MenuItem("Tools/Peakingu/9. Integrar HUD y Monedas en Nivel 1")]
        public static void SetupLevel1HUDAndCoins()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Nivel1.unity", OpenSceneMode.Single);

            // Asegurar EventSystem
            var eventSystem = Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>();
            if (eventSystem == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }

            // Asegurar HUD Prefab instanciado
            var existingHUD = GameObject.Find("HUD");
            if (existingHUD != null) DestroyImmediate(existingHUD);

            var hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/HUD.prefab");
            if (hudPrefab == null)
            {
                BuildHUDPrefab();
                hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/HUD.prefab");
            }
            if (hudPrefab != null)
            {
                PrefabUtility.InstantiatePrefab(hudPrefab);
            }

            // Asegurar Prefab de Moneda
            var coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin.prefab");
            if (coinPrefab == null)
            {
                BuildCoinPrefab();
                coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin.prefab");
            }

            // Colocar monedas en plataformas de hielo
            var existingCoins = GameObject.Find("Coins_Container");
            if (existingCoins != null) DestroyImmediate(existingCoins);

            GameObject coinsContainer = new GameObject("Coins_Container");
            Vector3[] coinPositions = new Vector3[]
            {
                // Zona inicial en suelo
                new Vector3(-12f, -2f, 0f),
                new Vector3(-10f, -2f, 0f),
                new Vector3(-8f, -2f, 0f),
                new Vector3(-6f, -2f, 0f),
                // Plataforma A
                new Vector3(-4.5f, 0.2f, 0f),
                new Vector3(-3.5f, 0.2f, 0f),
                new Vector3(-2.5f, 0.2f, 0f),
                // Suelo entre A y B
                new Vector3(-1f, -2f, 0f),
                new Vector3(0f, -2f, 0f),
                new Vector3(1f, -2f, 0f),
                // Plataforma B
                new Vector3(3f, 1.2f, 0f),
                new Vector3(4.5f, 1.2f, 0f),
                new Vector3(6f, 1.2f, 0f),
                // Plataforma C (cerca mercader)
                new Vector3(9.5f, 4.2f, 0f),
                new Vector3(10.5f, 4.2f, 0f),
                new Vector3(13.5f, 4.2f, 0f),
                // Arco hacia Plataforma D
                new Vector3(15f, 4.8f, 0f),
                new Vector3(15.5f, 6.0f, 0f),
                // Plataforma D
                new Vector3(17f, 7.2f, 0f),
                new Vector3(18f, 7.2f, 0f),
                new Vector3(19f, 7.2f, 0f),
                // Arco hacia Plataforma E (Pico mas alto)
                new Vector3(21f, 8.2f, 0f),
                new Vector3(21.5f, 9.5f, 0f),
                // Plataforma E (Cumbre)
                new Vector3(23f, 10.2f, 0f),
                new Vector3(24f, 10.5f, 0f),
                new Vector3(25f, 10.2f, 0f),
                // Arco hacia Plataforma F (Gap Hidrodash)
                new Vector3(27f, 8.5f, 0f),
                new Vector3(28f, 7.5f, 0f),
                // Plataforma F
                new Vector3(30f, 7.2f, 0f),
                new Vector3(31.5f, 7.2f, 0f),
                new Vector3(33f, 7.2f, 0f),
                // Arco hacia Plataforma G
                new Vector3(35f, 5.5f, 0f),
                new Vector3(36f, 4.5f, 0f),
                // Plataforma G
                new Vector3(38f, 4.2f, 0f),
                new Vector3(39.5f, 4.2f, 0f),
                new Vector3(41f, 4.2f, 0f),
                // Arco hacia Plataforma H
                new Vector3(43f, 2.5f, 0f),
                new Vector3(44f, 1.5f, 0f),
                // Plataforma H
                new Vector3(46f, 1.2f, 0f),
                new Vector3(47f, 1.2f, 0f),
                new Vector3(48f, 1.2f, 0f),
                // Camino inferior en el suelo
                new Vector3(16f, -2f, 0f),
                new Vector3(20f, -2f, 0f),
                new Vector3(24f, -2f, 0f),
                new Vector3(28f, -2f, 0f),
                new Vector3(32f, -2f, 0f),
                new Vector3(36f, -2f, 0f),
                new Vector3(40f, -2f, 0f)
            };

            for (int i = 0; i < coinPositions.Length; i++)
            {
                GameObject coinInstance = (GameObject)PrefabUtility.InstantiatePrefab(coinPrefab);
                coinInstance.name = $"Coin_{i + 1}";
                coinInstance.transform.position = coinPositions[i];
                coinInstance.transform.SetParent(coinsContainer.transform, true);
            }

            // Asegurar GameManager en escena
            var existingGM = Object.FindAnyObjectByType<GameManager>();
            if (existingGM == null)
            {
                var gmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/GameManager.prefab");
                if (gmPrefab != null)
                {
                    PrefabUtility.InstantiatePrefab(gmPrefab);
                }
            }

            // Asegurar Checkpoint
            var existingCP = Object.FindAnyObjectByType<Checkpoint>();
            if (existingCP == null)
            {
                var cpPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
                if (cpPrefab != null)
                {
                    var cpObj = (GameObject)PrefabUtility.InstantiatePrefab(cpPrefab);
                    cpObj.name = "Checkpoint_1";
                    cpObj.transform.position = new Vector3(0f, -2f, 0f);
                }
            }

            // Asegurar KillZone
            var existingKZ = Object.FindAnyObjectByType<KillZone>();
            if (existingKZ == null)
            {
                GameObject kzObj = new GameObject("KillZone");
                kzObj.transform.position = new Vector3(15f, -7f, 0f);
                var kzCol = kzObj.AddComponent<BoxCollider2D>();
                kzCol.isTrigger = true;
                kzCol.size = new Vector2(160f, 2f);
                kzObj.AddComponent<KillZone>();
            }

            // Asegurar Metas de Victoria (Summit y End)
            var heightSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Height_Icon.png");
            var existingGoal1 = GameObject.Find("Victory_Goal_Summit");
            if (existingGoal1 == null)
            {
                GameObject goalSummit = new GameObject("Victory_Goal_Summit");
                goalSummit.transform.position = new Vector3(24.5f, 10.5f, 0f);
                var srSummit = goalSummit.AddComponent<SpriteRenderer>();
                srSummit.sprite = heightSprite;
                srSummit.color = new Color(1f, 0.85f, 0.2f);
                srSummit.sortingLayerName = "Collectibles";
                goalSummit.transform.localScale = new Vector3(1.4f, 1.4f, 1f);
                var colSummit = goalSummit.AddComponent<BoxCollider2D>();
                colSummit.isTrigger = true;
                colSummit.size = new Vector2(2.5f, 2.5f);
                goalSummit.AddComponent<VictoryTrigger>();
            }

            var existingGoal2 = GameObject.Find("Victory_Goal_End");
            if (existingGoal2 == null)
            {
                GameObject goalEnd = new GameObject("Victory_Goal_End");
                goalEnd.transform.position = new Vector3(47f, 1.5f, 0f);
                var srEnd = goalEnd.AddComponent<SpriteRenderer>();
                srEnd.sprite = heightSprite;
                srEnd.color = new Color(0.36f, 0.88f, 0.90f);
                srEnd.sortingLayerName = "Collectibles";
                goalEnd.transform.localScale = new Vector3(1.4f, 1.4f, 1f);
                var colEnd = goalEnd.AddComponent<BoxCollider2D>();
                colEnd.isTrigger = true;
                colEnd.size = new Vector2(2.5f, 2.5f);
                goalEnd.AddComponent<VictoryTrigger>();
            }

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Peakingu] Nivel 1 actualizado con HUD (Canvas + TextMeshPro), GameManager, Checkpoint y monedas flotantes interactivas.");
        }

        [MenuItem("Tools/Peakingu/11. Configurar Escena Menu (Canvas, Botones, Controles, Settings, Fade)")]
        public static void SetupMenuScene()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity", OpenSceneMode.Single);

            // 1. Configurar Sprites del Menú
            string[] menuSpritePaths = new string[]
            {
                "Assets/Sprites/Button_Bg.png",
                "Assets/Sprites/Button_Menu.png",
                "Assets/Sprites/Panel_Bg.png",
                "Assets/Sprites/Slider_Track.png",
                "Assets/Sprites/Slider_Fill.png",
                "Assets/Sprites/Menu_Background.png",
                "Assets/Sprites/Peakingu_Logo.png"
            };

            foreach (var path in menuSpritePaths)
            {
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.alphaIsTransparency = true;
                    if (path.Contains("Button_Menu"))
                    {
                        importer.filterMode = FilterMode.Point;
                        importer.spriteBorder = new Vector4(12, 12, 12, 12);
                    }
                    else if (path.Contains("Peakingu_Logo"))
                    {
                        importer.filterMode = FilterMode.Point;
                        importer.spriteBorder = Vector4.zero;
                    }
                    else if (path.Contains("Button_Bg"))
                    {
                        importer.filterMode = FilterMode.Bilinear;
                        importer.spriteBorder = new Vector4(8, 8, 8, 8);
                    }
                    else if (path.Contains("Panel_Bg"))
                    {
                        importer.filterMode = FilterMode.Bilinear;
                        importer.spriteBorder = new Vector4(12, 12, 12, 12);
                    }
                    else if (path.Contains("Slider"))
                    {
                        importer.filterMode = FilterMode.Bilinear;
                        importer.spriteBorder = new Vector4(4, 4, 4, 4);
                    }
                    else
                    {
                        importer.filterMode = FilterMode.Bilinear;
                    }
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.SaveAndReimport();
                }
            }
            AssetDatabase.Refresh();

            var font = Peakingu.EditorTools.PixelFontSetup.GetBodyFont();
            var titleFont = Peakingu.EditorTools.PixelFontSetup.GetTitleFont();
            var buttonSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Button_Menu.png");
            if (buttonSprite == null) buttonSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Button_Bg.png");
            var panelSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel_Bg.png");
            var menuBgSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Menu_Background.png");
            var logoSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Peakingu_Logo.png");
            var sliderTrackSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Slider_Track.png");
            var sliderFillSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Slider_Fill.png");

            // 2. Asegurar EventSystem
            var eventSystem = Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>();
            if (eventSystem == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }

            // 3. Limpiar Canvas previo si existe
            var existingCanvas = GameObject.Find("Canvas_Menu");
            if (existingCanvas != null) DestroyImmediate(existingCanvas);

            // 4. Canvas Principal
            GameObject canvasMenu = new GameObject("Canvas_Menu");
            var canvas = canvasMenu.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasMenu.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            canvasMenu.AddComponent<GraphicRaycaster>();
            var menuManager = canvasMenu.AddComponent<MenuManager>();

            // 5. Fondo Panorámico con Pingu y la Montaña (A resolución completa detrás de todas las entidades)
            GameObject bgObj = new GameObject("Background_Image");
            bgObj.transform.SetParent(canvasMenu.transform, false);
            bgObj.transform.SetAsFirstSibling();
            var rtBg = bgObj.AddComponent<RectTransform>();
            rtBg.anchorMin = Vector2.zero;
            rtBg.anchorMax = Vector2.one;
            rtBg.offsetMin = Vector2.zero;
            rtBg.offsetMax = Vector2.zero;
            var imgBg = bgObj.AddComponent<Image>();
            imgBg.sprite = menuBgSprite;
            imgBg.preserveAspect = false;
            imgBg.color = Color.white;

            // 6. Logo y Título "Peakingu" (Arriba del pingüino y sobre la cima de la montaña)
            GameObject logoObj = new GameObject("Logo_Title");
            logoObj.transform.SetParent(canvasMenu.transform, false);
            var rtLogo = logoObj.AddComponent<RectTransform>();
            rtLogo.anchorMin = new Vector2(0.5f, 0.84f);
            rtLogo.anchorMax = new Vector2(0.5f, 0.84f);
            rtLogo.pivot = new Vector2(0.5f, 0.5f);
            rtLogo.anchoredPosition = new Vector2(0f, 0f);
            rtLogo.sizeDelta = new Vector2(620f, 240f);

            if (logoSprite != null)
            {
                var imgLogo = logoObj.AddComponent<Image>();
                imgLogo.sprite = logoSprite;
                imgLogo.preserveAspect = true;
            }
            else
            {
                var tmpLogo = logoObj.AddComponent<TextMeshProUGUI>();
                if (titleFont != null) tmpLogo.font = titleFont;
                tmpLogo.text = "Peakingu";
                tmpLogo.fontSize = 100f;
                tmpLogo.fontStyle = FontStyles.Bold;
                tmpLogo.color = new Color(0.2f, 0.85f, 1f);
                tmpLogo.alignment = TextAlignmentOptions.Center;
            }

            // 7. Panel Principal de Botones (A la derecha del pingüino, pegado a la pared)
            GameObject mainPanel = new GameObject("MainMenu_Panel");
            mainPanel.transform.SetParent(canvasMenu.transform, false);
            var rtMain = mainPanel.AddComponent<RectTransform>();
            rtMain.anchorMin = new Vector2(1f, 0.5f);
            rtMain.anchorMax = new Vector2(1f, 0.5f);
            rtMain.pivot = new Vector2(1f, 0.5f);
            rtMain.anchoredPosition = new Vector2(-60f, -40f);
            rtMain.sizeDelta = new Vector2(380f, 380f);

            var vLayout = mainPanel.AddComponent<VerticalLayoutGroup>();
            vLayout.spacing = 18f;
            vLayout.childAlignment = TextAnchor.MiddleRight;
            vLayout.childControlWidth = false;
            vLayout.childControlHeight = false;
            vLayout.childForceExpandWidth = false;
            vLayout.childForceExpandHeight = false;

            Button btnStart = CreateMenuButton(mainPanel.transform, "Btn_Iniciar", "INICIAR", buttonSprite, font, 360f, 68f, 30f);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btnStart.onClick, menuManager.OnStartClicked);

            Button btnLoad = CreateMenuButton(mainPanel.transform, "Btn_Cargar", "CARGAR", buttonSprite, font, 360f, 68f, 28f);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btnLoad.onClick, menuManager.OnLoadGameClicked);

            Button btnControls = CreateMenuButton(mainPanel.transform, "Btn_Controles", "CONTROLES", buttonSprite, font, 360f, 68f, 28f);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btnControls.onClick, menuManager.OnControlsClicked);

            Button btnSettings = CreateMenuButton(mainPanel.transform, "Btn_Configuracion", "CONFIGURACIÓN", buttonSprite, font, 360f, 68f, 26f);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btnSettings.onClick, menuManager.OnSettingsClicked);

            // 8. Panel Modal de Controles (Dos columnas ordenadas con keycaps pixel-art)
            GameObject controlsPanel = new GameObject("Controls_Panel");
            controlsPanel.transform.SetParent(canvasMenu.transform, false);
            var rtCtrl = controlsPanel.AddComponent<RectTransform>();
            rtCtrl.anchorMin = new Vector2(0.5f, 0.5f);
            rtCtrl.anchorMax = new Vector2(0.5f, 0.5f);
            rtCtrl.pivot = new Vector2(0.5f, 0.5f);
            rtCtrl.anchoredPosition = Vector2.zero;
            rtCtrl.sizeDelta = new Vector2(840f, 620f);

            var imgCtrl = controlsPanel.AddComponent<Image>();
            imgCtrl.sprite = panelSprite;
            imgCtrl.type = Image.Type.Sliced;
            imgCtrl.color = new Color(0.92f, 0.96f, 1f, 0.98f);

            GameObject ctrlTitleObj = new GameObject("Title_Controles");
            ctrlTitleObj.transform.SetParent(controlsPanel.transform, false);
            var rtCtrlTitle = ctrlTitleObj.AddComponent<RectTransform>();
            rtCtrlTitle.anchorMin = new Vector2(0.5f, 1f);
            rtCtrlTitle.anchorMax = new Vector2(0.5f, 1f);
            rtCtrlTitle.pivot = new Vector2(0.5f, 1f);
            rtCtrlTitle.anchoredPosition = new Vector2(0f, -34f);
            rtCtrlTitle.sizeDelta = new Vector2(720f, 52f);

            var tmpCtrlTitle = ctrlTitleObj.AddComponent<TextMeshProUGUI>();
            if (titleFont != null) tmpCtrlTitle.font = titleFont;
            tmpCtrlTitle.text = "CONTROLES";
            tmpCtrlTitle.fontSize = 32f;
            tmpCtrlTitle.color = new Color(0.36f, 0.88f, 0.90f); // #5CE1E6
            tmpCtrlTitle.alignment = TextAlignmentOptions.Center;

            CreateTitleSeparator(controlsPanel.transform, 720f, -96f);

            GameObject ctrlListObj = new GameObject("Controls_List");
            ctrlListObj.transform.SetParent(controlsPanel.transform, false);
            var rtCtrlList = ctrlListObj.AddComponent<RectTransform>();
            rtCtrlList.anchorMin = new Vector2(0f, 0f);
            rtCtrlList.anchorMax = new Vector2(1f, 1f);
            rtCtrlList.offsetMin = new Vector2(48f, 110f);
            rtCtrlList.offsetMax = new Vector2(-48f, -114f);

            var ctrlVLayout = ctrlListObj.AddComponent<VerticalLayoutGroup>();
            ctrlVLayout.spacing = 14f;
            ctrlVLayout.childAlignment = TextAnchor.MiddleCenter;
            ctrlVLayout.childControlWidth = true;
            ctrlVLayout.childControlHeight = true;
            ctrlVLayout.childForceExpandWidth = true;
            ctrlVLayout.childForceExpandHeight = true;

            (string key, string desc)[] controlRows = new[]
            {
                ("W A S D / Flechas", "Moverse"),
                ("Espacio", "Saltar (doble salto con Jet-Boots)"),
                ("F", "Dash"),
                ("R", "Mano con Gancho"),
                ("E", "Mercader / Tienda"),
                ("ESC", "Pausa / Configuración")
            };

            for (int i = 0; i < controlRows.Length; i++)
            {
                CreateControlRow(ctrlListObj.transform, i + 1, controlRows[i].key, controlRows[i].desc, buttonSprite, font);
            }

            Button btnBackCtrl = CreateMenuButton(controlsPanel.transform, "Btn_Volver_Controles", "VOLVER", buttonSprite, font, 250f, 58f, 26f);
            var rtBackCtrl = btnBackCtrl.GetComponent<RectTransform>();
            rtBackCtrl.anchorMin = new Vector2(0.5f, 0f);
            rtBackCtrl.anchorMax = new Vector2(0.5f, 0f);
            rtBackCtrl.pivot = new Vector2(0.5f, 0f);
            rtBackCtrl.anchoredPosition = new Vector2(0f, 28f);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btnBackCtrl.onClick, menuManager.OnBackToMainMenuClicked);

            controlsPanel.SetActive(false);

            // 9. Panel Modal de Configuración (Slider de Volumen)
            GameObject settingsPanel = new GameObject("Settings_Panel");
            settingsPanel.transform.SetParent(canvasMenu.transform, false);
            var rtSet = settingsPanel.AddComponent<RectTransform>();
            rtSet.anchorMin = new Vector2(0.5f, 0.5f);
            rtSet.anchorMax = new Vector2(0.5f, 0.5f);
            rtSet.pivot = new Vector2(0.5f, 0.5f);
            rtSet.anchoredPosition = Vector2.zero;
            rtSet.sizeDelta = new Vector2(720f, 480f);

            var imgSet = settingsPanel.AddComponent<Image>();
            imgSet.sprite = panelSprite;
            imgSet.type = Image.Type.Sliced;
            imgSet.color = new Color(0.92f, 0.96f, 1f, 0.98f);

            GameObject setTitleObj = new GameObject("Title_Configuracion");
            setTitleObj.transform.SetParent(settingsPanel.transform, false);
            var rtSetTitle = setTitleObj.AddComponent<RectTransform>();
            rtSetTitle.anchorMin = new Vector2(0.5f, 1f);
            rtSetTitle.anchorMax = new Vector2(0.5f, 1f);
            rtSetTitle.pivot = new Vector2(0.5f, 1f);
            rtSetTitle.anchoredPosition = new Vector2(0f, -34f);
            rtSetTitle.sizeDelta = new Vector2(620f, 52f);

            var tmpSetTitle = setTitleObj.AddComponent<TextMeshProUGUI>();
            if (titleFont != null) tmpSetTitle.font = titleFont;
            tmpSetTitle.text = "CONFIGURACIÓN";
            tmpSetTitle.fontSize = 30f;
            tmpSetTitle.color = new Color(0.36f, 0.88f, 0.90f); // #5CE1E6
            tmpSetTitle.alignment = TextAlignmentOptions.Center;

            CreateTitleSeparator(settingsPanel.transform, 600f, -96f);

            // Etiqueta Volumen
            GameObject volLabelObj = new GameObject("Label_Volumen");
            volLabelObj.transform.SetParent(settingsPanel.transform, false);
            var rtVolLabel = volLabelObj.AddComponent<RectTransform>();
            rtVolLabel.anchorMin = new Vector2(0.5f, 0.65f);
            rtVolLabel.anchorMax = new Vector2(0.5f, 0.65f);
            rtVolLabel.pivot = new Vector2(0.5f, 0.5f);
            rtVolLabel.anchoredPosition = new Vector2(-150f, 0f);
            rtVolLabel.sizeDelta = new Vector2(280f, 40f);

            var tmpVolLabel = volLabelObj.AddComponent<TextMeshProUGUI>();
            if (font != null) tmpVolLabel.font = font;
            tmpVolLabel.text = "Volumen Maestro:";
            tmpVolLabel.fontSize = 26f;
            tmpVolLabel.fontStyle = FontStyles.Bold;
            tmpVolLabel.color = Color.white;
            tmpVolLabel.alignment = TextAlignmentOptions.Left;

            // Valor de porcentaje
            GameObject volValObj = new GameObject("Value_Volumen");
            volValObj.transform.SetParent(settingsPanel.transform, false);
            var rtVolVal = volValObj.AddComponent<RectTransform>();
            rtVolVal.anchorMin = new Vector2(0.5f, 0.65f);
            rtVolVal.anchorMax = new Vector2(0.5f, 0.65f);
            rtVolVal.pivot = new Vector2(0.5f, 0.5f);
            rtVolVal.anchoredPosition = new Vector2(170f, 0f);
            rtVolVal.sizeDelta = new Vector2(120f, 40f);

            var tmpVolVal = volValObj.AddComponent<TextMeshProUGUI>();
            if (font != null) tmpVolVal.font = font;
            tmpVolVal.text = "100%";
            tmpVolVal.fontSize = 26f;
            tmpVolVal.fontStyle = FontStyles.Bold;
            tmpVolVal.color = new Color(0.35f, 0.95f, 1f);
            tmpVolVal.alignment = TextAlignmentOptions.Right;

            // Slider de Volumen
            GameObject sliderObj = new GameObject("Slider_Volumen");
            sliderObj.transform.SetParent(settingsPanel.transform, false);
            var rtSlider = sliderObj.AddComponent<RectTransform>();
            rtSlider.anchorMin = new Vector2(0.5f, 0.45f);
            rtSlider.anchorMax = new Vector2(0.5f, 0.45f);
            rtSlider.pivot = new Vector2(0.5f, 0.5f);
            rtSlider.anchoredPosition = Vector2.zero;
            rtSlider.sizeDelta = new Vector2(480f, 32f);

            var slider = sliderObj.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;

            // Background del slider
            GameObject sliderBg = new GameObject("Background");
            sliderBg.transform.SetParent(sliderObj.transform, false);
            var rtSliderBg = sliderBg.AddComponent<RectTransform>();
            rtSliderBg.anchorMin = Vector2.zero;
            rtSliderBg.anchorMax = Vector2.one;
            rtSliderBg.offsetMin = Vector2.zero;
            rtSliderBg.offsetMax = Vector2.zero;
            var imgSliderBg = sliderBg.AddComponent<Image>();
            imgSliderBg.sprite = sliderTrackSprite;
            imgSliderBg.type = Image.Type.Sliced;
            imgSliderBg.color = new Color(0.7f, 0.8f, 0.9f);

            // Fill Area
            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform, false);
            var rtFillArea = fillArea.AddComponent<RectTransform>();
            rtFillArea.anchorMin = Vector2.zero;
            rtFillArea.anchorMax = Vector2.one;
            rtFillArea.offsetMin = new Vector2(4f, 4f);
            rtFillArea.offsetMax = new Vector2(-4f, -4f);

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            var rtFill = fill.AddComponent<RectTransform>();
            rtFill.anchorMin = Vector2.zero;
            rtFill.anchorMax = Vector2.one;
            rtFill.offsetMin = Vector2.zero;
            rtFill.offsetMax = Vector2.zero;
            var imgFill = fill.AddComponent<Image>();
            imgFill.sprite = sliderFillSprite;
            imgFill.type = Image.Type.Sliced;
            imgFill.color = new Color(0.12f, 0.65f, 0.95f);

            slider.targetGraphic = imgFill;
            slider.fillRect = rtFill;

            Button btnBackSet = CreateMenuButton(settingsPanel.transform, "Btn_Volver_Config", "VOLVER", buttonSprite, font, 240f, 56f, 24f);
            var rtBackSet = btnBackSet.GetComponent<RectTransform>();
            rtBackSet.anchorMin = new Vector2(0.5f, 0f);
            rtBackSet.anchorMax = new Vector2(0.5f, 0f);
            rtBackSet.pivot = new Vector2(0.5f, 0f);
            rtBackSet.anchoredPosition = new Vector2(0f, 25f);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btnBackSet.onClick, menuManager.OnBackToMainMenuClicked);

            settingsPanel.SetActive(false);

            // 10. Panel de Fundido a Negro (Fade Overlay)
            GameObject fadeObj = new GameObject("Fade_Overlay");
            fadeObj.transform.SetParent(canvasMenu.transform, false);
            var rtFade = fadeObj.AddComponent<RectTransform>();
            rtFade.anchorMin = Vector2.zero;
            rtFade.anchorMax = Vector2.one;
            rtFade.offsetMin = Vector2.zero;
            rtFade.offsetMax = Vector2.zero;

            var imgFade = fadeObj.AddComponent<Image>();
            imgFade.color = Color.black;

            var fadeGroup = fadeObj.AddComponent<CanvasGroup>();
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
            fadeGroup.interactable = false;

            // 11. Asignar referencias al MenuManager
            menuManager.SetupInEditor(
                fadeGroup,
                mainPanel,
                controlsPanel,
                settingsPanel,
                slider,
                tmpVolVal,
                "Nivel1",
                btnLoad
            );

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Peakingu] Escena Menu configurada: fondo con zoom corregido (preserveAspect), modal de Controles con alto contraste centrado en el cuadrado.");
        }

        private static Button CreateMenuButton(
            Transform parent,
            string gameObjectName,
            string buttonText,
            Sprite bgSprite,
            TMP_FontAsset font,
            float width = 340f,
            float height = 65f,
            float fontSize = 28f)
        {
            GameObject btnObj = new GameObject(gameObjectName);
            btnObj.transform.SetParent(parent, false);

            var rt = btnObj.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(width, height);

            var img = btnObj.AddComponent<Image>();
            img.sprite = bgSprite;
            img.type = Image.Type.Sliced;
            img.color = Color.white;

            var btn = btnObj.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.84f, 0.95f, 1f); // #D6F3FF
            colors.pressedColor = new Color(0.60f, 0.86f, 1f);     // #99DBFF
            colors.selectedColor = new Color(0.91f, 0.97f, 1f);    // #E8F8FF
            btn.colors = colors;

            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform, false);
            var rtText = textObj.AddComponent<RectTransform>();
            rtText.anchorMin = Vector2.zero;
            rtText.anchorMax = Vector2.one;
            rtText.offsetMin = new Vector2(12f, 4f);
            rtText.offsetMax = new Vector2(-12f, -4f);

            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = buttonText;
            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = new Color(0.05f, 0.15f, 0.30f); // #0D264D Azul marino profundo
            tmp.alignment = TextAlignmentOptions.Center;

            var shadow = textObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.75f, 0.94f, 1f, 0.65f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);

            return btn;
        }

        private static void CreateTitleSeparator(Transform parent, float width, float topOffsetY)
        {
            GameObject sepObj = new GameObject("Separator_Title");
            sepObj.transform.SetParent(parent, false);
            var rt = sepObj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, topOffsetY);
            rt.sizeDelta = new Vector2(width, 3f);

            var img = sepObj.AddComponent<Image>();
            img.color = new Color(0.36f, 0.88f, 0.90f, 0.65f); // #5CE1E6
        }

        private static void CreateControlRow(Transform parent, int index, string keyLabel, string description, Sprite keycapSprite, TMP_FontAsset font)
        {
            GameObject rowObj = new GameObject($"ControlRow_{index}");
            rowObj.transform.SetParent(parent, false);

            var rowLayout = rowObj.AddComponent<HorizontalLayoutGroup>();
            rowLayout.spacing = 24f;
            rowLayout.childAlignment = TextAnchor.MiddleCenter;
            rowLayout.childControlWidth = true;
            rowLayout.childControlHeight = true;
            rowLayout.childForceExpandWidth = false;
            rowLayout.childForceExpandHeight = false;

            // Columna izquierda: Keycap estilo pixel
            GameObject keycapObj = new GameObject("Keycap");
            keycapObj.transform.SetParent(rowObj.transform, false);
            var leKey = keycapObj.AddComponent<LayoutElement>();
            leKey.preferredWidth = 240f;
            leKey.minWidth = 240f;
            leKey.preferredHeight = 46f;

            var imgKey = keycapObj.AddComponent<Image>();
            if (keycapSprite != null)
            {
                imgKey.sprite = keycapSprite;
                imgKey.type = Image.Type.Sliced;
            }
            imgKey.color = new Color(0.07f, 0.20f, 0.36f, 0.96f); // #13345C

            var outline = keycapObj.AddComponent<Outline>();
            outline.effectColor = new Color(0.36f, 0.88f, 0.90f, 0.9f); // #5CE1E6
            outline.effectDistance = new Vector2(2f, -2f);

            GameObject keyTextObj = new GameObject("Key_Text");
            keyTextObj.transform.SetParent(keycapObj.transform, false);
            var rtKeyText = keyTextObj.AddComponent<RectTransform>();
            rtKeyText.anchorMin = Vector2.zero;
            rtKeyText.anchorMax = Vector2.one;
            rtKeyText.offsetMin = new Vector2(8f, 2f);
            rtKeyText.offsetMax = new Vector2(-8f, -2f);

            var tmpKey = keyTextObj.AddComponent<TextMeshProUGUI>();
            if (font != null) tmpKey.font = font;
            tmpKey.text = keyLabel;
            tmpKey.fontSize = 21f;
            tmpKey.fontStyle = FontStyles.Bold;
            tmpKey.color = new Color(0.36f, 0.88f, 0.90f); // #5CE1E6
            tmpKey.alignment = TextAlignmentOptions.Center;

            // Columna derecha: Descripción alineada a la derecha
            GameObject descObj = new GameObject("Description_Text");
            descObj.transform.SetParent(rowObj.transform, false);
            var leDesc = descObj.AddComponent<LayoutElement>();
            leDesc.flexibleWidth = 1f;
            leDesc.preferredHeight = 46f;

            var tmpDesc = descObj.AddComponent<TextMeshProUGUI>();
            if (font != null) tmpDesc.font = font;
            tmpDesc.text = description;
            tmpDesc.fontSize = 24f;
            tmpDesc.color = new Color(0.95f, 0.98f, 1f); // #F2FAFF
            tmpDesc.alignment = TextAlignmentOptions.MidlineRight;
        }

        [MenuItem("Tools/Peakingu/[OBSOLETO] 12. Ejecutar Configuracion Completa de Peakingu")]
        public static void RunFullPipeline()
        {
            SetupProjectSettings();
            SetupScenesWithURP2D();
            BuildPinguPrefab();
            SetupLevel1EnvironmentAndCamera();
            ConfigureUISprites();
            BuildCoinPrefab();
            BuildHUDPrefab();
            SetupLevel1HUDAndCoins();
            SetupMenuScene();
            SetupMerchantAndShop();
            Peakingu.EditorTools.CaveSceneBuilder.BuildCaveScene();
            Debug.Log("[Peakingu] ¡Pipeline completo de Peakingu ejecutado con éxito total!");
        }

        [MenuItem("Tools/Peakingu/13. Configurar NPC Mercader y Tienda (ShopManager)")]
        public static void SetupMerchantAndShop()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Nivel1.unity", OpenSceneMode.Single);

            var font = Peakingu.EditorTools.PixelFontSetup.GetBodyFont();
            var titleFont = Peakingu.EditorTools.PixelFontSetup.GetTitleFont();
            var buttonBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Button_Menu.png");
            if (buttonBg == null) buttonBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Button_Bg.png");
            var panelBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Panel_Bg.png");

            // 1. Asegurar que GameManager tenga PlayerStats (sin duplicados)
            var gmObj = GameObject.Find("GameManager");
            if (gmObj != null)
            {
                var existingStats = gmObj.GetComponents<PlayerStats>();
                if (existingStats.Length == 0)
                {
                    gmObj.AddComponent<PlayerStats>();
                }
                else if (existingStats.Length > 1)
                {
                    for (int i = 1; i < existingStats.Length; i++)
                    {
                        DestroyImmediate(existingStats[i]);
                    }
                }
            }

            var gmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/GameManager.prefab");
            if (gmPrefab != null)
            {
                var prefabStats = gmPrefab.GetComponents<PlayerStats>();
                if (prefabStats.Length == 0)
                {
                    gmPrefab.AddComponent<PlayerStats>();
                    EditorUtility.SetDirty(gmPrefab);
                }
                else if (prefabStats.Length > 1)
                {
                    for (int i = 1; i < prefabStats.Length; i++)
                    {
                        DestroyImmediate(prefabStats[i], true);
                    }
                    EditorUtility.SetDirty(gmPrefab);
                }
            }

            // 2. Crear / Actualizar Canvas de la Tienda
            var existingShopCanvas = GameObject.Find("Canvas_Shop");
            if (existingShopCanvas != null) DestroyImmediate(existingShopCanvas);

            GameObject shopCanvasObj = new GameObject("Canvas_Shop");
            var shopCanvas = shopCanvasObj.AddComponent<Canvas>();
            shopCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            shopCanvas.sortingOrder = 50;

            var scaler = shopCanvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            shopCanvasObj.AddComponent<GraphicRaycaster>();
            var shopManager = shopCanvasObj.AddComponent<ShopManager>();

            // Panel Modal Centrado
            GameObject shopPanel = new GameObject("Shop_Panel");
            shopPanel.transform.SetParent(shopCanvasObj.transform, false);
            var rtShopPanel = shopPanel.AddComponent<RectTransform>();
            rtShopPanel.anchorMin = new Vector2(0.5f, 0.5f);
            rtShopPanel.anchorMax = new Vector2(0.5f, 0.5f);
            rtShopPanel.pivot = new Vector2(0.5f, 0.5f);
            rtShopPanel.anchoredPosition = Vector2.zero;
            rtShopPanel.sizeDelta = new Vector2(900f, 720f);

            var imgPanel = shopPanel.AddComponent<Image>();
            imgPanel.sprite = panelBg;
            imgPanel.type = Image.Type.Sliced;
            imgPanel.color = new Color(0.9f, 0.95f, 1f, 0.98f);

            // Titulo
            GameObject titleObj = new GameObject("Title_Shop");
            titleObj.transform.SetParent(shopPanel.transform, false);
            var rtTitle = titleObj.AddComponent<RectTransform>();
            rtTitle.anchorMin = new Vector2(0.5f, 1f);
            rtTitle.anchorMax = new Vector2(0.5f, 1f);
            rtTitle.pivot = new Vector2(0.5f, 1f);
            rtTitle.anchoredPosition = new Vector2(0f, -30f);
            rtTitle.sizeDelta = new Vector2(800f, 60f);

            var tmpTitle = titleObj.AddComponent<TextMeshProUGUI>();
            if (titleFont != null) tmpTitle.font = titleFont;
            tmpTitle.text = "TIENDA DEL MERCADER CYBORG";
            tmpTitle.fontSize = 26f;
            tmpTitle.color = new Color(0.36f, 0.88f, 0.90f);
            tmpTitle.alignment = TextAlignmentOptions.Center;

            // Balance
            GameObject balanceObj = new GameObject("Balance_Monedas");
            balanceObj.transform.SetParent(shopPanel.transform, false);
            var rtBalance = balanceObj.AddComponent<RectTransform>();
            rtBalance.anchorMin = new Vector2(0.5f, 1f);
            rtBalance.anchorMax = new Vector2(0.5f, 1f);
            rtBalance.pivot = new Vector2(0.5f, 1f);
            rtBalance.anchoredPosition = new Vector2(0f, -90f);
            rtBalance.sizeDelta = new Vector2(600f, 40f);

            var tmpBalance = balanceObj.AddComponent<TextMeshProUGUI>();
            if (font != null) tmpBalance.font = font;
            tmpBalance.text = "Monedas: 0";
            tmpBalance.fontSize = 28f;
            tmpBalance.fontStyle = FontStyles.Bold;
            tmpBalance.color = new Color(1f, 0.85f, 0.2f);
            tmpBalance.alignment = TextAlignmentOptions.Center;

            // Items Container
            GameObject itemsContainer = new GameObject("Items_Container");
            itemsContainer.transform.SetParent(shopPanel.transform, false);
            var rtItems = itemsContainer.AddComponent<RectTransform>();
            rtItems.anchorMin = new Vector2(0.5f, 0.5f);
            rtItems.anchorMax = new Vector2(0.5f, 0.5f);
            rtItems.pivot = new Vector2(0.5f, 0.5f);
            rtItems.anchoredPosition = new Vector2(0f, -20f);
            rtItems.sizeDelta = new Vector2(820f, 440f);

            var vLayout = itemsContainer.AddComponent<VerticalLayoutGroup>();
            vLayout.spacing = 16f;
            vLayout.childAlignment = TextAnchor.MiddleCenter;
            vLayout.childControlWidth = false;
            vLayout.childControlHeight = false;
            vLayout.childForceExpandWidth = false;
            vLayout.childForceExpandHeight = false;

            // Orden obligatorio: 1. Jet-Boots (25) → 2. Gancho (45) → 3. Hidrodash (45) → 4. Guantes (25)
            var (btnBoots, txtBoots) = CreateShopItemRow(
                itemsContainer.transform, "Item_JetBoots", "1. Propulsores de Salto (Jet-Boots)",
                "Incrementa la altura del salto y otorga Doble Salto en el aire.", ShopManager.PriceJetBoots, buttonBg, font
            );
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btnBoots.onClick, shopManager.BuyJetBoots);

            var (btnHook, txtHook) = CreateShopItemRow(
                itemsContainer.transform, "Item_Gancho", "2. Mano con Gancho Cyborg",
                "Permite anclarse y balancearse en puntos de gancho.", ShopManager.PriceGrapplingHook, buttonBg, font
            );
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btnHook.onClick, shopManager.BuyGrapplingHook);

            var (btnDash, txtDash) = CreateShopItemRow(
                itemsContainer.transform, "Item_Hidrodash", "3. Módulo de Dash Mejorado (Hidrodash)",
                "Reduce el cooldown a 0.4s y aumenta velocidad y alcance del dash.", ShopManager.PriceHydrodash, buttonBg, font
            );
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btnDash.onClick, shopManager.BuyHydrodash);

            var (btnGloves, txtGloves) = CreateShopItemRow(
                itemsContainer.transform, "Item_Guantes", "4. Guantes Antideslizantes",
                "Reduce el derrape en superficies heladas otorgando frenado preciso.", ShopManager.PriceAntiSlipGloves, buttonBg, font
            );
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btnGloves.onClick, shopManager.BuyAntiSlipGloves);

            // Boton Cerrar
            Button btnClose = CreateMenuButton(shopPanel.transform, "Btn_Cerrar_Tienda", "CERRAR TIENDA [ESC]", buttonBg, font, 300f, 55f, 22f);
            var rtClose = btnClose.GetComponent<RectTransform>();
            rtClose.anchorMin = new Vector2(0.5f, 0f);
            rtClose.anchorMax = new Vector2(0.5f, 0f);
            rtClose.pivot = new Vector2(0.5f, 0f);
            rtClose.anchoredPosition = new Vector2(0f, 30f);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btnClose.onClick, shopManager.CloseShop);

            shopManager.SetupInEditor(shopPanel, tmpBalance, btnHook, txtHook, btnBoots, txtBoots, btnGloves, txtGloves, btnDash, txtDash, btnClose);
            shopPanel.SetActive(false);

            // 3. Crear / Configurar NPC Mercader en Nivel 1
            var existingNPC = GameObject.Find("Merchant_NPC");
            if (existingNPC != null) DestroyImmediate(existingNPC);

            GameObject npcObj = new GameObject("Merchant_NPC");
            npcObj.transform.position = new Vector3(12f, 3.8f, 0f);
            npcObj.tag = "Merchant";
            int merchantLayer = LayerMask.NameToLayer("Merchant");
            if (merchantLayer != -1) npcObj.layer = merchantLayer;

            var col = npcObj.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(3.5f, 3.5f);

            var merchantComp = npcObj.AddComponent<MerchantNPC>();

            // Cartel flotante "Presiona E"
            GameObject promptObj = new GameObject("Interact_Prompt");
            promptObj.transform.SetParent(npcObj.transform, false);
            promptObj.transform.localPosition = new Vector3(0f, 2.2f, 0f);

            var tmpPrompt = promptObj.AddComponent<TextMeshPro>();
            if (font != null) tmpPrompt.font = font;
            tmpPrompt.text = "Presiona [E]";
            tmpPrompt.fontSize = 5.5f;
            tmpPrompt.fontStyle = FontStyles.Bold;
            tmpPrompt.color = new Color(0.1f, 0.95f, 1f);
            tmpPrompt.alignment = TextAlignmentOptions.Center;
            tmpPrompt.sortingLayerID = SortingLayer.NameToID("Foreground");
            tmpPrompt.sortingOrder = 10;

            merchantComp.SetupInEditor(promptObj, tmpPrompt);
            promptObj.SetActive(false);

            // Guardar prefabs reutilizables (Canvas_Shop y Merchant autocontenido)
            if (!System.IO.Directory.Exists("Assets/Prefabs")) System.IO.Directory.CreateDirectory("Assets/Prefabs");
            PrefabUtility.SaveAsPrefabAsset(shopCanvasObj, "Assets/Prefabs/Canvas_Shop.prefab");

            GameObject merchantPrefabTemp = Object.Instantiate(npcObj);
            merchantPrefabTemp.name = "Merchant";
            var embeddedCanvas = Object.Instantiate(shopCanvasObj, merchantPrefabTemp.transform);
            embeddedCanvas.name = "Canvas_Shop";
            PrefabUtility.SaveAsPrefabAsset(merchantPrefabTemp, "Assets/Prefabs/Merchant.prefab");
            Object.DestroyImmediate(merchantPrefabTemp);

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Peakingu] NPC Mercader ('Presiona E'), ShopManager y PlayerStats configurados exitosamente en Nivel 1.");
        }

        private static (Button btn, TextMeshProUGUI txt) CreateShopItemRow(
            Transform parent,
            string rowName,
            string itemName,
            string description,
            int cost,
            Sprite btnSprite,
            TMP_FontAsset font)
        {
            GameObject rowObj = new GameObject(rowName);
            rowObj.transform.SetParent(parent, false);

            var rtRow = rowObj.AddComponent<RectTransform>();
            rtRow.sizeDelta = new Vector2(800f, 85f);

            var imgRow = rowObj.AddComponent<Image>();
            imgRow.color = new Color(0.1f, 0.18f, 0.3f, 0.5f);

            GameObject infoObj = new GameObject("Info");
            infoObj.transform.SetParent(rowObj.transform, false);
            var rtInfo = infoObj.AddComponent<RectTransform>();
            rtInfo.anchorMin = new Vector2(0f, 0.5f);
            rtInfo.anchorMax = new Vector2(0.68f, 0.5f);
            rtInfo.pivot = new Vector2(0f, 0.5f);
            rtInfo.anchoredPosition = new Vector2(20f, 0f);
            rtInfo.sizeDelta = new Vector2(0f, 75f);

            var tmpInfo = infoObj.AddComponent<TextMeshProUGUI>();
            if (font != null) tmpInfo.font = font;
            tmpInfo.text = $"<b>{itemName}</b>\n<size=18><color=#b0c8dc>{description}</color></size>";
            tmpInfo.fontSize = 22f;
            tmpInfo.color = Color.white;
            tmpInfo.alignment = TextAlignmentOptions.MidlineLeft;

            Button btn = CreateMenuButton(rowObj.transform, "Btn_Buy", $"{cost} Monedas", btnSprite, font, 220f, 52f, 20f);
            var rtBtn = btn.GetComponent<RectTransform>();
            rtBtn.anchorMin = new Vector2(1f, 0.5f);
            rtBtn.anchorMax = new Vector2(1f, 0.5f);
            rtBtn.pivot = new Vector2(1f, 0.5f);
            rtBtn.anchoredPosition = new Vector2(-15f, 0f);

            var txtBtn = btn.GetComponentInChildren<TextMeshProUGUI>();
            return (btn, txtBtn);
        }
    }
}
#endif
