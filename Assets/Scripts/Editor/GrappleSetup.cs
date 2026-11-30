using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Peakingu.EditorTools
{
    /// <summary>
    /// Herramienta de editor para configurar el sistema de Gancho Cyborg.
    /// Pasos:
    ///   1. Crea la capa "GrapplePoint" si no existe.
    ///   2. Crea el Sprite del punto de agarre.
    ///   3. Crea el Prefab GrapplePoint.
    ///   4. Añade GrappleController al Prefab de Pingu.
    ///   5. Instancia puntos de agarre en la escena Cueva.
    /// </summary>
    public static class GrappleSetup
    {
        private const string PREFAB_PATH = "Assets/Prefabs/GrapplePoint.prefab";
        private const string SPRITE_PATH = "Assets/Sprites/GrapplePoint.png";
        private const string LAYER_NAME  = "GrapplePoint";

        [MenuItem("Tools/Peakingu/15. Configurar Gancho Cyborg (GrapplePoint + GrappleController)")]
        public static void SetupGrapple()
        {
            try
            {
                // 1. Capa
                EnsureGrappleLayer();

                // 2. Sprite
                EnsureGrappleSprite();

                // 3. Prefab GrapplePoint
                var gpPrefab = CreateGrapplePointPrefab();

                // 4. GrappleController en Pingu.prefab
                AddGrappleControllerToPingu();

                // 5. Instanciar puntos en Cueva.unity
                PlaceGrapplePointsInCueva(gpPrefab);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                Debug.Log("[GrappleSetup] ✓ Gancho Cyborg configurado: prefab, capa, GrappleController en Pingu y puntos en Cueva.");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[GrappleSetup] Error: {ex}");
            }
        }

        // ─── Paso 1: Capa ────────────────────────────────────────────────────────

        private static void EnsureGrappleLayer()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadMainAssetAtPath("ProjectSettings/TagManager.asset"));
            SerializedProperty layersProp = tagManager.FindProperty("layers");

            // Comprobar si ya existe
            for (int i = 8; i < layersProp.arraySize; i++)
            {
                if (layersProp.GetArrayElementAtIndex(i).stringValue == LAYER_NAME)
                {
                    Debug.Log($"[GrappleSetup] Capa '{LAYER_NAME}' ya existe en slot {i}.");
                    return;
                }
            }

            // Buscar el primer slot libre (a partir del 12 para no pisar las capas del proyecto)
            for (int i = 12; i < Mathf.Min(31, layersProp.arraySize); i++)
            {
                if (string.IsNullOrEmpty(layersProp.GetArrayElementAtIndex(i).stringValue))
                {
                    layersProp.GetArrayElementAtIndex(i).stringValue = LAYER_NAME;
                    tagManager.ApplyModifiedProperties();
                    Debug.Log($"[GrappleSetup] Capa '{LAYER_NAME}' creada en slot {i}.");
                    return;
                }
            }

            Debug.LogWarning($"[GrappleSetup] No se encontró slot libre para la capa '{LAYER_NAME}'. Asígnala manualmente.");
        }

        // ─── Paso 2: Sprite ──────────────────────────────────────────────────────

        private static void EnsureGrappleSprite()
        {
            string dir = Path.GetDirectoryName(SPRITE_PATH);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            // Anillo metálico azul hielo 16×16 pixel art (28 PPU → ~0.57 unidades)
            int size = 16;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;

            var clear = new Color(0, 0, 0, 0);
            Color navy = new Color(13f / 255f, 77f / 255f, 153f / 255f, 1f);   // #0D4D99
            Color blue = new Color(26f / 255f, 140f / 255f, 230f / 255f, 1f);  // #1A8CE6
            Color cyan = new Color(102f / 255f, 230f / 255f, 255f / 255f, 1f); // #66E6FF
            Color glow = new Color(230f / 255f, 251f / 255f, 255f / 255f, 1f); // #E6FBFF

            float cx = 7.5f, cy = 7.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx;
                    float dy = (size - 1 - y) - cy;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist >= 6.2f && dist <= 7.6f)
                    {
                        tex.SetPixel(x, y, navy);
                    }
                    else if (dist >= 4.1f && dist < 6.2f)
                    {
                        tex.SetPixel(x, y, (dx + dy < -0.5f || dist < 4.9f) ? cyan : blue);
                    }
                    else if (dist >= 3.3f && dist < 4.1f)
                    {
                        tex.SetPixel(x, y, navy);
                    }
                    else if (dist < 1.9f)
                    {
                        tex.SetPixel(x, y, dist < 1.1f ? glow : cyan);
                    }
                    else
                    {
                        tex.SetPixel(x, y, clear);
                    }
                }
            }

            // Brillo especular arriba a la izquierda (coordenadas Texture2D: y=0 es abajo)
            tex.SetPixel(3, size - 1 - 4, Color.white);
            tex.SetPixel(4, size - 1 - 3, Color.white);
            tex.SetPixel(4, size - 1 - 4, glow);

            tex.Apply();
            File.WriteAllBytes(SPRITE_PATH, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(SPRITE_PATH);
            var importer = AssetImporter.GetAtPath(SPRITE_PATH) as TextureImporter;
            if (importer != null)
            {
                importer.textureType         = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 28;
                importer.filterMode          = FilterMode.Point;
                importer.textureCompression  = TextureImporterCompression.Uncompressed;
                importer.spritePivot         = new Vector2(0.5f, 0.5f);
                importer.SaveAndReimport();
            }

            Debug.Log($"[GrappleSetup] Sprite GrapplePoint 16x16 (28 PPU) creado en '{SPRITE_PATH}'.");
        }

        // ─── Paso 3: Prefab ──────────────────────────────────────────────────────

        private static GameObject CreateGrapplePointPrefab()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_PATH);

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITE_PATH);
            int gpLayer = LayerMask.NameToLayer(LAYER_NAME);
            if (gpLayer == -1) gpLayer = 0; // Fallback a Default si la capa aún no está registrada

            var obj = new GameObject("GrapplePoint");
            obj.tag   = "Untagged";
            obj.layer = gpLayer;

            // SpriteRenderer
            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite           = sprite;
            sr.sortingLayerName = "Foreground";
            sr.sortingOrder     = 10;
            sr.color            = new Color(0.4f, 0.9f, 1f, 0.9f);

            // Rigidbody2D estático (el joint necesita un Rigidbody2D en el anchor)
            var rb = obj.AddComponent<Rigidbody2D>();
            rb.bodyType     = RigidbodyType2D.Static;
            rb.gravityScale = 0f;

            // CircleCollider2D de trigger (solo detección, no físicas sólidas)
            var col = obj.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius    = 0.28f;

            // Luz 2D puntual suave para destacar en zonas oscuras como la Cueva
            var lightObj = new GameObject("GrapplePoint_Light2D");
            lightObj.layer = gpLayer;
            lightObj.transform.SetParent(obj.transform, false);
            var light2D = lightObj.AddComponent<Light2D>();
            light2D.lightType = Light2D.LightType.Point;
            light2D.color = new Color(0.4f, 0.9f, 1f, 1f);
            light2D.intensity = 0.65f;
            light2D.pointLightInnerRadius = 0.25f;
            light2D.pointLightOuterRadius = 1.6f;
            light2D.falloffIntensity = 0.65f;

            // Componente lógico
            obj.AddComponent<GrapplePoint>();

            // Guardar prefab
            if (!Directory.Exists("Assets/Prefabs"))
                Directory.CreateDirectory("Assets/Prefabs");

            var prefab = PrefabUtility.SaveAsPrefabAsset(obj, PREFAB_PATH);
            Object.DestroyImmediate(obj);

            Debug.Log($"[GrappleSetup] Prefab GrapplePoint guardado en '{PREFAB_PATH}'.");
            return prefab;
        }

        // ─── Paso 4: GrappleController en Pingu.prefab ───────────────────────────

        private static void AddGrappleControllerToPingu()
        {
            const string PINGU_PATH = "Assets/Prefabs/Pingu.prefab";
            var pinguPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PINGU_PATH);
            if (pinguPrefab == null)
            {
                Debug.LogWarning("[GrappleSetup] No se encontró 'Assets/Prefabs/Pingu.prefab'. Añade GrappleController manualmente.");
                return;
            }

            using (var scope = new PrefabUtility.EditPrefabContentsScope(PINGU_PATH))
            {
                var root = scope.prefabContentsRoot;

                // GrappleController (requiere LineRenderer en el mismo GameObject)
                if (root.GetComponent<GrappleController>() == null)
                {
                    // LineRenderer (requerido por GrappleController)
                    if (root.GetComponent<LineRenderer>() == null)
                    {
                        var lr = root.AddComponent<LineRenderer>();
                        lr.enabled = false;
                        lr.positionCount = 2;
                        lr.startWidth = 0.06f;
                        lr.endWidth   = 0.06f;
                        lr.useWorldSpace = true;
                        lr.material = new Material(Shader.Find("Sprites/Default"));
                        lr.material.color = new Color(0.6f, 0.85f, 1f);
                        lr.sortingLayerName = "Foreground";
                        lr.sortingOrder = 20;
                    }

                    var gc = root.AddComponent<GrappleController>();
                    var so = new SerializedObject(gc);
                    var layerProp = so.FindProperty("grappleLayer");
                    if (layerProp != null)
                    {
                        layerProp.intValue = LayerMask.GetMask(LAYER_NAME);
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }
                    Debug.Log("[GrappleSetup] GrappleController añadido a Pingu.prefab.");
                }
                else
                {
                    Debug.Log("[GrappleSetup] GrappleController ya existe en Pingu.prefab.");
                }
            }

            AssetDatabase.SaveAssetIfDirty(pinguPrefab);
        }

        // ─── Paso 5: Instanciar GrapplePoints en Cueva ───────────────────────────

        private static void PlaceGrapplePointsInCueva(GameObject gpPrefab)
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Cueva.unity", OpenSceneMode.Single);

            // Limpiar puntos previos
            var container = GameObject.Find("GrapplePoints_Container");
            if (container != null) Object.DestroyImmediate(container);

            container = new GameObject("GrapplePoints_Container");

            // Posiciones estratégicas para la Cueva:
            // Techo del nivel (y ≈ 6.5), sobre plataformas y en zonas de riesgo
            Vector3[] positions = new Vector3[]
            {
                // Entrada de la cueva
                new Vector3(-8f,  6.5f, 0f),
                new Vector3(-2f,  6.5f, 0f),

                // Sobre Plataforma 1 (x=2..7, y=0)
                new Vector3(2.5f, 6.5f, 0f),
                new Vector3(6f,   6.5f, 0f),

                // Entre plataformas 1-2
                new Vector3(10f,  6.5f, 0f),

                // Sobre Plataforma 2 (x=12..17, y=2)
                new Vector3(13f,  6.5f, 0f),
                new Vector3(16.5f,6.5f, 0f),

                // Entre plataformas 2-3
                new Vector3(20f,  6.5f, 0f),

                // Sobre Plataforma 3 (x=22..27, y=1)
                new Vector3(23f,  6.5f, 0f),
                new Vector3(26f,  6.5f, 0f),

                // Entre plataformas 3-4
                new Vector3(31f,  6.5f, 0f),

                // Sobre Plataforma 4 (x=32..37, y=0)
                new Vector3(33f,  6.5f, 0f),
                new Vector3(36.5f,6.5f, 0f),

                // Final del nivel
                new Vector3(42f,  6.5f, 0f),
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var gp = (GameObject)PrefabUtility.InstantiatePrefab(gpPrefab);
                gp.name = $"GrapplePoint_{i + 1}";
                gp.transform.position = positions[i];
                gp.transform.SetParent(container.transform, true);
            }

            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[GrappleSetup] {positions.Length} GrapplePoints colocados en Cueva.unity.");
        }
    }
}
