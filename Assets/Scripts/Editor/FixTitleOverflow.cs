using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Peakingu.EditorTools
{
    /// <summary>
    /// Arregla los títulos que se parten en dos líneas ("¡VICTORI" / "A!") con la fuente Press Start 2P.
    /// Causa: el texto ocupa casi todo el ancho de la caja (p. ej. 10 letras x 56 px = 560 px en una caja de 560)
    /// y TextMeshPro baja la última letra. Solución: caja casi tan ancha como el panel, sin salto de línea
    /// y con autoajuste de tamaño (así también caben "¡CUMBRE ALCANZADA!" y "¡LLEGASTE A CASA!").
    /// Uso: Tools > Peakingu > Arreglar títulos cortados (Victoria, Pausa...).
    /// Procesa HUD.prefab, Final.unity, Menu.unity y todas las escenas de nivel. Se puede repetir sin problema.
    /// </summary>
    public static class FixTitleOverflow
    {
        private const string HUD_PREFAB = "Assets/Prefabs/HUD.prefab";

        [MenuItem("Tools/Peakingu/Arreglar títulos cortados (Victoria, Pausa...)")]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string original = EditorSceneManager.GetActiveScene().path;
            int total = 0;

            // 1) Prefab del HUD (lo usan todos los niveles)
            var root = PrefabUtility.LoadPrefabContents(HUD_PREFAB);
            try
            {
                int n = FixIn(root.transform);
                if (n > 0) PrefabUtility.SaveAsPrefabAsset(root, HUD_PREFAB);
                total += n;
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }

            // 2) Escenas (Final tiene el panel desempacado; el resto por si hay overrides)
            foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                int n = 0;
                foreach (var r in scene.GetRootGameObjects()) n += FixIn(r.transform);
                if (n > 0)
                {
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log($"[FixTitleOverflow] {path}: {n} título(s) ajustado(s).");
                    total += n;
                }
            }

            if (!string.IsNullOrEmpty(original)) EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("Títulos", $"Listo: {total} título(s) ajustado(s).", "OK");
        }

        private static int FixIn(Transform root)
        {
            int count = 0;
            var list = new List<TextMeshProUGUI>(root.GetComponentsInChildren<TextMeshProUGUI>(true));
            foreach (var t in list)
            {
                if (!t.name.StartsWith("Title")) continue;

                var rt = t.rectTransform;
                var parentRt = rt.parent as RectTransform;
                if (parentRt != null && parentRt.rect.width > 100f)
                {
                    // Caja casi tan ancha como el panel que la contiene
                    rt.sizeDelta = new Vector2(parentRt.rect.width - 40f, Mathf.Max(rt.sizeDelta.y, 64f));
                }

                float max = t.fontSize;
                t.enableAutoSizing = true;
                t.fontSizeMax = Mathf.Max(max, 20f);
                t.fontSizeMin = 14f;
                t.textWrappingMode = TextWrappingModes.NoWrap;
                t.overflowMode = TextOverflowModes.Overflow;
                t.alignment = TextAlignmentOptions.Center;
                EditorUtility.SetDirty(t);
                count++;
            }
            return count;
        }
    }
}
