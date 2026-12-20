#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Overworldly.UI;

namespace Overworldly.EditorTools
{
    /// <summary>Generates a disposable validation scene for the reusable runtime UI foundation.</summary>
    public static class UIPlaygroundBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/UI_Playground.unity";
        private const string PrefabFolder = "Assets/_Project/UI/Prefabs";
        private const string SceneMenu = "Tools/Overworldly/Build UI Playground";

        [MenuItem(SceneMenu)]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            BridgeRunPrototypeBuilder.EnsureTmpEssentialResources();
            EnsureFolder("Assets/_Project/Scenes");
            EnsureFolder(PrefabFolder);
            BuildSharedButtonPrefabs();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem));
            InputSystemUIInputModule inputModule = eventSystem.AddComponent<InputSystemUIInputModule>();
            inputModule.AssignDefaultActions();

            GameObject canvasObject = new GameObject("UI_Root", typeof(RectTransform));
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();

            GameObject safeAreaObject = CreateRect("SafeArea", canvasObject.transform,
                new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            safeAreaObject.AddComponent<SafeAreaFitter>();

            GameObject hub = CreateScreen("Screen_Hub", safeAreaObject.transform, true);
            GameObject character = CreateScreen("Screen_Character", safeAreaObject.transform, false);
            GameObject settings = CreateScreen("Screen_Settings", safeAreaObject.transform, false);

            BuildHubScreen(hub.transform);
            BuildCharacterScreen(character.transform);
            BuildSettingsScreen(settings.transform);

            GameObject modalDimmer = CreateRect("ModalDimmer", safeAreaObject.transform,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image dimmerImage = modalDimmer.AddComponent<Image>();
            dimmerImage.color = new Color(0.015f, 0.025f, 0.045f, 0.72f);
            modalDimmer.SetActive(false);

            GameObject modalLayer = CreateRect("ModalLayer", safeAreaObject.transform,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            GameObject modalPanel = CreatePanel("ConfirmationModal", modalLayer.transform,
                new Vector2(620f, 360f), new Color(0.055f, 0.085f, 0.13f, 1f));
            CreateText("ModalTitle", modalPanel.transform, "CONFIRM ACTION",
                new Vector2(0f, 112f), new Vector2(540f, 54f), 32f, TextAlignmentOptions.Center);
            TMP_Text consequence = CreateText("Consequence", modalPanel.transform,
                "The sample screen will be reset. No player data is changed.",
                new Vector2(0f, 34f), new Vector2(520f, 90f), 22f, TextAlignmentOptions.Center);

            GameButton confirmButton = CreateButton("ConfirmButton", modalPanel.transform,
                "CONFIRM", new Vector2(-140f, -118f), new Vector2(230f, 64f), GameButtonStyle.Destructive);
            GameButton cancelButton = CreateButton("CancelButton", modalPanel.transform,
                "CANCEL", new Vector2(140f, -118f), new Vector2(230f, 64f), GameButtonStyle.Secondary);

            GameObject services = new GameObject("UI_Services");
            ModalCoordinator modals = services.AddComponent<ModalCoordinator>();
            SetObject(modals, "dimmer", modalDimmer);

            ConfirmationDialog dialog = services.AddComponent<ConfirmationDialog>();
            SetObject(dialog, "panel", modalPanel);
            SetObject(dialog, "modalCoordinator", modals);
            SetObject(dialog, "titleLabel", modalPanel.transform.Find("ModalTitle").GetComponent<TMP_Text>());
            SetObject(dialog, "messageLabel", consequence);
            SetObject(dialog, "confirmButton", confirmButton);
            SetObject(dialog, "cancelButton", cancelButton);

            NavigationCoordinator navigation = services.AddComponent<NavigationCoordinator>();
            ConfigureNavigation(navigation, hub.GetComponent<ScreenView>(),
                character.GetComponent<ScreenView>(), settings.GetComponent<ScreenView>());

            AndroidBackInput backInput = services.AddComponent<AndroidBackInput>();
            SetObject(backInput, "modals", modals);
            SetObject(backInput, "navigation", navigation);

            GameObject actionsObject = new GameObject("UI_PlaygroundActions");
            UIPlaygroundActions actions = actionsObject.AddComponent<UIPlaygroundActions>();
            SetObject(actions, "navigation", navigation);
            SetObject(actions, "confirmation", dialog);
            SetObject(actions, "feedbackLabel", hub.transform.Find("Feedback").GetComponent<TMP_Text>());
            SetObject(actions, "characterButton", hub.transform.Find("CharacterButton").GetComponent<GameButton>());
            SetObject(actions, "settingsButton", hub.transform.Find("SettingsButton").GetComponent<GameButton>());
            SetObject(actions, "openConfirmationButton", hub.transform.Find("ResetPreviewButton").GetComponent<GameButton>());
            SetObject(actions, "backButton", character.transform.Find("BackButton").GetComponent<GameButton>());
            SetObject(actions, "settingsBackButton", settings.transform.Find("BackButton").GetComponent<GameButton>());
            SetObject(actions, "sampleUpgradeButton", character.transform.Find("UpgradeButton").GetComponent<GameButton>());
            SetObject(actions, "sampleBuyButton", character.transform.Find("BuyButton").GetComponent<GameButton>());
            SetObject(actions, "runPreviewButton", hub.transform.Find("RunPreviewButton").GetComponent<GameButton>());

            if (BridgeRunPrototypeBuilder.GetDefaultFontAsset() == null)
                Debug.LogWarning("TextMeshPro default font is missing. Verify that TMP Essential Resources are imported.");

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (!UIPlaygroundValidator.ValidateScene())
                Debug.LogError("UI Playground was generated, but validation reported errors. See the Console.");
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            Debug.Log("UI Playground generated at " + ScenePath);
        }

        private static void BuildSharedButtonPrefabs()
        {
            GameObject generationRoot = new GameObject("UI_PrefabGenerationRoot", typeof(RectTransform));
            try
            {
                GameButton baseButton = CreateButton("GameButton_Base", generationRoot.transform,
                    "ACTION", Vector2.zero, new Vector2(320f, 64f), GameButtonStyle.Primary);
                GameObject basePrefab = PrefabUtility.SaveAsPrefabAsset(
                    baseButton.gameObject, PrefabFolder + "/GameButton_Base.prefab");
                if (basePrefab == null)
                {
                    Debug.LogError("Failed to create the shared GameButton base prefab.");
                    return;
                }

                AssetDatabase.SaveAssets();
                CreateButtonVariant(generationRoot.transform, basePrefab, "BuyButton",
                    GameButtonStyle.Economy, true, false, false);
                CreateButtonVariant(generationRoot.transform, basePrefab, "UpgradeButton",
                    GameButtonStyle.Primary, false, true, false);
                CreateButtonVariant(generationRoot.transform, basePrefab, "BackButton",
                    GameButtonStyle.Tertiary, false, false, true);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            finally
            {
                Object.DestroyImmediate(generationRoot);
            }
        }

        private static void CreateButtonVariant(Transform parent, GameObject basePrefab,
            string variantName, GameButtonStyle style, bool buy, bool upgrade, bool back)
        {
            GameObject variant = PrefabUtility.InstantiatePrefab(basePrefab) as GameObject;
            if (variant == null)
            {
                Debug.LogError("Failed to instantiate shared button prefab for " + variantName + ".");
                return;
            }

            variant.name = variantName;
            variant.transform.SetParent(parent, false);
            GameButton button = variant.GetComponent<GameButton>();
            if (button == null)
            {
                Debug.LogError(variantName + " prefab is missing GameButton.");
                Object.DestroyImmediate(variant);
                return;
            }

            button.SetStyle(style);
            if (buy)
            {
                BuyButton wrapper = variant.AddComponent<BuyButton>();
                TMP_Text cost = CreateText("Cost", variant.transform, "RESOURCE COST",
                    new Vector2(0f, -42f), new Vector2(300f, 26f), 15f, TextAlignmentOptions.Center);
                SetObject(wrapper, "button", button);
                SetObject(wrapper, "costLabel", cost);
            }
            else if (upgrade)
            {
                UpgradeButton wrapper = variant.AddComponent<UpgradeButton>();
                TMP_Text cost = CreateText("Cost", variant.transform, "RESOURCE COST",
                    new Vector2(0f, -42f), new Vector2(300f, 26f), 15f, TextAlignmentOptions.Center);
                TMP_Text preview = CreateText("ValuePreview", variant.transform, "BEFORE  →  AFTER",
                    new Vector2(0f, -70f), new Vector2(300f, 26f), 14f, TextAlignmentOptions.Center);
                SetObject(wrapper, "button", button);
                SetObject(wrapper, "costLabel", cost);
                SetObject(wrapper, "valuePreviewLabel", preview);
            }
            else if (back)
            {
                BackButton wrapper = variant.AddComponent<BackButton>();
                SetObject(wrapper, "button", button);
                SetString(wrapper, "label", "BACK");
            }

            PrefabUtility.SaveAsPrefabAsset(variant, PrefabFolder + "/" + variantName + ".prefab");
        }

        private static void BuildHubScreen(Transform root)
        {
            CreateText("Title", root, "OVERWORLDLY", new Vector2(0f, 420f),
                new Vector2(900f, 70f), 42f, TextAlignmentOptions.Center);
            CreateText("Subtitle", root, "YOUR SQUAD IS WAITING", new Vector2(0f, 360f),
                new Vector2(900f, 42f), 22f, TextAlignmentOptions.Center);
            GameObject card = CreatePanel("ProgressCard", root, new Vector2(820f, 270f),
                new Color(0.08f, 0.13f, 0.20f, 0.96f));
            SetAnchoredPosition(card.GetComponent<RectTransform>(), new Vector2(0f, 120f));
            CreateText("SectorLabel", card.transform, "CURRENT SECTOR  /  01",
                new Vector2(0f, 64f), new Vector2(720f, 42f), 20f, TextAlignmentOptions.Center);
            CreateText("ProgressLabel", card.transform, "THE NEON CAUSEWAY",
                new Vector2(0f, 4f), new Vector2(720f, 62f), 34f, TextAlignmentOptions.Center);
            CreateText("ObjectiveLabel", card.transform, "Choose gates • Defeat waves • Challenge the boss",
                new Vector2(0f, -62f), new Vector2(720f, 40f), 18f, TextAlignmentOptions.Center);

            GameButton character = CreateButton("CharacterButton", root, "CHARACTER",
                new Vector2(-300f, -100f), new Vector2(240f, 64f), GameButtonStyle.Secondary);
            GameButton settings = CreateButton("SettingsButton", root, "SETTINGS",
                new Vector2(0f, -100f), new Vector2(240f, 64f), GameButtonStyle.Secondary);
            GameButton reset = CreateButton("ResetPreviewButton", root, "TEST CONFIRMATION",
                new Vector2(300f, -100f), new Vector2(280f, 64f), GameButtonStyle.Tertiary);
            GameButton run = CreateButton("RunPreviewButton", root, "RUN  /  PREVIEW",
                new Vector2(0f, -210f), new Vector2(420f, 76f), GameButtonStyle.Primary);
            run.SetInteractable(false);
            run.SetLabel("RUN — GAMEPLAY NOT CONNECTED");

            CreateText("Feedback", root, "UI PLAYGROUND — interactions here do not change game data",
                new Vector2(0f, -360f), new Vector2(1200f, 48f), 18f, TextAlignmentOptions.Center);
        }

        private static void BuildCharacterScreen(Transform root)
        {
            CreateText("Title", root, "HERO PROFILE", new Vector2(0f, 420f),
                new Vector2(900f, 64f), 38f, TextAlignmentOptions.Center);
            GameButton back = CreateButton("BackButton", root, "BACK",
                new Vector2(-720f, 420f), new Vector2(170f, 60f), GameButtonStyle.Tertiary);
            back.SetLabel("← BACK");

            GameObject portrait = CreatePanel("HeroPortraitPlaceholder", root,
                new Vector2(250f, 340f), new Color(0.12f, 0.18f, 0.25f, 1f));
            SetAnchoredPosition(portrait.GetComponent<RectTransform>(), new Vector2(-420f, 120f));
            CreateText("HeroSilhouette", portrait.transform, "HERO",
                Vector2.zero, new Vector2(220f, 80f), 30f, TextAlignmentOptions.Center);

            GameObject summary = CreatePanel("CharacterSummary", root,
                new Vector2(650f, 340f), new Color(0.08f, 0.13f, 0.20f, 0.96f));
            SetAnchoredPosition(summary.GetComponent<RectTransform>(), new Vector2(120f, 120f));
            CreateText("Name", summary.transform, "VANGUARD  /  LEVEL 12",
                new Vector2(0f, 112f), new Vector2(580f, 54f), 28f, TextAlignmentOptions.Center);
            CreateText("Stats", summary.transform, "STR  18     AGI  14     VIT  21\nINT  08     DEX  12     LUK  06",
                new Vector2(0f, 20f), new Vector2(560f, 110f), 25f, TextAlignmentOptions.Center);
            CreateText("Derived", summary.transform, "HP  1,240     ATK  186     DEF  92",
                new Vector2(0f, -90f), new Vector2(560f, 42f), 20f, TextAlignmentOptions.Center);

            GameButton buy = CreateButton("BuyButton", root, "UNLOCK SLOT",
                new Vector2(-220f, -160f), new Vector2(300f, 64f), GameButtonStyle.Economy);
            buy.gameObject.AddComponent<BuyButton>();
            SetObject(buy.GetComponent<BuyButton>(), "button", buy);
            SetObject(buy.GetComponent<BuyButton>(), "costLabel", CreateText("BuyCost", buy.transform,
                "1,200 CREDITS", new Vector2(0f, -42f), new Vector2(280f, 28f), 16f, TextAlignmentOptions.Center));

            GameButton upgrade = CreateButton("UpgradeButton", root, "UPGRADE",
                new Vector2(220f, -160f), new Vector2(300f, 64f), GameButtonStyle.Primary);
            upgrade.gameObject.AddComponent<UpgradeButton>();
            SetObject(upgrade.GetComponent<UpgradeButton>(), "button", upgrade);
            SetObject(upgrade.GetComponent<UpgradeButton>(), "costLabel", CreateText("UpgradeCost", upgrade.transform,
                "800 CREDITS", new Vector2(0f, -42f), new Vector2(280f, 28f), 16f, TextAlignmentOptions.Center));
            SetObject(upgrade.GetComponent<UpgradeButton>(), "valuePreviewLabel", CreateText("UpgradePreview", upgrade.transform,
                "ATK 186  →  198", new Vector2(0f, -72f), new Vector2(280f, 26f), 15f, TextAlignmentOptions.Center));

            StateBadge badge = new GameObject("EquippedBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image))
                .AddComponent<StateBadge>();
            badge.transform.SetParent(root, false);
            SetObject(badge, "label", CreateText("BadgeLabel", badge.transform, "EQUIPPED",
                Vector2.zero, new Vector2(180f, 40f), 16f, TextAlignmentOptions.Center));
            SetObject(badge, "background", badge.GetComponent<Image>());
            SetAnchoredPosition(badge.GetComponent<RectTransform>(), new Vector2(650f, 300f));
            badge.Present("EQUIPPED", StateBadgeType.Equipped);

            GameObject costObject = new GameObject("CostDisplay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            costObject.transform.SetParent(root, false);
            RectTransform costRect = costObject.GetComponent<RectTransform>();
            costRect.anchorMin = costRect.anchorMax = new Vector2(0.5f, 0.5f);
            costRect.sizeDelta = new Vector2(260f, 54f);
            costRect.anchoredPosition = new Vector2(0f, -300f);
            CostDisplay costDisplay = costObject.AddComponent<CostDisplay>();
            TMP_Text costAmount = CreateText("Amount", costObject.transform, "800 CREDITS",
                Vector2.zero, new Vector2(240f, 42f), 18f, TextAlignmentOptions.Center);
            SetObject(costDisplay, "amountLabel", costAmount);
            SetObject(costDisplay, "affordabilityIndicator", costObject.GetComponent<Image>());
            costDisplay.Present("800 CREDITS", null, true);

            CreateText("DataNotice", root, "SAMPLE VALUES ONLY — NO CHARACTER DATA IS CONNECTED",
                new Vector2(0f, -410f), new Vector2(1100f, 40f), 17f, TextAlignmentOptions.Center);
        }

        private static void BuildSettingsScreen(Transform root)
        {
            CreateText("Title", root, "SETTINGS", new Vector2(0f, 420f),
                new Vector2(900f, 64f), 38f, TextAlignmentOptions.Center);
            GameButton back = CreateButton("BackButton", root, "BACK",
                new Vector2(-720f, 420f), new Vector2(170f, 60f), GameButtonStyle.Tertiary);
            back.SetLabel("← BACK");
            GameObject panel = CreatePanel("SettingsPreview", root, new Vector2(820f, 420f),
                new Color(0.08f, 0.13f, 0.20f, 0.96f));
            SetAnchoredPosition(panel.GetComponent<RectTransform>(), Vector2.zero);
            CreateText("SettingsRows", panel.transform,
                "AUDIO          Preview only\nGRAPHICS       Balanced\nHAPTICS        Preview only\nLANGUAGE       English",
                Vector2.zero, new Vector2(700f, 250f), 25f, TextAlignmentOptions.Left);
            CreateText("SettingsNotice", root, "Settings controls are illustrative; nothing is persisted.",
                new Vector2(0f, -320f), new Vector2(1000f, 40f), 17f, TextAlignmentOptions.Center);
        }

        private static GameObject CreateScreen(string name, Transform parent, bool active)
        {
            GameObject screen = CreateRect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            screen.AddComponent<ScreenView>();
            screen.SetActive(active);
            return screen;
        }

        private static GameObject CreatePanel(string name, Transform parent, Vector2 size, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private static GameButton CreateButton(string name, Transform parent, string label,
            Vector2 position, Vector2 size, GameButtonStyle style)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Image background = go.GetComponent<Image>();
            Button button = go.GetComponent<Button>();
            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(go.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            Stretch(labelRect);
            TMP_Text text = labelObject.GetComponent<TMP_Text>();
            text.text = label;
            text.fontSize = 21f;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;
            TMP_FontAsset defaultFont = BridgeRunPrototypeBuilder.GetDefaultFontAsset();
            if (defaultFont != null) text.font = defaultFont;

            GameButton gameButton = go.AddComponent<GameButton>();
            SetObject(gameButton, "button", button);
            SetObject(gameButton, "background", background);
            SetObject(gameButton, "label", text);
            gameButton.SetStyle(style);
            button.targetGraphic = background;
            return gameButton;
        }

        private static TMP_Text CreateText(string name, Transform parent, string value,
            Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            TMP_Text text = go.GetComponent<TMP_Text>();
            text.text = value;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = new Color(0.88f, 0.94f, 1f);
            TMP_FontAsset defaultFont = BridgeRunPrototypeBuilder.GetDefaultFontAsset();
            if (defaultFont != null) text.font = defaultFont;
            return text;
        }

        private static GameObject CreateRect(string name, Transform parent, Vector2 anchorMin,
            Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            return go;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetAnchoredPosition(RectTransform rect, Vector2 position)
        {
            rect.anchoredPosition = position;
        }

        private static void ConfigureNavigation(NavigationCoordinator navigation,
            ScreenView hub, ScreenView character, ScreenView settings)
        {
            SerializedObject serialized = new SerializedObject(navigation);
            SerializedProperty screens = serialized.FindProperty("screens");
            screens.arraySize = 3;
            ConfigureScreenEntry(screens.GetArrayElementAtIndex(0), "hub", hub);
            ConfigureScreenEntry(screens.GetArrayElementAtIndex(1), "character", character);
            ConfigureScreenEntry(screens.GetArrayElementAtIndex(2), "settings", settings);
            serialized.FindProperty("initialScreenId").stringValue = "hub";
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureScreenEntry(SerializedProperty entry, string id, ScreenView view)
        {
            entry.FindPropertyRelative("id").stringValue = id;
            entry.FindPropertyRelative("view").objectReferenceValue = view;
        }

        private static void SetObject(Object target, string propertyName, Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogError("Serialized field not found: " + target.GetType().Name + "." + propertyName, target);
                return;
            }
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetString(Object target, string propertyName, string value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogError("Serialized field not found: " + target.GetType().Name + "." + propertyName, target);
                return;
            }
            property.stringValue = value ?? string.Empty;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
            string folder = System.IO.Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }

    }
}
#endif
