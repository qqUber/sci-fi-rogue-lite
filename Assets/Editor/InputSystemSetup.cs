#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.EventSystems;

namespace SciFiRogueLiteEditorTools
{
    public static class InputSystemSetup
    {
        [MenuItem("GSD Tools/Setup Input System")]
        public static void SetupInputSystem()
        {
            Debug.Log("[InputSystemSetup] Starting Input System configuration...");
            SetupEventSystem();
            VerifyInputActions();
            Debug.Log("[InputSystemSetup] Input System configuration COMPLETE!");
            Debug.Log("[InputSystemSetup] Ensure Project Settings > Player > Active Input Handling is set to 'Both' or 'Input System Package (New)'");
        }

        private static void SetupEventSystem()
        {
            EventSystem eventSystem = Object.FindAnyObjectByType<EventSystem>();

            if (eventSystem == null)
            {
                GameObject eventSystemGO = new GameObject("EventSystem");
                eventSystem = eventSystemGO.AddComponent<EventSystem>();
                AddInputSystemUIModule(eventSystemGO);
                Debug.Log("[InputSystemSetup] Created new EventSystem with InputSystemUIInputModule");
            }
            else
            {
                var inputModule = eventSystem.GetComponent("InputSystemUIInputModule");
                if (inputModule == null)
                {
                    var standaloneModule = eventSystem.GetComponent("StandaloneInputModule");
                    if (standaloneModule != null)
                    {
                        Object.DestroyImmediate(standaloneModule);
                        Debug.Log("[InputSystemSetup] Removed old StandaloneInputModule");
                    }
                    AddInputSystemUIModule(eventSystem.gameObject);
                    Debug.Log("[InputSystemSetup] Added InputSystemUIInputModule to existing EventSystem");
                }
                else
                {
                    Debug.Log("[InputSystemSetup] EventSystem already has InputSystemUIInputModule - OK");
                }
            }
        }

        private static void AddInputSystemUIModule(GameObject target)
        {
            var inputSystemAssembly = System.AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "Unity.InputSystem");

            if (inputSystemAssembly == null)
            {
                Debug.LogError("[InputSystemSetup] Unity.InputSystem assembly not found. Is the Input System package installed?");
                return;
            }

            var moduleType = inputSystemAssembly.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule");
            if (moduleType != null)
            {
                target.AddComponent(moduleType);
            }
            else
            {
                Debug.LogError("[InputSystemSetup] InputSystemUIInputModule type not found in Input System assembly.");
            }
        }

        private static void VerifyInputActions()
        {
            string[] guids = AssetDatabase.FindAssets("InputSystem_Actions t:InputActionAsset");

            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                Debug.Log($"[InputSystemSetup] Found Input Actions asset: {path}");

                var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>(path);
                if (asset != null)
                {
                    var moveAction = asset.FindAction("Move");
                    var lookAction = asset.FindAction("Look");
                    var attackAction = asset.FindAction("Attack");

                    if (moveAction != null && lookAction != null && attackAction != null)
                    {
                        Debug.Log("[InputSystemSetup] Input Actions verified: Move, Look, Attack - OK");
                    }
                    else
                    {
                        Debug.LogWarning($"[InputSystemSetup] Missing actions: Move={moveAction != null}, Look={lookAction != null}, Attack={attackAction != null}");
                    }
                }
            }
            else
            {
                Debug.LogWarning("[InputSystemSetup] No InputSystem_Actions.asset found. Create one via Create > Input Actions.");
            }
        }

        [MenuItem("GSD Tools/Verify Input System Setup")]
        public static void VerifySetup()
        {
            Debug.Log("=== Input System Verification ===");

            EventSystem eventSystem = Object.FindAnyObjectByType<EventSystem>();
            if (eventSystem != null)
            {
                var inputModule = eventSystem.GetComponent("InputSystemUIInputModule");
                Debug.Log($"EventSystem: {eventSystem.name}, InputModule: {(inputModule != null ? "InputSystemUIInputModule" : "Other/None")}");
            }
            else
            {
                Debug.LogWarning("No EventSystem found in scene!");
            }

            string[] guids = AssetDatabase.FindAssets("InputSystem_Actions t:InputActionAsset");
            Debug.Log($"Input Actions Asset: {(guids.Length > 0 ? "Found" : "NOT FOUND")}");

            var player = Object.FindAnyObjectByType<SciFiRogueLite.Combat.PlayerController>();
            if (player != null)
            {
                Debug.Log($"PlayerController found: {player.name}");
            }
            else
            {
                Debug.LogWarning("No PlayerController found in scene!");
            }

            Debug.Log("=== Verification Complete ===");
        }
    }
}
#endif
