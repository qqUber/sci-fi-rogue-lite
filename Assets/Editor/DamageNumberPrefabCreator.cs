#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

namespace SciFiRogueLiteEditorTools
{
/// <summary>
/// Editor utility to create the DamageNumber prefab.
/// Run from menu: Tools > Create Damage Number Prefab
/// </summary>
public class DamageNumberPrefabCreator
{
    [MenuItem("Tools/Create Damage Number Prefab")]
    public static void CreateDamageNumberPrefab()
    {
        // Create the GameObject
        GameObject damageNumberGO = new GameObject("DamageNumber");
        
        // Add TextMeshProUGUI component
        var tmpText = damageNumberGO.AddComponent<TextMeshProUGUI>();
        tmpText.text = "0";
        tmpText.fontSize = 24;
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.color = Color.white;
        
        // Add CanvasGroup component
        CanvasGroup canvasGroup = damageNumberGO.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = false; // T-02-02-04: Never block player input
        
        // Add DamageNumber component
        DamageNumber damageNumber = damageNumberGO.AddComponent<DamageNumber>();
        
        // Set RectTransform properties
        RectTransform rectTransform = damageNumberGO.GetComponent<RectTransform>();
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = Vector2.zero;
        
        // Ensure directory exists
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/UI"))
        {
            AssetDatabase.CreateFolder("Assets/Prefabs", "UI");
        }
        
        // Save as prefab
        string prefabPath = "Assets/Prefabs/UI/DamageNumber.prefab";
        PrefabUtility.SaveAsPrefabAsset(damageNumberGO, prefabPath);
        
        // Clean up scene object
        Object.DestroyImmediate(damageNumberGO);
        
        Debug.Log($"[DamageNumberPrefabCreator] Created prefab at: {prefabPath}");
        Debug.Log($"[DamageNumberPrefabCreator] Components: TMP_Text, CanvasGroup, DamageNumber");
        Debug.Log($"[DamageNumberPrefabCreator] Settings: Font Size 24-48 (adjustable), Alpha 1.0, blocksRaycasts=false");
        
        // Select the prefab in Project window
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
    }
}
}
#endif
