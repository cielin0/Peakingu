using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Peakingu.EditorTools
{
    /// <summary>
    /// Pulido visual coherente de los 5 niveles (NO cambia la jugabilidad: las superficies donde se camina,
    /// monedas, checkpoints y metas quedan donde están):
    ///   1. Terreno base: el suelo grande se prolonga hacia abajo con roca (ya no es una "tira" flotante de 2 filas).
    ///   2. Plataformas flotantes: reciben una base de roca escalonada (visual, sin collider).
    ///   3. Decoración: reparte pinos (01-08), rocas (01-06), montículos (01-04) y huellas con un tema por nivel,
    ///      esquivando monedas, checkpoints, cartel, mercader, meta y a Pingu. Pinos grandes de fondo dan profundidad.
    /// Es determinista (misma semilla por escena) e idempotente: se puede ejecutar varias veces.
    /// Ejecutar DESPUÉS de los "Construir Nivel X" (esos scripts reconstruyen el terreno y borran lo pulido).
    /// Uso: Tools > Peakingu > Pulir TODOS los niveles   (o "Pulir escena abierta").
    /// </summary>
    public static class LevelPolish
    {
        private const string TILES_DIR = "Assets/Tilemaps/Tiles";
        private const string DECOR_DIR = "Assets/Sprites/Clean/Decor";
        private const string DECOR_ROOT = "Decor_Polish";
        private const string UNDERSIDE = "Underside_Visual"; // sin "ground"/"ice" en el nombre: el LevelValidator no lo cuenta

        private static readonly string[] SUELO =
        {
            "suelo_esq_sup_izq", "suelo_borde_sup", "suelo_esq_sup_der",
            "suelo_borde_izq",   "suelo_relleno",   "suelo_borde_der",
            "suelo_esq_inf_izq", "suelo_borde_inf", "suelo_esq_inf_der"
        };

        private class Theme
        {
            public string scene;
            public string[] frontPines;   // pinos delante (junto al suelo)
            public string[] backPines;    // pinos de fondo (más grandes, teñidos, detrás del terreno)
            public string[] rocks;
            public string[] mounds;
            public bool huellas;
            public bool useIceSurfaces;   // Cueva: el suelo es hielo
            public float maxSurfaceY = 999f;     // no decorar superficies más altas (techo de la cueva)
            public float treeMaxSurfaceY = 999f; // pinos solo hasta esta altura
            public Vector2 treeGap = new Vector2(5f, 9f);
            public float treeChance = 0.75f;
            public Vector2 smallGap = new Vector2(2.5f, 5f);
            public float smallChance = 0.8f;
            public Vector2 backGap = new Vector2(7f, 12f);
            public bool extendBase = true;
            public int baseDepth = 5;
            public bool underside = true;
            public int taper = 3;
        }

        private static readonly Theme[] THEMES =
        {
            new Theme { scene = "Assets/Scenes/Nivel1.unity",
                frontPines = new[]{"pino_01","pino_02","pino_04"}, backPines = new[]{"pino_03","pino_05","pino_07","pino_08"},
                rocks = new[]{"roca_01","roca_02","roca_03"}, mounds = new[]{"monticulo_01","monticulo_02","monticulo_03"},
                huellas = true, treeGap = new Vector2(4.5f, 8f) },

            new Theme { scene = "Assets/Scenes/Nivel2.unity",
                frontPines = new[]{"pino_02","pino_04"}, backPines = new[]{"pino_05","pino_06"},
                rocks = new[]{"roca_04","roca_05"}, mounds = new[]{"monticulo_02","monticulo_04"},
                huellas = false, treeGap = new Vector2(8f, 13f), treeChance = 0.6f },

            new Theme { scene = "Assets/Scenes/Cueva.unity",
                frontPines = new string[0], backPines = new string[0],
                rocks = new[]{"roca_01","roca_02","roca_03","roca_04","roca_05","roca_06"},
                mounds = new[]{"monticulo_01","monticulo_02","monticulo_03","monticulo_04"},
                huellas = false, useIceSurfaces = true, maxSurfaceY = 5f, extendBase = false, underside = false,
                smallGap = new Vector2(2f, 4f) },

            new Theme { scene = "Assets/Scenes/Nivel4.unity",
                frontPines = new[]{"pino_05","pino_06"}, backPines = new[]{"pino_07","pino_08"},
                rocks = new[]{"roca_04","roca_05","roca_06","roca_02"}, mounds = new[]{"monticulo_01","monticulo_04"},
                huellas = false, treeGap = new Vector2(9f, 14f), treeChance = 0.55f },

            new Theme { scene = "Assets/Scenes/Nivel5.unity",
                frontPines = new[]{"pino_01","pino_03"}, backPines = new[]{"pino_07","pino_08"},
                rocks = new[]{"roca_05","roca_06","roca_04"}, mounds = new[]{"monticulo_01","monticulo_02","monticulo_03","monticulo_04"},
                huellas = true, treeMaxSurfaceY = 1f, smallChance = 0.6f },
        };

        // ───────────────────────── Menús ─────────────────────────

        [MenuItem("Tools/Peakingu/Pulir TODOS los niveles (terreno + decoración)")]
        public static void PolishAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string original = EditorSceneManager.GetActiveScene().path;
            foreach (var theme in THEMES)
            {
                var scene = EditorSceneManager.OpenScene(theme.scene, OpenSceneMode.Single);
                Polish(scene, theme);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            if (!string.IsNullOrEmpty(original)) EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            Debug.Log("[LevelPolish] Los 5 niveles pulidos y guardados.");
        }

        [MenuItem("Tools/Peakingu/Pulir escena abierta (terreno + decoración)")]
        public static void PolishOpenScene()
        {
            var scene = EditorSceneManager.GetActiveScene();
            foreach (var theme in THEMES)
            {
                if (theme.scene == scene.path)
                {
                    Polish(scene, theme);
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    return;
                }
            }
            Debug.LogWarning("[LevelPolish] La escena abierta no es un nivel (Nivel1, Nivel2, Cueva, Nivel4, Nivel5).");
        }

        // ───────────────────────── Proceso principal ─────────────────────────

        private static void Polish(UnityEngine.SceneManagement.Scene scene, Theme t)
        {
            // Limpiar lo de una pasada anterior
            foreach (var n in new[] { DECOR_ROOT, UNDERSIDE })
            {
                var old = GameObject.Find(n);
                if (old != null) Object.DestroyImmediate(old);
            }

            Tilemap ground = FindTilemap("Ground");
            Tilemap ice = FindTilemap("Ice");
            Tilemap oldDecor = FindTilemap("Decoration");
            if (oldDecor != null) { oldDecor.ClearAllTiles(); EditorUtility.SetDirty(oldDecor); }

            var tiles = new Tile[SUELO.Length];
            for (int i = 0; i < SUELO.Length; i++) tiles[i] = AssetDatabase.LoadAssetAtPath<Tile>($"{TILES_DIR}/{SUELO[i]}.asset");
            bool haveTiles = System.Array.TrueForAll(tiles, x => x != null);

            int surfaceMin = 0;
            if (ground != null && haveTiles && ground.GetUsedTilesCount() > 0)
            {
                surfaceMin = ComputeSurfaceMin(ground);
                if (t.extendBase) ExtendBase(ground, tiles, surfaceMin, t.baseDepth);
                if (t.underside) BuildUnderside(ground, ice, tiles, surfaceMin, t.taper);
                RefreshCollider(ground);
            }

            BuildDecor(scene, t, ground, ice);
            Debug.Log($"[LevelPolish] {scene.name}: terreno y decoración listos.");
        }

        private static Tilemap FindTilemap(string name)
        {
            var go = GameObject.Find("Grid/" + name) ?? GameObject.Find(name);
            return go != null ? go.GetComponent<Tilemap>() : null;
        }

        private static void RefreshCollider(Tilemap tm)
        {
            tm.RefreshAllTiles();
            var col = tm.GetComponent<TilemapCollider2D>();
            if (col != null) col.ProcessTilemapChanges();
            var comp = tm.GetComponent<CompositeCollider2D>();
            if (comp != null) comp.GenerateGeometry();
            EditorUtility.SetDirty(tm);
        }

        // ───────────────────────── Terreno ─────────────────────────

        private static int ComputeSurfaceMin(Tilemap tm)
        {
            var top = new Dictionary<int, int>();
            foreach (var p in tm.cellBounds.allPositionsWithin)
            {
                if (!tm.HasTile(p)) continue;
                if (!top.TryGetValue(p.x, out int y) || p.y > y) top[p.x] = p.y;
            }
            int min = int.MaxValue;
            foreach (var kv in top) if (kv.Value < min) min = kv.Value;
            return min;
        }

        /// <summary>Prolonga hacia abajo las columnas del suelo base (las más bajas) y las re-viste con bordes/relleno.</summary>
        private static void ExtendBase(Tilemap tm, Tile[] t, int surfaceMin, int depth)
        {
            var cols = new List<int>();
            var b = tm.cellBounds;
            for (int x = b.xMin; x < b.xMax; x++)
                if (tm.HasTile(new Vector3Int(x, surfaceMin, 0))) cols.Add(x);
            cols.Sort();

            int i = 0;
            while (i < cols.Count)
            {
                int j = i;
                while (j + 1 < cols.Count && cols[j + 1] == cols[j] + 1) j++;
                int xa = cols[i], xb = cols[j];
                int bottom = surfaceMin - depth;

                for (int x = xa; x <= xb; x++)
                {
                    bool left = x == xa && xb > xa, right = x == xb && xb > xa;
                    for (int y = surfaceMin - 1; y >= bottom; y--)
                    {
                        bool last = y == bottom;
                        Tile tile = last ? (left ? t[6] : right ? t[8] : t[7])
                                         : (left ? t[3] : right ? t[5] : t[4]);
                        tm.SetTile(new Vector3Int(x, y, 0), tile);
                    }
                }
                i = j + 1;
            }
        }

        /// <summary>Base escalonada de roca bajo las plataformas flotantes (visual, sin collider).</summary>
        private static void BuildUnderside(Tilemap ground, Tilemap ice, Tile[] t, int surfaceMin, int taper)
        {
            // Segmentos verticales por columna
            var perCol = new Dictionary<int, List<int>>();
            foreach (var p in ground.cellBounds.allPositionsWithin)
            {
                if (!ground.HasTile(p)) continue;
                if (!perCol.TryGetValue(p.x, out var l)) perCol[p.x] = l = new List<int>();
                l.Add(p.y);
            }

            // (yBottom -> columnas) de los segmentos flotantes (los que no contienen la fila de superficie base)
            var floating = new Dictionary<int, List<int>>();
            foreach (var kv in perCol)
            {
                var ys = kv.Value;
                ys.Sort();
                int start = ys[0];
                for (int k = 1; k <= ys.Count; k++)
                {
                    if (k < ys.Count && ys[k] == ys[k - 1] + 1) continue;
                    int end = ys[k - 1];
                    bool isBase = start <= surfaceMin && end >= surfaceMin;
                    if (!isBase)
                    {
                        if (!floating.TryGetValue(start, out var xs)) floating[start] = xs = new List<int>();
                        xs.Add(kv.Key);
                    }
                    if (k < ys.Count) start = ys[k];
                }
            }
            if (floating.Count == 0) return;

            var go = new GameObject(UNDERSIDE);
            go.transform.SetParent(ground.transform.parent, false);
            go.transform.localPosition = ground.transform.localPosition;
            var utm = go.AddComponent<Tilemap>();
            var rend = go.AddComponent<TilemapRenderer>();
            rend.sortingLayerName = "Environment";
            rend.sortingOrder = -1;
            utm.color = new Color(0.78f, 0.82f, 0.92f, 1f);

            foreach (var kv in floating)
            {
                int yB = kv.Key;
                var xs = kv.Value;
                xs.Sort();
                int i = 0;
                while (i < xs.Count)
                {
                    int j = i;
                    while (j + 1 < xs.Count && xs[j + 1] == xs[j] + 1) j++;
                    int a = xs[i], bb = xs[j];
                    int w = bb - a + 1;
                    int lastK = Mathf.Min(taper, (w - 1) / 2);
                    for (int k = 1; k <= lastK; k++)
                    {
                        for (int x = a + k; x <= bb - k; x++)
                        {
                            var cell = new Vector3Int(x, yB - k, 0);
                            if (ground.HasTile(cell) || (ice != null && ice.HasTile(cell))) continue;
                            bool left = x == a + k && bb - k > a + k, right = x == bb - k && bb - k > a + k;
                            bool last = k == lastK;
                            Tile tile = last ? (left ? t[6] : right ? t[8] : t[7])
                                             : (left ? t[3] : right ? t[5] : t[4]);
                            utm.SetTile(cell, tile);
                        }
                    }
                    i = j + 1;
                }
            }
            EditorUtility.SetDirty(utm);
        }

        // ───────────────────────── Decoración ─────────────────────────

        private struct Run { public int y; public int x0, x1; }

        private static void BuildDecor(UnityEngine.SceneManagement.Scene scene, Theme t, Tilemap ground, Tilemap ice)
        {
            var root = new GameObject(DECOR_ROOT);
            var rng = new System.Random(StableSeed(scene.name));

            // Puntos a esquivar
            var avoid = new List<Vector2>();
            foreach (var c in Object.FindObjectsByType<Coin>(FindObjectsInactive.Include, FindObjectsSortMode.None)) avoid.Add(c.transform.position);
            foreach (var c in Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include, FindObjectsSortMode.None)) avoid.Add(c.transform.position);
            foreach (var c in Object.FindObjectsByType<MerchantNPC>(FindObjectsInactive.Include, FindObjectsSortMode.None)) avoid.Add(c.transform.position);
            foreach (var c in Object.FindObjectsByType<SignPost>(FindObjectsInactive.Include, FindObjectsSortMode.None)) avoid.Add(c.transform.position);
            foreach (var c in Object.FindObjectsByType<GrapplePoint>(FindObjectsInactive.Include, FindObjectsSortMode.None)) avoid.Add(c.transform.position);
            Vector2? goalPos = null, startPos = null;
            var goal = Object.FindAnyObjectByType<LevelGoal>(FindObjectsInactive.Include);
            if (goal != null) { goalPos = goal.transform.position; avoid.Add(goal.transform.position); }
            var player = Object.FindAnyObjectByType<PlayerController>(FindObjectsInactive.Include);
            if (player != null) { startPos = player.transform.position; avoid.Add(player.transform.position); }
            foreach (var h in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (h.name == "Casa_Cima") avoid.Add(h.position);

            var tilemaps = new List<Tilemap>();
            if (ground != null) tilemaps.Add(ground);
            if (t.useIceSurfaces && ice != null) tilemaps.Add(ice);
            if (tilemaps.Count == 0) return;

            // Todas las celdas sólidas (para saber qué tiene aire encima)
            var solid = new HashSet<Vector3Int>();
            foreach (var tm in new[] { ground, ice })
                if (tm != null)
                    foreach (var p in tm.cellBounds.allPositionsWithin) if (tm.HasTile(p)) solid.Add(p);

            var placed = new List<Rect>();
            int count = 0;

            foreach (var tm in tilemaps)
            {
                // Superficies: celdas con aire encima, agrupadas por fila y contiguas
                var byRow = new SortedDictionary<int, List<int>>();
                foreach (var p in tm.cellBounds.allPositionsWithin)
                {
                    if (!tm.HasTile(p) || solid.Contains(new Vector3Int(p.x, p.y + 1, 0))) continue;
                    if (!byRow.TryGetValue(p.y, out var l)) byRow[p.y] = l = new List<int>();
                    l.Add(p.x);
                }

                foreach (var kv in byRow)
                {
                    kv.Value.Sort();
                    int i = 0;
                    while (i < kv.Value.Count)
                    {
                        int j = i;
                        while (j + 1 < kv.Value.Count && kv.Value[j + 1] == kv.Value[j] + 1) j++;
                        var run = new Run { y = kv.Key, x0 = kv.Value[i], x1 = kv.Value[j] };
                        i = j + 1;

                        float surfaceY = tm.CellToWorld(new Vector3Int(run.x0, run.y + 1, 0)).y;
                        if (surfaceY > t.maxSurfaceY) continue;
                        float xMin = tm.CellToWorld(new Vector3Int(run.x0, run.y, 0)).x;
                        float xMax = tm.CellToWorld(new Vector3Int(run.x1 + 1, run.y, 0)).x;
                        count += DecorateRun(root.transform, t, rng, avoid, placed, startPos, goalPos, surfaceY, xMin, xMax);
                    }
                }
            }
            Debug.Log($"[LevelPolish] {scene.name}: {count} elementos de decoración colocados.");
        }

        private static int DecorateRun(Transform root, Theme t, System.Random rng, List<Vector2> avoid, List<Rect> placed,
            Vector2? startPos, Vector2? goalPos, float surfaceY, float xMin, float xMax)
        {
            int made = 0;
            float width = xMax - xMin;

            // 1) Pinos de fondo (grandes, teñidos, detrás del terreno)
            if (width >= 8f && t.backPines.Length > 0 && surfaceY <= t.treeMaxSurfaceY)
            {
                float x = xMin + 2f + (float)rng.NextDouble() * 3f;
                while (x < xMax - 2f)
                {
                    var sp = Load(Pick(t.backPines, rng));
                    if (sp != null)
                    {
                        Spawn(root, sp, x, surfaceY - 0.05f, "Background", 3, 0.9f, new Color(0.72f, 0.80f, 0.93f, 1f), rng.NextDouble() < 0.5);
                        made++;
                    }
                    x += Range(rng, t.backGap);
                }
            }

            // 2) Pinos delante, en el suelo largo
            if (width >= 6f && t.frontPines.Length > 0 && surfaceY <= t.treeMaxSurfaceY)
            {
                float x = xMin + 1.5f + (float)rng.NextDouble() * 1.5f;
                while (x < xMax - 1.2f)
                {
                    var sp = Load(Pick(t.frontPines, rng));
                    if (sp == null) break;
                    float half = sp.bounds.size.x * 0.5f;
                    float height = sp.bounds.size.y;
                    if (x - half * 0.5f < xMin - 0.3f) { x = xMin + half * 0.5f; }
                    if (x + half * 0.5f > xMax + 0.3f) break;
                    if (rng.NextDouble() < t.treeChance && !Blocked(avoid, x, surfaceY, half, height) && !Overlaps(placed, x, half, surfaceY))
                    {
                        Spawn(root, sp, x, surfaceY - 0.05f, "Environment", 2, 1f, Color.white, rng.NextDouble() < 0.5);
                        placed.Add(new Rect(x - half * 0.6f, surfaceY, half * 1.2f, 0.1f));
                        made++;
                    }
                    x += half + Range(rng, t.treeGap);
                }
            }

            // 3) Rocas y montículos
            if (t.rocks.Length + t.mounds.Length > 0)
            {
                float x = xMin + 0.7f + (float)rng.NextDouble();
                while (x < xMax - 0.5f)
                {
                    bool rock = t.mounds.Length == 0 || (t.rocks.Length > 0 && rng.NextDouble() < 0.5);
                    var sp = Load(Pick(rock ? t.rocks : t.mounds, rng));
                    if (sp == null) break;
                    float half = sp.bounds.size.x * 0.5f;
                    if (x + half > xMax + 0.2f) break;
                    if (rng.NextDouble() < t.smallChance && !Blocked(avoid, x, surfaceY, half, sp.bounds.size.y) && !Overlaps(placed, x, half, surfaceY))
                    {
                        Spawn(root, sp, x, surfaceY - 0.04f, "Environment", 1, 1f, Color.white, rng.NextDouble() < 0.5);
                        placed.Add(new Rect(x - half, surfaceY, half * 2f, 0.1f));
                        made++;
                    }
                    x += half + Range(rng, t.smallGap);
                }
            }

            // 4) Huellas: guían desde el inicio y hacia la meta (solo en suelos largos)
            if (t.huellas && width >= 10f)
            {
                var sp = Load("huellas");
                if (sp != null)
                {
                    float half = sp.bounds.size.x * 0.5f;
                    if (startPos.HasValue && Mathf.Abs(startPos.Value.y - surfaceY) < 3f && startPos.Value.x > xMin && startPos.Value.x < xMax)
                        made += TryHuellas(root, sp, avoid, placed, Mathf.Min(startPos.Value.x + 4f, xMax - half - 0.5f), surfaceY, rng);
                    if (goalPos.HasValue && Mathf.Abs(goalPos.Value.y - surfaceY) < 3f && goalPos.Value.x > xMin && goalPos.Value.x < xMax)
                        made += TryHuellas(root, sp, avoid, placed, Mathf.Max(goalPos.Value.x - 6f, xMin + half + 0.5f), surfaceY, rng);
                }
            }
            return made;
        }

        private static int TryHuellas(Transform root, Sprite sp, List<Vector2> avoid, List<Rect> placed, float x, float y, System.Random rng)
        {
            float half = sp.bounds.size.x * 0.5f;
            if (Blocked(avoid, x, y, half, 0.5f) || Overlaps(placed, x, half, y)) return 0;
            Spawn(root, sp, x, y - 0.02f, "Environment", 0, 1f, Color.white, false);
            placed.Add(new Rect(x - half, y, half * 2f, 0.1f));
            return 1;
        }

        // ───────────────────────── Utilidades ─────────────────────────

        private static void Spawn(Transform root, Sprite sp, float x, float y, string layer, int order, float scale, Color tint, bool flip)
        {
            var go = new GameObject(sp.name);
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, y, 0f);
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sortingLayerName = layer;
            sr.sortingOrder = order;
            sr.color = tint;
            sr.flipX = flip;
        }

        private static bool Blocked(List<Vector2> avoid, float x, float surfaceY, float half, float height)
        {
            foreach (var a in avoid)
                if (Mathf.Abs(a.x - x) < half + 0.9f && a.y > surfaceY - 1.2f && a.y < surfaceY + height + 1.5f) return true;
            return false;
        }

        private static bool Overlaps(List<Rect> placed, float x, float half, float surfaceY)
        {
            foreach (var r in placed)
                if (Mathf.Abs(r.y - surfaceY) < 0.5f && x + half > r.xMin - 0.2f && x - half < r.xMax + 0.2f) return true;
            return false;
        }

        private static Sprite Load(string name)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{DECOR_DIR}/{name}.png");
            if (sp == null) Debug.LogWarning($"[LevelPolish] No encuentro el sprite {DECOR_DIR}/{name}.png");
            return sp;
        }

        private static string Pick(string[] a, System.Random r) => a[r.Next(a.Length)];
        private static float Range(System.Random r, Vector2 v) => v.x + (float)r.NextDouble() * (v.y - v.x);

        private static int StableSeed(string s)
        {
            int h = 17;
            foreach (char c in s) h = h * 31 + c;
            return h;
        }
    }
}
