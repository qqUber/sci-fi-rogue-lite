using UnityEditor;
using UnityEngine;

namespace SciFiRogueLite.Editor
{
    /// <summary>
    /// Editor tool for building asset bundles for modding support.
    /// </summary>
    public class AssetBundleBuilder
    {
        [MenuItem("Assets/Build Asset Bundles")]
        public static void BuildAllAssetBundles()
        {
            string outputPath = "AssetBundles";
            System.IO.Directory.CreateDirectory(outputPath);
            
            BuildPipeline.BuildAssetBundles(outputPath, 
                BuildAssetBundleOptions.None, 
                BuildTarget.StandaloneWindows64);
            
            Debug.Log("Asset bundles built successfully to: " + outputPath);
        }
    }
}