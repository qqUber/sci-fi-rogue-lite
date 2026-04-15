#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

namespace SciFiRogueLiteEditorTools
{
    /// <summary>
    /// Editor script to analyze and clean up unused dependencies.
    /// Run from Unity menu: GSD Tools > Analyze Dependencies
    /// </summary>
    public static class DependencyAnalyzer
    {
        [MenuItem("GSD Tools/Analyze Dependencies")]
        public static void AnalyzeDependencies()
        {
            Debug.Log("=== Dependency Analysis ===");

            // 1. Check Input System samples
            AnalyzeInputSystemSamples();

            // 2. Check TextMesh Pro examples
            AnalyzeTextMeshProExamples();

            // 3. Check Netcode samples
            AnalyzeNetcodeSamples();

            // 4. Check Steamworks.NET
            AnalyzeSteamworks();

            // 5. Check 2D Space Kit
            Analyze2DSpaceKit();

            Debug.Log("=== Analysis Complete ===");
            Debug.Log("Run 'GSD Tools > Generate Cleanup Report' for detailed recommendations.");
        }

        private static void AnalyzeInputSystemSamples()
        {
            string samplesPath = "Assets/Samples/Input System";
            if (AssetDatabase.IsValidFolder(samplesPath))
            {
                string[] subfolders = AssetDatabase.GetSubFolders(samplesPath);
                long totalSize = GetFolderSize(samplesPath);

                Debug.Log($"[Input System Samples] Found {subfolders.Length} sample folders, ~{FormatBytes(totalSize)}");
                Debug.Log("  - These are optional samples for testing Input System features");
                Debug.Log("  - Safe to delete if not needed for reference");
            }
        }

        private static void AnalyzeTextMeshProExamples()
        {
            string examplesPath = "Assets/TextMesh Pro/Examples & Extras";
            if (AssetDatabase.IsValidFolder(examplesPath))
            {
                long totalSize = GetFolderSize(examplesPath);
                Debug.Log($"[TextMesh Pro Examples] Found, ~{FormatBytes(totalSize)}");
                Debug.Log("  - Contains example scenes and fonts");
                Debug.Log("  - Safe to delete if not needed for reference");
            }
        }

        private static void AnalyzeNetcodeSamples()
        {
            string samplesPath = "Assets/Samples/Netcode for GameObjects";
            if (AssetDatabase.IsValidFolder(samplesPath))
            {
                long totalSize = GetFolderSize(samplesPath);
                Debug.Log($"[Netcode Samples] Found, ~{FormatBytes(totalSize)}");
                Debug.Log("  - Contains Bootstrap samples for multiplayer");
                Debug.Log("  - Keep if planning multiplayer, otherwise safe to delete");
            }
        }

        private static void AnalyzeSteamworks()
        {
            string steamworksPath = "Assets/com.rlabrecque.steamworks.net";
            if (AssetDatabase.IsValidFolder(steamworksPath))
            {
                long totalSize = GetFolderSize(steamworksPath);
                Debug.Log($"[Steamworks.NET] Found, ~{FormatBytes(totalSize)}");
                Debug.Log("  - Required for Steam integration (achievements, cloud saves)");
                Debug.Log("  - Keep for Steam Deck target platform");
            }
        }

        private static void Analyze2DSpaceKit()
        {
            string spaceKitPath = "Assets/2D Space Kit";
            if (AssetDatabase.IsValidFolder(spaceKitPath))
            {
                long totalSize = GetFolderSize(spaceKitPath);
                Debug.Log($"[2D Space Kit] Found, ~{FormatBytes(totalSize)}");
                Debug.Log("  - Third-party space shooter assets");
                Debug.Log("  - Contains sprites, scripts, and example scene");
                Debug.Log("  - Review if assets are being used in game");
            }
        }

        [MenuItem("GSD Tools/Generate Cleanup Report")]
        public static void GenerateCleanupReport()
        {
            string reportPath = "Assets/DEPENDENCY_CLEANUP_REPORT.md";
            string report = GenerateReportContent();
            File.WriteAllText(reportPath, report);
            AssetDatabase.Refresh();
            Debug.Log($"[DependencyAnalyzer] Report generated: {reportPath}");
        }

        private static string GenerateReportContent()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("# Dependency Cleanup Report");
            sb.AppendLine($"Generated: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine("## Summary");
            sb.AppendLine();
            sb.AppendLine("This report identifies potentially unused assets that can be safely removed to reduce project size.");
            sb.AppendLine();
            sb.AppendLine("## Optional Samples (Safe to Delete)");
            sb.AppendLine();
            sb.AppendLine("### Input System Samples");
            sb.AppendLine("- **Path**: `Assets/Samples/Input System/1.19.0/`");
            sb.AppendLine("- **Size**: ~" + FormatBytes(GetFolderSize("Assets/Samples/Input System")));
            sb.AppendLine("- **Purpose**: Reference examples for Input System features");
            sb.AppendLine("- **Action**: Delete if not needed for learning Input System");
            sb.AppendLine("- **Delete**: `Assets/Samples/Input System` folder");
            sb.AppendLine();
            sb.AppendLine("### TextMesh Pro Examples");
            sb.AppendLine("- **Path**: `Assets/TextMesh Pro/Examples & Extras/`");
            sb.AppendLine("- **Size**: ~" + FormatBytes(GetFolderSize("Assets/TextMesh Pro/Examples & Extras")));
            sb.AppendLine("- **Purpose**: Example scenes and fonts");
            sb.AppendLine("- **Action**: Delete if not needed for reference");
            sb.AppendLine("- **Delete**: `Assets/TextMesh Pro/Examples & Extras` folder");
            sb.AppendLine();
            sb.AppendLine("### Netcode for GameObjects Samples");
            sb.AppendLine("- **Path**: `Assets/Samples/Netcode for GameObjects/2.11.0/`");
            sb.AppendLine("- **Size**: ~" + FormatBytes(GetFolderSize("Assets/Samples/Netcode for GameObjects")));
            sb.AppendLine("- **Purpose**: Multiplayer Bootstrap samples");
            sb.AppendLine("- **Action**: Keep if planning multiplayer, otherwise delete");
            sb.AppendLine("- **Delete**: `Assets/Samples/Netcode for GameObjects` folder");
            sb.AppendLine();
            sb.AppendLine("## Required Dependencies (Keep)");
            sb.AppendLine();
            sb.AppendLine("### Steamworks.NET");
            sb.AppendLine("- **Path**: `Assets/com.rlabrecque.steamworks.net/`");
            sb.AppendLine("- **Purpose**: Steam integration (achievements, cloud saves, Steam Deck)");
            sb.AppendLine("- **Action**: **KEEP** - Required for target platform");
            sb.AppendLine();
            sb.AppendLine("### Input System Package");
            sb.AppendLine("- **Package**: `com.unity.inputsystem` v1.19.0");
            sb.AppendLine("- **Purpose**: New input handling for gamepad/keyboard/mouse");
            sb.AppendLine("- **Action**: **KEEP** - Core gameplay input");
            sb.AppendLine();
            sb.AppendLine("### TextMesh Pro");
            sb.AppendLine("- **Package**: `com.unity.textmeshpro`");
            sb.AppendLine("- **Purpose**: UI text rendering");
            sb.AppendLine("- **Action**: **KEEP** - Required for UI");
            sb.AppendLine();
            sb.AppendLine("## Review Required");
            sb.AppendLine();
            sb.AppendLine("### 2D Space Kit");
            sb.AppendLine("- **Path**: `Assets/2D Space Kit/`");
            sb.AppendLine("- **Size**: ~" + FormatBytes(GetFolderSize("Assets/2D Space Kit")));
            sb.AppendLine("- **Purpose**: Third-party space shooter assets");
            sb.AppendLine("- **Action**: Review if sprites/scripts are used in game");
            sb.AppendLine("- **Note**: Contains `ExampleShipControl.cs`, `ParallaxLayer.cs`, etc.");
            sb.AppendLine();
            sb.AppendLine("## Estimated Space Savings");
            sb.AppendLine();
            long samplesSize = GetFolderSize("Assets/Samples");
            long tmpExamplesSize = GetFolderSize("Assets/TextMesh Pro/Examples & Extras");
            sb.AppendLine($"- Input System Samples: {FormatBytes(GetFolderSize("Assets/Samples/Input System"))}");
            sb.AppendLine($"- TextMesh Pro Examples: {FormatBytes(tmpExamplesSize)}");
            sb.AppendLine($"- Netcode Samples: {FormatBytes(GetFolderSize("Assets/Samples/Netcode for GameObjects"))}");
            sb.AppendLine($"- **Total Potential Savings**: {FormatBytes(samplesSize + tmpExamplesSize)}");
            sb.AppendLine();
            sb.AppendLine("## Cleanup Commands");
            sb.AppendLine();
            sb.AppendLine("Run these in Unity Editor after backup:");
            sb.AppendLine("```");
            sb.AppendLine("// Delete optional samples (WARNING: Cannot undo)");
            sb.AppendLine("AssetDatabase.DeleteAsset(\"Assets/Samples/Input System\");");
            sb.AppendLine("AssetDatabase.DeleteAsset(\"Assets/TextMesh Pro/Examples & Extras\");");
            sb.AppendLine("AssetDatabase.DeleteAsset(\"Assets/Samples/Netcode for GameObjects\");");
            sb.AppendLine("```");
            sb.AppendLine();
            sb.AppendLine("## Notes");
            sb.AppendLine("- Always backup project before deleting assets");
            sb.AppendLine("- Some samples may be referenced by other assets");
            sb.AppendLine("- Check for compilation errors after cleanup");

            return sb.ToString();
        }

        private static long GetFolderSize(string path)
        {
            if (!Directory.Exists(path))
                return 0;

            long size = 0;
            string[] files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
            foreach (string file in files)
            {
                FileInfo info = new FileInfo(file);
                size += info.Length;
            }
            return size;
        }

        private static string FormatBytes(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double len = bytes;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}
#endif
