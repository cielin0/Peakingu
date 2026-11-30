using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Peakingu.EditorTools
{
    public static class Nivel1SceneBuilder
    {
        private const string SCENE_PATH = "Assets/Scenes/Nivel1.unity";
        private const string LEVEL_DATA_PATH = "Assets/Resources/Levels/Level_1.asset";
        private const string TILES_DIR = "Assets/Tilemaps/Tiles";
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

        // 40 monedas normales (valor 1) guiando la ruta y formando arcos sobre huecos
        private static readonly Vector3[] NORMAL_COINS =
        {
            // Tramo inicial (10)
            new Vector3(-6.0f, -1.2f, 0f),
            new Vector3(-4.0f,  0.8f, 0f),
            new Vector3(-2.5f,  1.2f, 0f),
            new Vector3(-1.0f,  0.8f, 0f),
            new Vector3( 0.8f, -1.2f, 0f),
            new Vector3( 2.5f,  0.8f, 0f),
            new Vector3( 3.5f,  1.2f, 0f),
            new Vector3( 4.5f,  0.8f, 0f),
            new Vector3( 6.5f, -1.2f, 0f),
            new Vector3( 9.5f, -1.2f, 0f),

            // Arco sobre el hueco obligatorio de Dash x=12..18 (5)
            new Vector3(12.2f, -0.3f, 0f),
            new Vector3(13.6f,  0.4f, 0f),
            new Vector3(15.0f,  0.6f, 0f),
            new Vector3(16.4f,  0.4f, 0f),
            new Vector3(17.8f, -0.3f, 0f),

            // Post-dash hacia plataforma media (9)
            new Vector3(19.5f, -1.2f, 0f),
            new Vector3(22.5f, -1.2f, 0f),
            new Vector3(23.5f,  0.4f, 0f),
            new Vector3(25.0f,  2.8f, 0f),
            new Vector3(27.5f,  2.8f, 0f),
            new Vector3(29.2f, -1.2f, 0f),
            new Vector3(30.0f, -1.2f, 0f),
            new Vector3(30.6f, -0.4f, 0f),
            new Vector3(31.5f,  0.8f, 0f),

            // Tramo medio y Checkpoint 2 (8)
            new Vector3(34.5f,  0.8f, 0f),
            new Vector3(36.2f, -0.2f, 0f),
            new Vector3(36.8f, -1.2f, 0f),
            new Vector3(37.5f, -1.2f, 0f),
            new Vector3(39.2f,  0.8f, 0f),
            new Vector3(40.5f,  1.2f, 0f),
            new Vector3(41.8f,  0.8f, 0f),
            new Vector3(39.5f,  2.8f, 0f),

            // Recta final hacia LevelGoal (8)
            new Vector3(43.2f, -1.2f, 0f),
            new Vector3(44.0f, -1.2f, 0f),
            new Vector3(44.8f, -1.2f, 0f),
            new Vector3(45.6f, -1.2f, 0f),
            new Vector3(43.5f,  0.1f, 0f),
            new Vector3(44.5f,  0.4f, 0f),
            new Vector3(45.5f,  0.1f, 0f),
            new Vector3(46.3f, -1.2f, 0f),
        };

        // 2 monedas secretas (valor 5 c/u = 10) en la ruta elevada opcional
        private static readonly Vector3[] SECRET_COINS =
        {
            new Vector3(31.5f, 3.6f, 0f),
            new Vector3(36.5f, 3.2f, 0f),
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

                BuildTilemaps();
                RebuildCoins();
                RebuildCheckpoints();
                SetupMerchantAndSign();
                SetupGoal();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();

                Debug.Log("[Nivel1SceneBuilder] SUCCESS: Nivel 1 reconstruido (hueco dash 7u, ruta alternativa con 2 Coin_Secret, 40 monedas normales, 2 checkpoints, cartel y mercader en x=8.5).");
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
                // Suelo inicial: x=-15..11 (y=-4..-3, superficie -2.0). Despegue de dash: x=7..11 (5u >= 3u)
                Build2RowPlatform(tmGround, sueloTiles, -15, 11, -3);

                // Hueco obligatorio de Dash: x=12..18 (7 unidades exactas, imposible solo saltando 6.27u)

                // Suelo tras el hueco: x=19..50 (y=-4..-3, superficie -2.0). Aterrizaje: x=19..24 (6u >= 3u)
                Build2RowPlatform(tmGround, sueloTiles, 19, 50, -3);

                // Ruta principal: escalones suaves <= 2.0u (sin botas)
                Build2RowPlatform(tmGround, sueloTiles, -5, -1, -1); // sup 0.0
                Build2RowPlatform(tmGround, sueloTiles,  2,  5, -1); // sup 0.0
                Build2RowPlatform(tmGround, sueloTiles, 24, 28, -1); // sup 0.0
                Build2RowPlatform(tmGround, sueloTiles, 31, 35, -1); // sup 0.0
                Build2RowPlatform(tmGround, sueloTiles, 38, 42, -1); // sup 0.0

                // Ruta alternativa elevada (opcional: salto + dash en el aire, cae a ruta principal si fallas)
                Build2RowPlatform(tmGround, sueloTiles, 25, 27, 1); // sup 2.0 (+2.0u desde sup 0.0)
                Build2RowPlatform(tmGround, sueloTiles, 35, 38, 1); // sup 2.0 (hueco 7u en el aire: x=28..34)
            }

            // Decoración con pinos y rocas en el nivel y ruta alternativa
            if (tmDecor != null)
            {
                var pino1 = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Tilemaps/Tiles/Decor/pino_01.asset");
                var pino2 = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Tilemaps/Tiles/Decor/pino_02.asset");
                var roca1 = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Tilemaps/Tiles/Decor/roca_01.asset");
                if (pino1 != null) tmDecor.SetTile(new Vector3Int(-12, -2, 0), pino1);
                if (roca1 != null) tmDecor.SetTile(new Vector3Int(1, -2, 0), roca1);
                if (pino2 != null) tmDecor.SetTile(new Vector3Int(26, 2, 0), pino2);
                if (roca1 != null) tmDecor.SetTile(new Vector3Int(37, 2, 0), roca1);
                if (pino1 != null) tmDecor.SetTile(new Vector3Int(49, -2, 0), pino1);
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
                new Vector3(21.0f, -1.05f, 0f), // CP1: después del hueco de Dash
                new Vector3(33.0f,  0.95f, 0f), // CP2: ~60% del nivel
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
                merchant.transform.position = new Vector3(8.5f, -2.0f, 0f);
                EditorUtility.SetDirty(merchant.gameObject);
            }

            var oldCartel = GameObject.Find("Cartel_Dash");
            if (oldCartel != null) Object.DestroyImmediate(oldCartel);

            var cartelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CARTEL_PREFAB_PATH);
            if (cartelPrefab != null)
            {
                var cartel = (GameObject)PrefabUtility.InstantiatePrefab(cartelPrefab);
                cartel.name = "Cartel_Dash";
                cartel.transform.position = new Vector3(10.3f, -2.0f, 0f);
                var sign = cartel.GetComponent<SignPost>();
                if (sign != null)
                {
                    sign.ConfigureInEditor(cartel.GetComponentInChildren<TMPro.TextMeshProUGUI>(true), "F = Dash");
                }
            }
        }

        private static void SetupGoal()
        {
            var goal = Object.FindAnyObjectByType<LevelGoal>(FindObjectsInactive.Include);
            var level1Data = AssetDatabase.LoadAssetAtPath<LevelData>(LEVEL_DATA_PATH);
            if (goal != null)
            {
                goal.transform.position = new Vector3(47.5f, -0.55f, 0f);
                if (level1Data != null) goal.Configure(level1Data);
                EditorUtility.SetDirty(goal.gameObject);
            }
        }
    }
}
