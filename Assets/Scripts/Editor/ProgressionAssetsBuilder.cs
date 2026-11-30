using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using TMPro;

namespace Peakingu.EditorTools
{
    public static class ProgressionAssetsBuilder
    {
        private const string COIN_PREFAB_PATH = "Assets/Prefabs/Coin.prefab";
        private const string COIN_SECRET_PREFAB_PATH = "Assets/Prefabs/Coin_Secret.prefab";
        private const string CARTEL_SPRITE_PATH = "Assets/Sprites/Clean/Decor/cartel.png";
        private const string CARTEL_PREFAB_PATH = "Assets/Prefabs/Cartel.prefab";

        [MenuItem("Tools/Peakingu/Construir Prefabs Progresion (Coin_Secret + Cartel + Merchant)")]
        public static void BuildAll()
        {
            BuildCoinSecretPrefab();
            BuildCartelPrefab();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ProgressionAssetsBuilder] SUCCESS: Coin_Secret.prefab y Cartel.prefab creados.");
        }

        public static void BuildCoinSecretPrefab()
        {
            var baseCoin = AssetDatabase.LoadAssetAtPath<GameObject>(COIN_PREFAB_PATH);
            if (baseCoin == null)
            {
                Debug.LogError($"[ProgressionAssetsBuilder] No se encontró {COIN_PREFAB_PATH}");
                return;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(baseCoin);
            instance.name = "Coin_Secret";
            instance.transform.localScale = new Vector3(0.90f, 0.90f, 1f);

            var sr = instance.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = new Color(0.95f, 0.55f, 1f, 1f); // Tinte dorado/violeta distintivo
                sr.sortingOrder = 2;
            }

            var coinComp = instance.GetComponent<Coin>();
            if (coinComp != null)
            {
                var so = new SerializedObject(coinComp);
                var valProp = so.FindProperty("value");
                if (valProp != null) valProp.intValue = 5;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // Pequeño destello Light2D
            var glowObj = new GameObject("SecretCoin_Sparkle");
            glowObj.layer = instance.layer;
            glowObj.transform.SetParent(instance.transform, false);
            var light2D = glowObj.AddComponent<Light2D>();
            light2D.lightType = Light2D.LightType.Point;
            light2D.color = new Color(0.90f, 0.45f, 1f, 1f);
            light2D.intensity = 0.85f;
            light2D.pointLightInnerRadius = 0.15f;
            light2D.pointLightOuterRadius = 1.35f;
            light2D.falloffIntensity = 0.65f;

            PrefabUtility.SaveAsPrefabAsset(instance, COIN_SECRET_PREFAB_PATH);
            Object.DestroyImmediate(instance);
            Debug.Log($"[ProgressionAssetsBuilder] {COIN_SECRET_PREFAB_PATH} creado (value=5, escala 0.9, tinte dorado/violeta + destello).");
        }

        public static void BuildCartelPrefab()
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CARTEL_SPRITE_PATH);
            var font = PixelFontSetup.GetBodyFont();

            var root = new GameObject("Cartel");
            var sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = "Environment";
            sr.sortingOrder = 2;

            // WorldSpace Canvas sobre la tabla del cartel
            var canvasObj = new GameObject("Canvas_Cartel");
            canvasObj.transform.SetParent(root.transform, false);
            canvasObj.transform.localPosition = new Vector3(0f, 0.88f, 0f);
            canvasObj.transform.localScale = new Vector3(0.01f, 0.01f, 1f);

            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingLayerName = "Foreground";
            canvas.sortingOrder = 10;

            var rtCanvas = canvasObj.GetComponent<RectTransform>();
            rtCanvas.sizeDelta = new Vector2(180f, 80f);

            var textObj = new GameObject("Text_Cartel");
            textObj.transform.SetParent(canvasObj.transform, false);
            var rtText = textObj.AddComponent<RectTransform>();
            rtText.anchorMin = Vector2.zero;
            rtText.anchorMax = Vector2.one;
            rtText.offsetMin = new Vector2(8f, 8f);
            rtText.offsetMax = new Vector2(-8f, -8f);

            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = "F = Dash";
            tmp.fontSize = 24f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = new Color(1f, 0.96f, 0.88f, 1f);
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.Normal;

            var shadow = textObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.05f, 0.12f, 0.24f, 0.9f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);

            var sign = root.AddComponent<SignPost>();
            sign.ConfigureInEditor(tmp, "F = Dash");

            PrefabUtility.SaveAsPrefabAsset(root, CARTEL_PREFAB_PATH);
            Object.DestroyImmediate(root);
            Debug.Log($"[ProgressionAssetsBuilder] {CARTEL_PREFAB_PATH} creado con sprite cartel.png y TextMeshPro PixelifySans.");
        }
    }
}
