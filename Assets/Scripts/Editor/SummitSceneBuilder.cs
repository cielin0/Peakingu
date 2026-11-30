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
        public static readonly ChallengeSpec[] MandatoryChallenges =
        {
            new ChallengeSpec
            {
                name = "Piso 1 (Base): Saliente Jet-Boots + Dash",
                type = ChallengeType.EscalonVertical,
                xStart = 8f, xEnd = 15f, yStart = -2f, yEnd = 16f,
                size = 7.0f,
                requiredMechanic = "Jet-Boots + Dash",
                theoreticalMaxReach = 9.44f
            },
            new ChallengeSpec
            {
                name = "Piso 2 (Gancho vertical): Zigzag 14.0u",
                type = ChallengeType.SeccionGanchoVertical,
                xStart = -10f, xEnd = 15f, yStart = 16f, yEnd = 30f,
                size = 14.0f,
                requiredMechanic = "Mano con Gancho (3 anclajes + jumpReleaseBoost)",
                theoreticalMaxReach = 15.0f
            },
            new ChallengeSpec
            {
                name = "Piso 3 (Hielo y estalactitas): Doble Hidrodash 19.0u",
                type = ChallengeType.HuecoHorizontal,
                xStart = 0f, xEnd = 19f, yStart = 37f, yEnd = 40f,
                size = 19.0f,
                requiredMechanic = "Hidrodash (2 dashes) + Hielo",
                theoreticalMaxReach = 20.5f
            },
            new ChallengeSpec
            {
                name = "Piso 4 (Pared de combos): Combo 20.0u sin descanso",
                type = ChallengeType.SeccionGanchoHorizontal,
                xStart = -4f, xEnd = 16f, yStart = 51f, yEnd = 60f,
                size = 20.0f,
                requiredMechanic = "Doble salto + Gancho + Dash + Doble salto",
                theoreticalMaxReach = 22.0f
            },
            new ChallengeSpec
            {
                name = "Piso 5 (Cumbre): Subida final + salto preciso",
                type = ChallengeType.EscalonVertical,
                xStart = -9f, xEnd = 18f, yStart = 75.5f, yEnd = 82f,
                size = 8.5f,
                requiredMechanic = "Gancho + Doble salto + Hidrodash",
                theoreticalMaxReach = 9.44f
            }
        };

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
        private const string STALACTITE_PREFAB_PATH = "Assets/Prefabs/Stalactite.prefab";
        private const string CIMA_BG_PATH = "Assets/Sprites/Clean/Background/cima.png";
        private const string CASA_SPRITE_PATH = "Assets/Sprites/Clean/Decor/casa.png";

        // ─────────────────────────── Constantes de Altura (84u ascenso) ───────────────────────────
        private const int BASE_GROUND_X_MIN = -14;
        private const int BASE_GROUND_X_MAX = 8;
        private const int BASE_GROUND_Y_TOP = -3; // Superficie en Y = -2.0

        private const int SUMMIT_X_MIN = 0;
        private const int SUMMIT_X_MAX = 12;
        private const int SUMMIT_Y_TOP = 81;      // Superficie en Y = 82.0 (Ascenso total: 84 unidades)
        private const float SUMMIT_SURFACE_Y = 82.0f;

        private static readonly Vector3 PLAYER_SPAWN_POS = new Vector3(-10f, -1.0f, 0f);
        private static readonly Vector3 MERCHANT_POS = new Vector3(-4.0f, -2.0f, 0f);
        private static readonly Vector3 KILLZONE_POS = new Vector3(8f, -12f, 0f);
        private static readonly Vector2 KILLZONE_SIZE = new Vector2(160f, 4f);

        private const float CONFINER_MIN_X = -20f;
        private const float CONFINER_MAX_X = 34f;
        private const float CONFINER_MIN_Y = -6f;
        private const float CONFINER_MAX_Y = 90f;

        // ─────────────────────────── Fondo y Casa en la Cima ───────────────────────────
        private static readonly Color SKY_TOP_COLOR = new Color(0.055f, 0.141f, 0.294f, 1f);
        private static readonly Vector3 BG_START_POS = new Vector3(7f, 4.0f, 5f);
        private static readonly Vector3 BG_SCALE = new Vector3(1.65f, 1.65f, 1f);
        private const float BG_PARALLAX_X = 0.25f;
        private const float BG_PARALLAX_Y = 0.92f;

        private static readonly Vector3 CASA_POS = new Vector3(8.5f, SUMMIT_SURFACE_Y, 0f);
        private static readonly Vector3 GOAL_POS = new Vector3(6.2f, SUMMIT_SURFACE_Y + 1.45f, 0f);

        // ─────────────────────────── Checkpoints (6 repartidos tras cada piso) ───────────────────────────
        private static readonly Vector3[] CHECKPOINT_POSITIONS =
        {
            new Vector3(-7.0f, 16.95f, 0f), // CP1: Fin Piso 1 (Base)
            new Vector3(12.0f, 30.95f, 0f), // CP2: Fin Piso 2 (Gancho vertical 14u)
            new Vector3(14.0f, 44.95f, 0f), // CP3: Fin Piso 3 (Hielo + Doble Hidrodash 19u)
            new Vector3( 6.0f, 48.95f, 0f), // CP4: Antes de Piso 4 (Pared de combos, 8.9u de CP3)
            new Vector3(-1.5f, 62.95f, 0f), // CP5: Tras Piso 4 (15.9u de CP4)
            new Vector3(15.0f, 72.95f, 0f), // CP6: En Piso 5 antes del salto final (19.3u de CP5)
        };

        // ─────────────────────────── GrapplePoints (10 en ruta principal + exterior) ───────────────────────────
        private static readonly Vector3[] GRAPPLE_POSITIONS =
        {
            // Piso 2: Gancho vertical en zigzag (3)
            new Vector3(-1.0f, 22.0f, 0f),
            new Vector3( 6.0f, 27.5f, 0f),
            new Vector3(12.0f, 33.5f, 0f),

            // Piso 4: Pared de combos (2)
            new Vector3( 5.0f, 58.0f, 0f),
            new Vector3(11.0f, 61.0f, 0f),

            // Piso 5: Cumbre (2)
            new Vector3(13.0f, 71.5f, 0f),
            new Vector3( 9.0f, 77.5f, 0f),

            // Ruta alternativa exterior derecha (3)
            new Vector3(21.0f, 25.0f, 0f),
            new Vector3(24.5f, 46.5f, 0f),
            new Vector3(22.5f, 65.5f, 0f),
        };

        private struct PlatformDef
        {
            public int xStart;
            public int xEnd;
            public int yTop;
            public bool isIce;
        }

        private static readonly PlatformDef[] PLATFORMS =
        {
            // Piso 1: Base (0..15)
            new PlatformDef { xStart =  11, xEnd = 15, yTop =  4, isIce = false }, // sup 5 (+7u)
            new PlatformDef { xStart =  -2, xEnd =  3, yTop = 10, isIce = false }, // sup 11 (+6u)
            new PlatformDef { xStart = -10, xEnd = -4, yTop = 15, isIce = false }, // sup 16 (CP1)

            // Piso 2: Gancho vertical (15..30)
            new PlatformDef { xStart =   2, xEnd =  5, yTop = 22, isIce = false }, // sup 23
            new PlatformDef { xStart =   9, xEnd = 15, yTop = 29, isIce = false }, // sup 30 (CP2)

            // Piso 3: Hielo estrecho + estalactitas + Doble Hidrodash 19u (30..45)
            new PlatformDef { xStart =   2, xEnd =  4, yTop = 33, isIce = true  }, // sup 34 (3u estrecha)
            new PlatformDef { xStart =  -5, xEnd = -1, yTop = 37, isIce = false }, // sup 38 (despegue firme)
            new PlatformDef { xStart =  19, xEnd = 22, yTop = 37, isIce = true  }, // sup 38 (aterrizaje 4u tras 19u!)
            new PlatformDef { xStart =  12, xEnd = 16, yTop = 43, isIce = false }, // sup 44 (CP3)
            // Techo soporte para estalactitas del Piso 3
            new PlatformDef { xStart =   1, xEnd =  5, yTop = 44, isIce = false },
            new PlatformDef { xStart =  18, xEnd = 22, yTop = 44, isIce = false },

            // Piso 4: Pared de combos (45..62)
            new PlatformDef { xStart =   4, xEnd =  8, yTop = 48, isIce = false }, // sup 49 (CP4)
            new PlatformDef { xStart =  -3, xEnd =  0, yTop = 53, isIce = false }, // sup 54
            new PlatformDef { xStart =  -4, xEnd =  1, yTop = 61, isIce = false }, // sup 62 (CP5)

            // Piso 5: Cumbre (62..82)
            new PlatformDef { xStart =   5, xEnd =  9, yTop = 66, isIce = true  }, // sup 67
            new PlatformDef { xStart =  14, xEnd = 18, yTop = 71, isIce = false }, // sup 72 (CP6)
            new PlatformDef { xStart =  -9, xEnd = -5, yTop = 76, isIce = false }, // sup 77 (salto precisión a cima)

            // Ruta alternativa exterior derecha (22..26)
            new PlatformDef { xStart =  22, xEnd = 25, yTop = 26, isIce = false }, // sup 27
            new PlatformDef { xStart =  23, xEnd = 26, yTop = 50, isIce = true  }, // sup 51
            new PlatformDef { xStart =  21, xEnd = 24, yTop = 68, isIce = false }, // sup 69
        };

        // ─────────────────────────── 50 Monedas Normales ───────────────────────────
        private static readonly Vector3[] COIN_POSITIONS =
        {
            // Piso 1 (10)
            new Vector3(-7.0f, -1.2f, 0f),
            new Vector3( 1.0f, -1.2f, 0f),
            new Vector3( 6.0f,  1.5f, 0f),
            new Vector3(12.0f,  5.8f, 0f),
            new Vector3(14.0f,  5.8f, 0f),
            new Vector3( 6.0f,  9.5f, 0f),
            new Vector3( 0.0f, 11.8f, 0f),
            new Vector3( 2.0f, 11.8f, 0f),
            new Vector3(-5.0f, 16.8f, 0f),
            new Vector3(-9.0f, 16.8f, 0f),

            // Piso 2 (8)
            new Vector3(-3.0f, 19.5f, 0f),
            new Vector3( 0.0f, 21.0f, 0f),
            new Vector3( 3.5f, 23.8f, 0f),
            new Vector3( 5.0f, 26.0f, 0f),
            new Vector3( 8.0f, 29.0f, 0f),
            new Vector3(10.0f, 30.8f, 0f),
            new Vector3(13.5f, 30.8f, 0f),
            new Vector3( 7.0f, 32.8f, 0f),

            // Piso 3: Hielo + Doble Hidrodash 19u (12)
            new Vector3( 3.0f, 34.8f, 0f),
            new Vector3(-3.0f, 38.8f, 0f),
            new Vector3( 2.0f, 39.8f, 0f),
            new Vector3( 5.5f, 40.6f, 0f),
            new Vector3( 9.5f, 41.0f, 0f),
            new Vector3(13.5f, 40.6f, 0f),
            new Vector3(17.0f, 39.8f, 0f),
            new Vector3(20.5f, 38.8f, 0f),
            new Vector3(18.0f, 41.8f, 0f),
            new Vector3(15.5f, 44.8f, 0f),
            new Vector3(12.5f, 44.8f, 0f),
            new Vector3( 9.5f, 47.0f, 0f),

            // Piso 4: Pared de combos (10)
            new Vector3( 4.5f, 49.8f, 0f),
            new Vector3( 2.0f, 52.0f, 0f),
            new Vector3(-1.5f, 54.8f, 0f),
            new Vector3( 2.0f, 56.5f, 0f),
            new Vector3( 5.0f, 56.8f, 0f),
            new Vector3( 8.0f, 59.0f, 0f),
            new Vector3(10.5f, 59.5f, 0f),
            new Vector3( 5.0f, 61.5f, 0f),
            new Vector3( 0.5f, 62.8f, 0f),
            new Vector3(-3.5f, 62.8f, 0f),

            // Piso 5: Cumbre (10)
            new Vector3( 7.0f, 67.8f, 0f),
            new Vector3(11.0f, 70.0f, 0f),
            new Vector3(14.5f, 72.8f, 0f),
            new Vector3(17.5f, 72.8f, 0f),
            new Vector3( 9.0f, 75.5f, 0f),
            new Vector3(-6.0f, 77.8f, 0f),
            new Vector3(-3.0f, 80.5f, 0f),
            new Vector3(-1.0f, 82.8f, 0f),
            new Vector3( 2.0f, 82.8f, 0f),
            new Vector3( 4.0f, 82.8f, 0f),
        };

        // ─────────────────────────── 5 Monedas Secretas (25 valor total) en ruta exterior ───────────────────────────
        private static readonly Vector3[] SECRET_COIN_POSITIONS =
        {
            new Vector3(23.5f, 27.8f, 0f),
            new Vector3(23.5f, 34.0f, 0f),
            new Vector3(24.5f, 51.8f, 0f),
            new Vector3(22.5f, 69.8f, 0f),
            new Vector3(19.0f, 75.0f, 0f),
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

                RemoveUnusedNivel1Objects();
                SetupSceneMetadataAndPlayer();
                BuildTilemaps();
                BuildMerchant();
                BuildCheckpoints();
                BuildCoins();
                BuildGrapplePoints();
                BuildStalactites();
                SetupCameraAndParallaxBackground();
                BuildSummitHouseAndGoal();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();

                Debug.Log("[SummitSceneBuilder] SUCCESS: Nivel 5 'Cima Peakingu' (84u ascenso, 5 pisos, 50 monedas + 5 secretas, 6 checkpoints, 10 GrapplePoints).");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[SummitSceneBuilder] Error al construir Nivel 5: {ex}");
            }
        }

        private static void RemoveUnusedNivel1Objects()
        {
            string[] toRemove = { "Merchant_NPC", "Canvas_Shop", "Background_Mountains", "Background_Cima", "Coins_Container", "Checkpoints_Container", "GrapplePoints_Container", "Stalactites_Container", "Casa_Cima", "Decor_Extra_Cima" };
            foreach (var name in toRemove)
            {
                var obj = GameObject.Find(name);
                if (obj != null) Object.DestroyImmediate(obj);
            }
            foreach (var m in Object.FindObjectsByType<MerchantNPC>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Object.DestroyImmediate(m.gameObject);
            foreach (var cp in Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Object.DestroyImmediate(cp.gameObject);
            foreach (var goal in Object.FindObjectsByType<LevelGoal>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Object.DestroyImmediate(goal.gameObject);
            foreach (var gp in Object.FindObjectsByType<GrapplePoint>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Object.DestroyImmediate(gp.gameObject);
            foreach (var coin in Object.FindObjectsByType<Coin>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Object.DestroyImmediate(coin.gameObject);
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

            if (tmGround != null)
            {
                Build2RowPlatform(tmGround, sueloTiles, BASE_GROUND_X_MIN, BASE_GROUND_X_MAX, BASE_GROUND_Y_TOP);
                Build2RowPlatform(tmGround, sueloTiles, SUMMIT_X_MIN, SUMMIT_X_MAX, SUMMIT_Y_TOP);
            }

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

            // Decoración de cobertura completa (pino_01, pino_04, pino_08, roca_01, huellas)
            var decorExtra = new GameObject("Decor_Extra_Cima");
            PlaceDecorSprite(decorExtra.transform, "pino_01", new Vector3(-12.5f, -2.0f, 0f));
            PlaceDecorSprite(decorExtra.transform, "pino_04", new Vector3(-8.0f, -2.0f, 0f));
            PlaceDecorSprite(decorExtra.transform, "pino_08", new Vector3( 2.0f, SUMMIT_SURFACE_Y, 0f));
            PlaceDecorSprite(decorExtra.transform, "roca_01", new Vector3( 6.5f, -2.0f, 0f));
            PlaceDecorSprite(decorExtra.transform, "roca_03", new Vector3( 3.5f, -2.0f, 0f));
            PlaceDecorSprite(decorExtra.transform, "roca_04", new Vector3(14.5f, 30.0f, 0f));
            PlaceDecorSprite(decorExtra.transform, "monticulo_03", new Vector3( 1.0f, -2.0f, 0f));
            PlaceDecorSprite(decorExtra.transform, "huellas", new Vector3( 4.0f, SUMMIT_SURFACE_Y + 0.05f, 0f));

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

        private static void PlaceDecorSprite(Transform parent, string spriteName, Vector3 pos)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprites/Clean/Decor/{spriteName}.png");
            if (sp == null) return;
            var go = new GameObject($"Decor_{spriteName}");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sortingLayerName = "Environment";
            sr.sortingOrder = 1;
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

        private static void BuildMerchant()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(MERCHANT_PREFAB_PATH);
            if (prefab == null) return;

            var m = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            m.name = "Merchant_NPC";
            m.transform.position = MERCHANT_POS;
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

        private static void BuildStalactites()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(STALACTITE_PREFAB_PATH);
            if (prefab == null) return;

            var container = new GameObject("Stalactites_Container");
            Vector3[] positions =
            {
                new Vector3( 3.0f, 43.85f, 0f),
                new Vector3(20.0f, 43.85f, 0f),
            };
            for (int i = 0; i < positions.Length; i++)
            {
                var st = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container.transform);
                st.name = $"Stalactite_{i + 1}";
                st.transform.position = positions[i];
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
