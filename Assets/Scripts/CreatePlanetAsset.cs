#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class CreatePlanetAsset
{
    [MenuItem("Assets/Create/Planet/Planet Data (code)")]
    public static void CreateMyAsset()
    {
        PlanetData asset = ScriptableObject.CreateInstance<PlanetData>();
        AssetDatabase.CreateAsset(asset, "Assets/PlanetData.asset");
        AssetDatabase.SaveAssets();
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;
    }
}
#endif
