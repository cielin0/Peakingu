using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Peakingu.EditorTools
{
    /// <summary>
    /// Elimina las alertas rojas fijas de la Cueva ("Danger_Indicator_1/2" en x=24.5 y x=33.2, y=-1.3).
    /// Son rombos rojos puestos a mano en el suelo, sin relación con ninguna estalactita. Las alertas REALES
    /// (la del prefab Stalactite y la marca de impacto en el suelo) las maneja FallingStalactite y no se tocan.
    /// También parchea CuevaSceneBuilder.cs para que no vuelva a crearlas al reconstruir la cueva.
    /// Uso: Tools > Peakingu > Quitar alertas rojas sueltas de la Cueva.
    /// </summary>
    public static class RemoveCaveDangerIndicators
    {
        private const string CAVE_SCENE = "Assets/Scenes/Cueva.unity";
        private const string BUILDER = "Assets/Scripts/Editor/CuevaSceneBuilder.cs";

        [MenuItem("Tools/Peakingu/Quitar alertas rojas sueltas de la Cueva")]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string original = EditorSceneManager.GetActiveScene().path;

            var scene = EditorSceneManager.OpenScene(CAVE_SCENE, OpenSceneMode.Single);
            int removed = 0;

            var container = GameObject.Find("Indicators_Container");
            if (container != null)
            {
                removed += container.transform.childCount;
                Object.DestroyImmediate(container);
            }
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (t == null) continue;
                // Solo los sueltos: los del prefab Stalactite son hijos de una estalactita y se conservan
                if (t.name.StartsWith("Danger_Indicator_") && t.GetComponentInParent<FallingStalactite>(true) == null)
                {
                    Object.DestroyImmediate(t.gameObject);
                    removed++;
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            if (!string.IsNullOrEmpty(original) && original != CAVE_SCENE)
                EditorSceneManager.OpenScene(original, OpenSceneMode.Single);

            bool patched = PatchBuilder();
            EditorUtility.DisplayDialog("Alertas rojas",
                $"Eliminadas {removed} alerta(s) suelta(s) en Cueva.unity.\n" +
                (patched ? "CuevaSceneBuilder.cs parcheado (ya no las vuelve a crear)." : "CuevaSceneBuilder.cs ya estaba parcheado o no se encontró la línea."), "OK");
        }

        private static bool PatchBuilder()
        {
            if (!File.Exists(BUILDER)) return false;
            string text = File.ReadAllText(BUILDER);
            const string target = "if (dangerSprite != null)";
            if (!text.Contains(target) || text.Contains("false && dangerSprite != null")) return false;
            text = text.Replace(target, "if (false && dangerSprite != null) // alertas fijas desactivadas (sin propósito)");
            File.WriteAllText(BUILDER, text);
            AssetDatabase.ImportAsset(BUILDER);
            return true;
        }
    }
}
