#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using Overworldly.UI;

namespace Overworldly.EditorTools
{
    public static class UIPlaygroundValidator
    {
        private const string ScenePath = "Assets/_Project/Scenes/UI_Playground.unity";

        [MenuItem("Tools/Overworldly/Validate UI Playground")]
        public static void Validate()
        {
            bool passed = ValidateScene();
            if (passed) Debug.Log("UI Playground validation passed.");
            else Debug.LogError("UI Playground validation failed. See errors above.");
        }

        public static bool ValidateScene()
        {
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath))
            {
                Debug.LogError("UI Playground scene is missing. Run Build UI Playground first.");
                return false;
            }

            foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
            {
                if (buildScene.enabled && buildScene.path == ScenePath)
                {
                    Debug.LogError("UI Playground is a validation-only scene and must not be included in player Build Settings.");
                    return false;
                }
            }

            Scene previous = SceneManager.GetActiveScene();
            bool opened = previous.path != ScenePath;
            Scene scene = opened
                ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive)
                : previous;
            int errors = 0;

            ValidateButtonPrefab("GameButton_Base", null, ref errors);
            ValidateButtonPrefab("BuyButton", typeof(BuyButton), ref errors);
            ValidateButtonPrefab("UpgradeButton", typeof(UpgradeButton), ref errors);
            ValidateButtonPrefab("BackButton", typeof(BackButton), ref errors);

            try
            {
                GameObject root = FindRoot(scene, "UI_Root");
                GameObject services = FindRoot(scene, "UI_Services");
                GameObject eventSystem = FindRoot(scene, "EventSystem");
                GameObject actions = FindRoot(scene, "UI_PlaygroundActions");

                if (root == null || services == null || eventSystem == null || actions == null)
                    errors++;

                if (root != null)
                {
                    Canvas canvas = root.GetComponent<Canvas>();
                    CanvasScaler scaler = root.GetComponent<CanvasScaler>();
                    GraphicRaycaster raycaster = root.GetComponent<GraphicRaycaster>();
                    if (canvas == null || scaler == null || raycaster == null)
                    {
                        Debug.LogError("UI_Root requires Canvas, CanvasScaler, and GraphicRaycaster.");
                        errors++;
                    }

                    Transform safeArea = root.transform.Find("SafeArea");
                    if (safeArea == null || safeArea.GetComponent<SafeAreaFitter>() == null)
                    {
                        Debug.LogError("SafeArea must have SafeAreaFitter.");
                        errors++;
                    }

                    foreach (string screenName in new[] { "Screen_Hub", "Screen_Character", "Screen_Settings" })
                    {
                        Transform screen = safeArea == null ? null : safeArea.Find(screenName);
                        if (screen == null || screen.GetComponent<ScreenView>() == null)
                        {
                            Debug.LogError(screenName + " is missing or has no ScreenView.");
                            errors++;
                        }
                    }

                    Transform hub = safeArea == null ? null : safeArea.Find("Screen_Hub");
                    if (hub != null)
                    {
                        RequireComponent<GameButton>(hub, "CharacterButton", ref errors);
                        RequireComponent<GameButton>(hub, "SettingsButton", ref errors);
                        RequireComponent<GameButton>(hub, "ResetPreviewButton", ref errors);
                        RequireComponent<TMP_Text>(hub, "Feedback", ref errors);
                    }

                    Transform character = safeArea == null ? null : safeArea.Find("Screen_Character");
                    if (character != null)
                    {
                        RequireComponent<GameButton>(character, "BackButton", ref errors);
                        RequireComponent<GameButton>(character, "UpgradeButton", ref errors);
                        RequireComponent<GameButton>(character, "BuyButton", ref errors);
                        if (character.Find("UpgradeButton") != null &&
                            character.Find("UpgradeButton").GetComponent<UpgradeButton>() == null)
                        {
                            Debug.LogError("UpgradeButton wrapper is missing.");
                            errors++;
                        }
                        if (character.Find("BuyButton") != null &&
                            character.Find("BuyButton").GetComponent<BuyButton>() == null)
                        {
                            Debug.LogError("BuyButton wrapper is missing.");
                            errors++;
                        }
                    }
                }

                if (services != null)
                {
                    NavigationCoordinator navigation = services.GetComponent<NavigationCoordinator>();
                    ModalCoordinator modals = services.GetComponent<ModalCoordinator>();
                    AndroidBackInput back = services.GetComponent<AndroidBackInput>();
                    ConfirmationDialog dialog = services.GetComponent<ConfirmationDialog>();
                    if (navigation == null || modals == null || back == null || dialog == null)
                    {
                        Debug.LogError("UI_Services requires NavigationCoordinator, ModalCoordinator, AndroidBackInput, and ConfirmationDialog.");
                        errors++;
                    }
                }

                if (eventSystem != null)
                {
                    UnityEngine.EventSystems.EventSystem system =
                        eventSystem.GetComponent<UnityEngine.EventSystems.EventSystem>();
                    UnityEngine.InputSystem.UI.InputSystemUIInputModule module =
                        eventSystem.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
                    if (system == null || module == null)
                    {
                        Debug.LogError("EventSystem requires EventSystem and InputSystemUIInputModule.");
                        errors++;
                    }
                    else if (module.actionsAsset == null)
                    {
                        Debug.LogError("InputSystemUIInputModule has no actions asset.");
                        errors++;
                    }
                }

                if (TMP_Settings.instance == null || TMP_Settings.defaultFontAsset == null)
                {
                    Debug.LogError("TextMeshPro default font is missing. Import TMP Essential Resources.");
                    errors++;
                }
            }
            finally
            {
                if (opened)
                    EditorSceneManager.CloseScene(scene, true);
            }

            return errors == 0;
        }

        private static void ValidateButtonPrefab(string prefabName, System.Type wrapperType, ref int errors)
        {
            string prefabPath = "Assets/_Project/UI/Prefabs/" + prefabName + ".prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogError("Required shared UI prefab is missing: " + prefabPath);
                errors++;
                return;
            }

            Button button = prefab.GetComponent<Button>();
            Image image = prefab.GetComponent<Image>();
            GameButton gameButton = prefab.GetComponent<GameButton>();
            if (button == null || image == null || gameButton == null)
            {
                Debug.LogError(prefabName + " must contain Button, Image, and GameButton components.");
                errors++;
                return;
            }

            SerializedObject serialized = new SerializedObject(gameButton);
            if (serialized.FindProperty("button").objectReferenceValue != button ||
                serialized.FindProperty("background").objectReferenceValue != image ||
                serialized.FindProperty("label").objectReferenceValue == null)
            {
                Debug.LogError(prefabName + " has incomplete GameButton serialized references.");
                errors++;
            }

            if (wrapperType != null && prefab.GetComponent(wrapperType) == null)
            {
                Debug.LogError(prefabName + " is missing its " + wrapperType.Name + " wrapper.");
                errors++;
            }
        }

        private static GameObject FindRoot(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.name == name) return root;
            Debug.LogError("UI Playground root is missing: " + name);
            return null;
        }

        private static void RequireComponent<T>(Transform parent, string childName, ref int errors)
            where T : Component
        {
            Transform child = parent.Find(childName);
            if (child == null || child.GetComponent<T>() == null)
            {
                Debug.LogError(parent.name + "/" + childName + " requires " + typeof(T).Name + ".");
                errors++;
            }
        }
    }
}
#endif
