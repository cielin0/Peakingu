using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.Cinemachine;

namespace Peakingu.EditorTools
{
    public static class SummitSceneBuilder
    {
        // ─────────────────────────── Rutas de Assets ───────────────────────────
        private const string SCENE_PATH = "Assets/Scenes/Nivel5.unity";
        private const string LEVEL_DATA_PATH = "Assets/Resources/Levels/Level_5.asset";
        private const string TILES_DIR = "Assets/Tilemaps/Tiles";
        private const string ICE_TILE_PATH = "Assets/Tilemaps/Ice_RandomTile.asset";
        private const string ICE_PHYSICS_MAT_PATH = "Assets/Physics/Ice_Material2D.physicsMaterial2D";
        private const string COIN_PREFAB_PATH = "Assets/Prefabs/Coin.prefab";
        private const string CHECKPOINT_PREFAB_PATH = "Assets/Prefabs/Checkpoint.prefab";
        private const string GRAPPLE_PREFAB_PATH = "Assets/Prefabs/GrapplePoint.prefab";
        private const string GOAL_PREFAB_PATH = "Assets/Prefabs/LevelGoal.prefab";
        private const string COIN_SECRET_PREFAB_PATH = "Assets/Prefabs/Coin_Secret.prefab";
        private const string MERCHANT_PREFAB_PATH = "Assets/Prefabs/Merchant.prefab";
        private const string CARTEL_PREFAB_PATH = "Assets/Prefabs/Cartel.prefab";
        private const string CIMA_BG_PATH = "Assets/Sprites/Clean/Background/cima.png";
        private const string CASA_SPRITE_PATH = "Assets/Sprites/Clean/Decor/casa.png";

        // ─────────────────────────── Constantes de Altura y Límites ───────────────────────────
        private const int BASE_GROUND_X_MIN = -14;
        private const int BASE_GROUND_X_MAX = 16;
        private const int BASE_GROUND_Y_TOP = -3; // Superficie en Y = -2.0
        private const float BASE_SURFACE_Y = -2.0f;

        private const int SUMMIT_X_MIN = 0;
        private const int SUMMIT_X_MAX = 12;
        private const int SUMMIT_Y_TOP = 67;      // Superficie en Y = 68.0 (Ascenso total: 70 unidades)
        private const float SUMMIT_SURFACE_Y = 68.0f;

        private static readonly Vector3 PLAYER_SPAWN_POS = new Vector3(-10f, -1.0f, 0f);
        private static readonly Vector3 MERCHANT_POS = new Vector3(-4.0f, -2.0f, 0f);
        private static readonly Vector3 KILLZONE_POS = new Vector3(6f, -12f, 0f);
        private static readonly Vector2 KILLZONE_SIZE = new Vector2(140f, 4f);

        private const float CONFINER_MIN_X = -20f;
        private const float CONFINER_MAX_X = 32f;
        private const float CONFINER_MIN_Y = -6f;
        private const float CONFINER_MAX_Y = 76f;

        // ─────────────────────────── Fondo y Casa en la Cima ───────────────────────────
        private static readonly Color SKY_TOP_COLOR = new Color(0.055f, 0.141f, 0.294f, 1f); // RGB (14, 36, 75)
        private static readonly Vector3 BG_START_POS = new Vector3(4f, 3.0f, 5f);
        private static readonly Vector3 BG_SCALE = new Vector3(1.6f, 1.6f, 1f);
        private const float BG_PARALLAX_X = 0.12f;
        private const float BG_PARALLAX_Y = 0.90f;

        private static readonly Vector3 CASA_POS = new Vector3(8.5f, SUMMIT_SURFACE_Y, 0f);
        private static readonly Vector3 GOAL_POS = new Vector3(6.2f, SUMMIT_SURFACE_Y + 1.45f, 0f);

        // ─────────────────────────── Checkpoints (5 repartidos tras cada desafío) ───────────────────────────
        private static readonly Vector3[] CHECKPOINT_POSITIONS =
        {
            new Vector3(17.5f, 16.95f, 0f), // CP1: Tras Tramo 1 (Hidrodash + Jet-Boots)
            new Vector3(-5.5f, 25.95f, 0f), // CP2: Tras cornisas de hielo iniciales
            new Vector3(-8.5f, 38.95f, 0f), // CP3: Tras combinación Gancho + Hielo
            new Vector3( 9.0f, 52.95f, 0f), // CP4: Mitad Cresta Combinada
            new Vector3(-2.5f, 61.95f, 0f), // CP5: Recta final hacia la cima
        };

        // ─────────────────────────── GrapplePoints (10 en ruta principal + exterior) ───────────────────────────
        private static readonly Vector3[] GRAPPLE_POSITIONS =
        {
            new Vector3( 7.5f, 32.0f, 0f),
            new Vector3(-2.0f, 41.0f, 0f),
            new Vector3( 4.5f, 47.0f, 0f),
            new Vector3( 2.0f, 51.0f, 0f),
            new Vector3(12.0f, 57.5f, 0f),
            new Vector3( 5.5f, 60.5f, 0f),
            new Vector3(11.0f, 67.5f, 0f),
            // Ruta alternativa exterior
            new Vector3(21.0f, 20.5f, 0f),
            new Vector3(24.5f, 38.5f, 0f),
            new Vector3(21.5f, 51.5f, 0f),
        };

        // ─────────────────────────── Plataformas del Ascenso ───────────────────────────
        private struct PlatformDef
        {
            public int xStart;
            public int xEnd;
            public int yTop;
            public bool isIce;
        }

        private static readonly PlatformDef[] PLATFORMS =
        {
            // Tramo 1: Jet-Boots + Hidrodash (hueco 10u en x=2..11 y x=5..14)
            new PlatformDef { xStart =  -4, xEnd =  1, yTop =  0, isIce = false }, // Sup 1 (+3.0u Jet-Boots)
            new PlatformDef { xStart =  12, xEnd = 16, yTop =  0, isIce = false }, // Sup 1 (Hidrodash 10u)
            new PlatformDef { xStart =   6, xEnd = 10, yTop =  4, isIce = false }, // Sup 5 (+4.0u Jet-Boots)
            new PlatformDef { xStart =  -2, xEnd =  3, yTop =  7, isIce = false }, // Sup 8
            new PlatformDef { xStart = -10, xEnd = -5, yTop = 10, isIce = false }, // Sup 11
            new PlatformDef { xStart =  -2, xEnd =  4, yTop = 13, isIce = false }, // Sup 14
            new PlatformDef { xStart =  15, xEnd = 20, yTop = 15, isIce = false }, // Sup 16 (CP1, Hidrodash 10u)

            // Tramo 2: Cornisas de Hielo + Gancho
            new PlatformDef { xStart =   9, xEnd = 13, yTop = 18, isIce = true  }, // Sup 19
            new PlatformDef { xStart =   1, xEnd =  5, yTop = 21, isIce = true  }, // Sup 22
            new PlatformDef { xStart =  -8, xEnd = -3, yTop = 24, isIce = false }, // Sup 25 (CP2)
            new PlatformDef { xStart =  -1, xEnd =  3, yTop = 27, isIce = true  }, // Sup 28
            new PlatformDef { xStart =  11, xEnd = 15, yTop = 30, isIce = false }, // Sup 31
            new PlatformDef { xStart =   3, xEnd =  7, yTop = 34, isIce = false }, // Sup 35 (+4.0u Jet-Boots)
            new PlatformDef { xStart = -11, xEnd = -6, yTop = 37, isIce = false }, // Sup 38 (CP3)

            // Tramo 3: Cresta Combinada (Gancho + Hidrodash + Hielo)
            new PlatformDef { xStart =  -2, xEnd =  2, yTop = 40, isIce = true  }, // Sup 41
            new PlatformDef { xStart =   7, xEnd = 12, yTop = 43, isIce = false }, // Sup 44
            new PlatformDef { xStart =  -2, xEnd =  3, yTop = 47, isIce = false }, // Sup 48 (+4.0u Jet-Boots)
            new PlatformDef { xStart =   6, xEnd = 12, yTop = 51, isIce = false }, // Sup 52 (CP4)
            new PlatformDef { xStart =  14, xEnd = 18, yTop = 54, isIce = true  }, // Sup 55
            new PlatformDef { xStart =   7, xEnd = 11, yTop = 57, isIce = false }, // Sup 58
            new PlatformDef { xStart =  -5, xEnd =  0, yTop = 60, isIce = false }, // Sup 61 (CP5)
            new PlatformDef { xStart =   3, xEnd =  8, yTop = 63, isIce = true  }, // Sup 64

            // Ruta alternativa exterior (arriesgada, derecha x=22..26)
            new PlatformDef { xStart =  22, xEnd = 25, yTop = 22, isIce = false }, // Sup 23
            new PlatformDef { xStart =  23, xEnd = 26, yTop = 32, isIce = true  }, // Sup 33
            new PlatformDef { xStart =  22, xEnd = 25, yTop = 44, isIce = false }, // Sup 45
        };

        // ─────────────────────────── 50 Monedas Normales ───────────────────────────
        private static readonly Vector3[] COIN_POSITIONS =
        {
            new Vector3(-7.0f, -1.2f, 0f),
            new Vector3(-2.0f,  1.8f, 0f),
            new Vector3( 0.5f,  1.8f, 0f),
            new Vector3( 4.0f,  2.4f, 0f),
            new Vector3( 6.5f,  2.6f, 0f),
            new Vector3( 9.0f,  2.4f, 0f),
            new Vector3(13.5f,  1.8f, 0f),
            new Vector3(15.0f,  1.8f, 0f),
            new Vector3( 8.0f,  5.8f, 0f),
            new Vector3( 0.5f,  8.8f, 0f),

            new Vector3(-7.5f, 11.8f, 0f),
            new Vector3( 1.0f, 14.8f, 0f),
            new Vector3( 6.5f, 16.2f, 0f),
            new Vector3( 9.5f, 16.6f, 0f),
            new Vector3(12.5f, 16.2f, 0f),
            new Vector3(16.0f, 16.8f, 0f),
            new Vector3(11.0f, 19.8f, 0f),
            new Vector3( 3.0f, 22.8f, 0f),
            new Vector3(-4.0f, 25.8f, 0f),
            new Vector3( 1.0f, 28.8f, 0f),

            new Vector3( 5.0f, 30.8f, 0f),
            new Vector3( 8.5f, 31.2f, 0f),
            new Vector3(13.0f, 31.8f, 0f),
            new Vector3( 5.0f, 35.8f, 0f),
            new Vector3(-2.0f, 37.8f, 0f),
            new Vector3(-7.0f, 38.8f, 0f),
            new Vector3( 0.0f, 41.8f, 0f),
            new Vector3( 4.5f, 44.5f, 0f),
            new Vector3( 9.5f, 44.8f, 0f),
            new Vector3( 4.5f, 48.0f, 0f),

            new Vector3( 0.5f, 48.8f, 0f),
            new Vector3( 3.5f, 51.0f, 0f),
            new Vector3( 7.5f, 52.8f, 0f),
            new Vector3(11.0f, 52.8f, 0f),
            new Vector3(16.0f, 55.8f, 0f),
            new Vector3(12.5f, 56.8f, 0f),
            new Vector3( 9.0f, 58.8f, 0f),
            new Vector3( 4.5f, 59.8f, 0f),
            new Vector3(-1.0f, 61.8f, 0f),
            new Vector3(-4.0f, 61.8f, 0f),

            new Vector3( 1.5f, 64.5f, 0f),
            new Vector3( 5.5f, 64.8f, 0f),
            new Vector3( 7.5f, 64.8f, 0f),
            new Vector3(10.0f, 68.8f, 0f),
            new Vector3(11.5f, 68.8f, 0f),
            new Vector3( 9.5f, 68.8f, 0f),
            new Vector3( 4.0f, 68.8f, 0f),
            new Vector3( 2.0f, 68.8f, 0f),
            new Vector3( 0.5f, 68.8f, 0f),
            new Vector3(-6.0f, 25.8f, 0f),
        };

        // ─────────────────────────── 5 Monedas Secretas (25 valor total) en ruta exterior ───────────────────────────
        private static readonly Vector3[] SECRET_COIN_POSITIONS =
        {
            new Vector3(23.5f, 24.2f, 0f),
            new Vector3(24.5f, 34.2f, 0f),
            new Vector3(24.5f, 39.8f, 0f),
            new Vector3(23.5f, 46.2f, 0f),
            new Vector3(20.5f, 54.0f, 0f),
        };

        private static readonly string[] SUELO_NAMES =
        {
            "suelo_esq_sup_izq", "suelo_borde_sup", "suelo_esq_sup_der",
            "suelo_borde_izq",   "suelo_relleno",   "suelo_borde_der",
            "suelo_esq_inf_izq", "suelo_borde_inf", "suelo_esq_inf_der"
        };

        [MenuItem("Tools/Peakingu/Construir Nivel 5 Cima")]
        public static void BuildSummitScene()
        {
            try
            {
                if (!File.Exists(SCENE_PATH))
                {
                    Debug.LogError($"[SummitSceneBuilder] No existe la escena: {SCENE_PATH}");
                    return;
                }

                var scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);

                // 1. Limpiar objetos de Nivel1 que no pertenecen a la Cima
                RemoveUnusedNivel1Objects();

                // 2. Configurar Pingu, KillZone y Scene Root
                SetupSceneMetadataAndPlayer();

                // 3. Reconstruir Tilemaps (Ground + Ice + Decoration)
                BuildTilemaps();

                // 4. Instanciar Mercader, 5 Checkpoints, 50 Monedas, 5 Secretas y 10 GrapplePoints
                BuildMerchant();
                BuildCheckpoints();
                BuildCoins();
                BuildGrapplePoints();

                // 5. Configurar Cámara, Confiner y Fondo con Parallax
                SetupCameraAndParallaxBackground();

                // 6. Configurar Meseta de la Cima: Casa + LevelGoal (Level_5.asset)
                BuildSummitHouseAndGoal();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();

                Debug.Log("[SummitSceneBuilder] SUCCESS: Nivel 5 'Cima Peakingu' construido (ascenso 70u, 3 Checkpoints, 25 Monedas, 6 GrapplePoints, Casa y LevelGoal).");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[SummitSceneBuilder] Error al construir Nivel 5: {ex}");
            }
        }

        private static void RemoveUnusedNivel1Objects()
        {
            string[] toRemove = { "Merchant_NPC", "Canvas_Shop", "Background_Mountains", "Background_Cima", "Coins_Container", "Checkpoints_Container", "GrapplePoints_Container", "Casa_Cima" };
            foreach (var name in toRemove)
            {
                var obj = GameObject.Find(name);
                if (obj != null) Object.DestroyImmediate(obj);
            }
            foreach (var m in Object.FindObjectsByType<MerchantNPC>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(m.gameObject);
            }

            // Eliminar checkpoints y metas previos sueltos
            foreach (var cp in Object.FindObjectsByType<Checkpoint>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(cp.gameObject);
            }
            foreach (var goal in Object.FindObjectsByType<LevelGoal>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(goal.gameObject);
            }
            foreach (var gp in Object.FindObjectsByType<GrapplePoint>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(gp.gameObject);
            }
            foreach (var coin in Object.FindObjectsByType<Coin>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(coin.gameObject);
            }
        }

        private static void SetupSceneMetadataAndPlayer()
        {
            var oldRoot = GameObject.Find("[Scene] Nivel 1");
            if (oldRoot != null) oldRoot.name = "[Scene] Nivel 5: Cima Peakingu";

            var player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                player.transform.position = PLAYER_SPAWN_POS;
                EditorUtility.SetDirty(player);
            }

            var killZone = GameObject.Find("KillZone");
            if (killZone != null)
            {
                killZone.transform.position = KILLZONE_POS;
                var box = killZone.GetComponent<BoxCollider2D>();
                if (box != null) box.size = KILLZONE_SIZE;
                EditorUtility.SetDirty(killZone);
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

            // Base nevada inicial y meseta de la cima en Ground
            if (tmGround != null)
            {
                Build2RowPlatform(tmGround, sueloTiles, BASE_GROUND_X_MIN, BASE_GROUND_X_MAX, BASE_GROUND_Y_TOP);
                Build2RowPlatform(tmGround, sueloTiles, SUMMIT_X_MIN, SUMMIT_X_MAX, SUMMIT_Y_TOP);
            }

            // Plataformas del ascenso
            foreach (var p in PLATFORMS)
            {
                if (p.isIce && tmIce != null && iceTile != null)
                {
                    for (int x = p.xStart; x <= p.xEnd; x++)
                    {
                        tmIce.SetTile(new Vector3Int(x, p.yTop, 0), iceTile);
                        tmIce.SetTile(new Vector3Int(x, p.yTop - 1, 0), iceTile);
                    }
                }
                else if (tmGround != null)
                {
                    Build2RowPlatform(tmGround, sueloTiles, p.xStart, p.xEnd, p.yTop);
                }
            }

            // Decoración ligera en la base y en la meseta final
            if (tmDecor != null)
            {
                var pino1 = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Tilemaps/Tiles/Decor/pino_01.asset");
                var pino2 = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Tilemaps/Tiles/Decor/pino_02.asset");
                var roca1 = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Tilemaps/Tiles/Decor/roca_01.asset");
                if (pino1 != null) tmDecor.SetTile(new Vector3Int(-13, -2, 0), pino1);
                if (roca1 != null) tmDecor.SetTile(new Vector3Int(13, -2, 0), roca1);
                if (pino2 != null) tmDecor.SetTile(new Vector3Int(2, 68, 0), pino2);
                EditorUtility.SetDirty(tmDecor);
            }

            // Asegurar PhysicsMaterial2D resbaladizo y regenerar geometría de colisión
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

        private static void BuildCheckpoints()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CHECKPOINT_PREFAB_PATH);
            if (prefab == null) return;

            var container = new GameObject("Checkpoints_Container");
            for (int i = 0; i < CHECKPOINT_POSITIONS.Length; i++)
            {
                var cp = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
                cp.name = $"Checkpoint_{i + 1}";
                cp.transform.position = CHECKPOINT_POSITIONS[i];
                cp.transform.localScale = Vector3.one;
            }
        }

        private static void BuildMerchant()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(MERCHANT_PREFAB_PATH);
            if (prefab == null) return;

            var m = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            m.name = "Merchant_NPC";
            m.transform.position = MERCHANT_POS;
        }

        private static void BuildCoins()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(COIN_PREFAB_PATH);
            var secretPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(COIN_SECRET_PREFAB_PATH);

            var container = new GameObject("Coins_Container");
            if (prefab != null)
            {
                for (int i = 0; i < COIN_POSITIONS.Length; i++)
                {
                    var coin = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
                    coin.name = $"Coin_{i + 1}";
                    coin.transform.position = COIN_POSITIONS[i];
                }
            }

            if (secretPrefab != null)
            {
                for (int i = 0; i < SECRET_COIN_POSITIONS.Length; i++)
                {
                    var s = (GameObject)PrefabUtility.InstantiatePrefab(secretPrefab, container.transform);
                    s.name = $"Coin_Secret_{i + 1}";
                    s.transform.position = SECRET_COIN_POSITIONS[i];
                }
            }
        }

        private static void BuildGrapplePoints()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(GRAPPLE_PREFAB_PATH);
            if (prefab == null) return;

            var container = new GameObject("GrapplePoints_Container");
            for (int i = 0; i < GRAPPLE_POSITIONS.Length; i++)
            {
                var gp = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
                gp.name = $"GrapplePoint_{i + 1}";
                gp.transform.position = GRAPPLE_POSITIONS[i];
            }
        }

        private static void SetupCameraAndParallaxBackground()
        {
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.clearFlags = CameraClearFlags.SolidColor;
                mainCam.backgroundColor = SKY_TOP_COLOR;
                EditorUtility.SetDirty(mainCam);
            }

            var confinerObj = GameObject.Find("CameraConfiner_Level1") ?? GameObject.Find("CameraConfiner");
            if (confinerObj != null)
            {
                var poly = confinerObj.GetComponent<PolygonCollider2D>();
                if (poly != null)
                {
                    poly.points = new[]
                    {
                        new Vector2(CONFINER_MIN_X, CONFINER_MIN_Y),
                        new Vector2(CONFINER_MAX_X, CONFINER_MIN_Y),
                        new Vector2(CONFINER_MAX_X, CONFINER_MAX_Y),
                        new Vector2(CONFINER_MIN_X, CONFINER_MAX_Y)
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

            var cimaSprite = AssetDatabase.LoadAssetAtPath<Sprite>(CIMA_BG_PATH);
            var bgObj = new GameObject("Background_Cima");
            bgObj.transform.position = BG_START_POS;
            bgObj.transform.localScale = BG_SCALE;

            var sr = bgObj.AddComponent<SpriteRenderer>();
            sr.sprite = cimaSprite;
            sr.sortingLayerName = "Background";
            sr.sortingOrder = 0;

            var parallax = bgObj.AddComponent<ParallaxBackground>();
            parallax.Configure(BG_PARALLAX_X, BG_PARALLAX_Y, mainCam != null ? mainCam.transform : null);
        }

        private static void BuildSummitHouseAndGoal()
        {
            var casaSprite = AssetDatabase.LoadAssetAtPath<Sprite>(CASA_SPRITE_PATH);
            var casaObj = new GameObject("Casa_Cima");
            casaObj.transform.position = CASA_POS;

            var sr = casaObj.AddComponent<SpriteRenderer>();
            sr.sprite = casaSprite;
            sr.sortingLayerName = "Environment";
            sr.sortingOrder = 2;

            var goalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(GOAL_PREFAB_PATH);
            var level5Data = AssetDatabase.LoadAssetAtPath<LevelData>(LEVEL_DATA_PATH);
            if (goalPrefab != null)
            {
                var goalObj = (GameObject)PrefabUtility.InstantiatePrefab(goalPrefab);
                goalObj.name = "LevelGoal_CimaPeakingu";
                goalObj.transform.position = GOAL_POS;

                var goal = goalObj.GetComponent<LevelGoal>();
                if (goal != null) goal.Configure(level5Data);
            }
        }
    }
}
