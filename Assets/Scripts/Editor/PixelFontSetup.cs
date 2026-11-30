using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine.TextCore.LowLevel;

namespace Peakingu.EditorTools
{
    public static class PixelFontSetup
    {
        public const string PIXELIFY_TTF_PATH = "Assets/Fonts/PixelifySans-Regular.ttf";
        public const string PRESS_START_TTF_PATH = "Assets/Fonts/PressStart2P-Regular.ttf";
        public const string PIXELIFY_SDF_PATH = "Assets/Fonts/PixelifySans SDF.asset";
        public const string PRESS_START_SDF_PATH = "Assets/Fonts/PressStart2P SDF.asset";
        private const string TMP_SETTINGS_PATH = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        private const string OLD_FONT_PATH = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        private const string SPANISH_AND_ASCII_CHARS =
            " !\"#$%&'()*+,-./0123456789:;<=>?@" +
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`" +
            "abcdefghijklmnopqrstuvwxyz{|}~" +
            "áéíóúñü¿¡ÁÉÍÓÚÑÜ";

        [MenuItem("Tools/Peakingu/Configurar Fuente Pixel Art")]
        public static void SetupPixelFonts()
        {
            try
            {
                AssetDatabase.Refresh();

                var bodyFont = CreateOrUpdateSDFFont(PIXELIFY_TTF_PATH, PIXELIFY_SDF_PATH, 90);
                var titleFont = CreateOrUpdateSDFFont(PRESS_START_TTF_PATH, PRESS_START_SDF_PATH, 64);

                if (bodyFont == null)
                {
                    Debug.LogError("[PixelFontSetup] No se pudo crear PixelifySans SDF.asset.");
                    return;
                }

                SetDefaultTMPFont(bodyFont);
                int replacedCount = ReplaceOldFontAcrossProject(bodyFont, titleFont);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                Debug.Log($"[PixelFontSetup] SUCCESS: Fuentes pixel art configuradas (PixelifySans SDF por defecto, PressStart2P SDF para títulos). Referencias actualizadas: {replacedCount}.");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[PixelFontSetup] Error: {ex}");
            }
        }

        public static TMP_FontAsset GetBodyFont()
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PIXELIFY_SDF_PATH);
            if (font == null)
            {
                font = CreateOrUpdateSDFFont(PIXELIFY_TTF_PATH, PIXELIFY_SDF_PATH, 90);
            }
            return font;
        }

        public static TMP_FontAsset GetTitleFont()
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PRESS_START_SDF_PATH);
            if (font == null)
            {
                font = CreateOrUpdateSDFFont(PRESS_START_TTF_PATH, PRESS_START_SDF_PATH, 64);
            }
            return font != null ? font : GetBodyFont();
        }

        private static TMP_FontAsset CreateOrUpdateSDFFont(string ttfPath, string outputAssetPath, int samplingSize)
        {
            var sourceFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (sourceFont == null)
            {
                Debug.LogWarning($"[PixelFontSetup] No se encontró la fuente fuente en '{ttfPath}'.");
                return null;
            }

            if (File.Exists(outputAssetPath))
            {
                AssetDatabase.DeleteAsset(outputAssetPath);
            }

            TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
                sourceFont,
                samplingSize,
                9,
                GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic,
                true
            );

            if (fontAsset == null)
            {
                Debug.LogError($"[PixelFontSetup] TMP_FontAsset.CreateFontAsset devolvió null para '{ttfPath}'.");
                return null;
            }

            fontAsset.name = Path.GetFileNameWithoutExtension(outputAssetPath);

            // Guardar el asset principal y sus sub-assets (atlas + material)
            AssetDatabase.CreateAsset(fontAsset, outputAssetPath);

            if (fontAsset.atlasTexture != null)
            {
                fontAsset.atlasTexture.name = fontAsset.name + " Atlas";
                AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);
            }

            if (fontAsset.material != null)
            {
                fontAsset.material.name = fontAsset.name + " Material";
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            }

            // Pre-poblar caracteres latinos y españoles
            fontAsset.TryAddCharacters(SPANISH_AND_ASCII_CHARS, out string missing);
            if (!string.IsNullOrEmpty(missing))
            {
                Debug.LogWarning($"[PixelFontSetup] '{fontAsset.name}' omitió algunos caracteres: {missing}");
            }

            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
            return fontAsset;
        }

        private static void SetDefaultTMPFont(TMP_FontAsset defaultFont)
        {
            var settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(TMP_SETTINGS_PATH);
            if (settings == null)
            {
                Debug.LogWarning($"[PixelFontSetup] No se encontró '{TMP_SETTINGS_PATH}'.");
                return;
            }

            var so = new SerializedObject(settings);
            var prop = so.FindProperty("m_defaultFontAsset");
            if (prop != null)
            {
                prop.objectReferenceValue = defaultFont;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(settings);
                Debug.Log($"[PixelFontSetup] TMP Settings defaultFontAsset -> '{defaultFont.name}'.");
            }
        }

        private static int ReplaceOldFontAcrossProject(TMP_FontAsset bodyFont, TMP_FontAsset titleFont)
        {
            var oldFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(OLD_FONT_PATH);
            int changes = 0;

            // 1. Prefabs
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" });
            foreach (string guid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                using (var scope = new PrefabUtility.EditPrefabContentsScope(path))
                {
                    var texts = scope.prefabContentsRoot.GetComponentsInChildren<TMP_Text>(true);
                    foreach (var t in texts)
                    {
                        if (t.font == null || t.font == oldFont)
                        {
                            t.font = IsTitleObject(t.gameObject.name) && titleFont != null ? titleFont : bodyFont;
                            EditorUtility.SetDirty(t);
                            changes++;
                        }
                    }
                }
            }

            // 2. Escenas
            string activeScenePath = EditorSceneManager.GetActiveScene().path;
            string[] sceneGuids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" });
            foreach (string guid in sceneGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                bool dirty = false;

                var texts = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                foreach (var t in texts)
                {
                    if (t.font == null || t.font == oldFont)
                    {
                        t.font = IsTitleObject(t.gameObject.name) && titleFont != null ? titleFont : bodyFont;
                        EditorUtility.SetDirty(t);
                        changes++;
                        dirty = true;
                    }
                }

                if (dirty)
                {
                    EditorSceneManager.SaveScene(scene);
                }
            }

            if (!string.IsNullOrEmpty(activeScenePath) && File.Exists(activeScenePath))
            {
                EditorSceneManager.OpenScene(activeScenePath, OpenSceneMode.Single);
            }

            return changes;
        }

        private static bool IsTitleObject(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return name.StartsWith("Title_") || name.Contains("Logo_Title");
        }
    }
}
