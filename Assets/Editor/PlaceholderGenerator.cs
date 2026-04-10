// Editor script to generate placeholder sprites
// Run from Unity menu: Tools > Generate Placeholders
using UnityEngine;
using UnityEditor;
using System.IO;

public class PlaceholderGenerator
{
    [MenuItem("Tools/Generate Placeholders")]
    public static void GeneratePlaceholders()
    {
        string spritesPath = "Assets/Art/Sprites";
        if (!AssetDatabase.IsValidFolder(spritesPath))
            AssetDatabase.CreateFolder("Assets/Art", "Sprites");

        // Player - white square
        CreatePlaceholderTexture(spritesPath + "/player.png", Color.white, 32, 32);
        
        // Enemies
        CreatePlaceholderTexture(spritesPath + "/enemy_fast.png", Color.red, 24, 24);
        CreatePlaceholderTexture(spritesPath + "/enemy_slow.png", new Color(1f, 0.5f, 0f), 32, 32);
        CreatePlaceholderTexture(spritesPath + "/enemy_ranged.png", new Color(0.6f, 0.2f, 0.8f), 28, 28);
        
        // Projectile
        CreatePlaceholderTexture(spritesPath + "/projectile.png", Color.yellow, 8, 16);
        
        // Hit effect
        CreatePlaceholderTexture(spritesPath + "/hit_effect.png", Color.white, 16, 16);
        
        // Scrap metal
        CreatePlaceholderTexture(spritesPath + "/scrap.png", new Color(0.7f, 0.7f, 0.7f), 16, 16);

        // Create material
        string materialsPath = "Assets/Materials";
        if (!AssetDatabase.IsValidFolder(materialsPath))
            AssetDatabase.CreateFolder("Assets", "Materials");

        Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
        if (litShader == null) litShader = Shader.Find("URP/Lit");
        if (litShader == null) litShader = Shader.Find("Sprites/Default");
        
        Material defaultMat = new Material(litShader);
        defaultMat.SetColor("_BaseColor", Color.white);
        AssetDatabase.CreateAsset(defaultMat, materialsPath + "/DefaultLit.mat");

        AssetDatabase.Refresh();
        Debug.Log("[PlaceholderGenerator] Sprites and material created!");
    }

    private static void CreatePlaceholderTexture(string path, Color color, int width, int height)
    {
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[width * height];
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float cx = x - width / 2f;
                float cy = y - height / 2f;
                float dist = Mathf.Sqrt(cx * cx + cy * cy) / (width / 2f);
                pixels[y * width + x] = dist <= 0.5f ? color : Color.clear;
            }
        }
        
        tex.SetPixels(pixels);
        tex.Apply();
        
        byte[] bytes = tex.EncodeToPNG();
        File.WriteAllBytes(path, bytes);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.Default);
        
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        importer.spritePixelsPerUnit = 32;
        importer.textureType = TextureImporterType.Sprite;
        importer.SaveAndReimport();
        
        Object.DestroyImmediate(tex);
    }
}