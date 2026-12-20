#if UNITY_EDITOR
using System.IO;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Overworldly.Gameplay.BridgeRun;
using Overworldly.UI;

namespace Overworldly.EditorTools
{
    /// <summary>
    /// Generates a disposable, primitive-based Bridge Run prototype scene and its data/prefab assets.
    /// Run from Tools > Overworldly > Build Bridge Run Prototype.
    /// </summary>
    public static class BridgeRunPrototypeBuilder
    {
        private const string Root = "Assets/_Project";
        private const string ScenePath = Root + "/Scenes/BridgeRun_Prototype.unity";
        private const string GateFolder = Root + "/Data/BridgeRun/Gates";
        private const string PrefabFolder = Root + "/Prefabs/BridgeRun";
        private const string MaterialFolder = Root + "/Materials/BridgeRun";

        [MenuItem("Tools/Overworldly/Build Bridge Run Prototype")]
        public static void Build()
        {
            BuildInternal(true);
        }

        /// <summary>Non-interactive entry point for cloud automation and deterministic CI builds.</summary>
        public static void BuildForAutomation()
        {
            BuildInternal(false);
        }


        /// <summary>
        /// Imports TextMesh Pro's Essential Resources when the project has not imported them yet.
        /// Unity 6 ships TMP inside uGUI, but the TMP Settings and default font assets still need
        /// to be imported into the project before TMP components can initialize.
        /// </summary>
        internal static void EnsureTmpEssentialResources()
        {
            if (GetDefaultFontAsset() != null)
                return;

            PackageInfo packageInfo = PackageInfo.FindForAssembly(typeof(TMP_Text).Assembly);
            if (packageInfo == null)
                throw new System.InvalidOperationException(
                    "Could not locate the uGUI package that contains TextMesh Pro.");

            string packagePath = Path.Combine(packageInfo.resolvedPath,
                "Package Resources", "TMP Essential Resources.unitypackage");
            if (!File.Exists(packagePath))
                throw new FileNotFoundException(
                    "TextMesh Pro Essential Resources package was not found.", packagePath);

            Debug.Log("Importing TextMesh Pro Essential Resources from " + packagePath);
#pragma warning disable CS0618
            AssetDatabase.ImportPackage(packagePath, false);
#pragma warning restore CS0618
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            if (GetDefaultFontAsset() == null)
                throw new System.InvalidOperationException(
                    "TextMesh Pro Essential Resources import did not expose a default font. " +
                    "Check the Unity build log for AssetDatabase import errors before retrying.");
        }

        internal static TMP_FontAsset GetDefaultFontAsset()
        {
            TMP_Settings settings = TMP_Settings.instance;
            return settings != null ? TMP_Settings.defaultFontAsset : null;
        }

        private static void BuildInternal(bool promptToSaveCurrentScenes)
        {
            if (promptToSaveCurrentScenes &&
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            EnsureTmpEssentialResources();
            EnsureFolder(Root + "/Scenes");
            EnsureFolder(GateFolder);
            EnsureFolder(PrefabFolder);
            EnsureFolder(MaterialFolder);

            GateDefinition addFive = CreateGateAsset("Gate_Add_5", "Recruit +5", GateOperation.Add, 5);
            GateDefinition subtractThree = CreateGateAsset("Gate_Subtract_3", "Attrition −3", GateOperation.Subtract, 3);
            GateDefinition multiplyTwo = CreateGateAsset("Gate_Multiply_2", "Replication ×2", GateOperation.Multiply, 2);
            GateDefinition addTwo = CreateGateAsset("Gate_Add_2", "Recruit +2", GateOperation.Add, 2);
            GateDefinition subtractOne = CreateGateAsset("Gate_Subtract_1", "Attrition −1", GateOperation.Subtract, 1);
            GateDefinition addTen = CreateGateAsset("Gate_Add_10", "Recruit +10", GateOperation.Add, 10);

            BridgeEnemyHealth enemyPrefab = CreateEnemyPrefab();
            BridgeProjectile projectilePrefab = CreateProjectilePrefab();
            BridgeBossController bossPrefab = CreateBossPrefab();
            BridgeBossProjectile bossProjectilePrefab = CreateBossProjectilePrefab();
            GameObject squadUnitPrefab = CreateSquadUnitPrefab();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject lightObject = new GameObject("Directional Light", typeof(Light));
            Light light = lightObject.GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            GameObject root = new GameObject("BridgeRun_Root");
            BridgeRunSession session = root.AddComponent<BridgeRunSession>();

            GameObject hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            hero.SetActive(false);
            hero.name = "Hero";
            hero.GetComponent<Renderer>().sharedMaterial = CreateMaterialAsset("Hero_Gold", new Color(1f, 0.82f, 0.35f));
            hero.transform.SetParent(root.transform, false);
            hero.transform.position = new Vector3(0f, 1f, 0f);
            Collider primitiveCollider = hero.GetComponent<Collider>();
            Object.DestroyImmediate(primitiveCollider);

            CharacterController characterController = hero.AddComponent<CharacterController>();
            characterController.height = 2f;
            characterController.radius = 0.5f;
            characterController.center = Vector3.zero;
            characterController.stepOffset = 0.3f;

            BridgeRunnerMotor motor = hero.AddComponent<BridgeRunnerMotor>();
            SetFloat(motor, "lateralSpeed", 10f);
            SetFloat(motor, "laneHalfWidth", 3f);
            BridgeHeroHealth heroHealth = hero.AddComponent<BridgeHeroHealth>();
            SetObject(heroHealth, "session", session);
            BridgeRunMotorBinding motorBinding = hero.AddComponent<BridgeRunMotorBinding>();
            BridgeSquadVisuals squadVisuals = hero.AddComponent<BridgeSquadVisuals>();
            SetObject(squadVisuals, "session", session);
            SetObject(squadVisuals, "unitPrefab", squadUnitPrefab);

            GameObject muzzleObject = new GameObject("Muzzle");
            muzzleObject.transform.SetParent(hero.transform, false);
            muzzleObject.transform.localPosition = new Vector3(0f, 0f, 0.8f);

            BridgeAutoWeapon weapon = hero.AddComponent<BridgeAutoWeapon>();
            SetObject(weapon, "session", session);
            SetObject(weapon, "muzzle", muzzleObject.transform);
            SetObject(weapon, "projectilePrefab", projectilePrefab);
            SetFloat(weapon, "targetRange", 55f);
            SetFloat(weapon, "fireInterval", 0.35f);
            SetInt(weapon, "damage", 2);
            SetObject(motorBinding, "session", session);
            hero.SetActive(true);

            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.SetActive(false);
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 7f, -10f);
            BridgeRunCameraFollow cameraFollow = cameraObject.AddComponent<BridgeRunCameraFollow>();
            GameObject cameraTarget = new GameObject("CameraTarget");
            cameraTarget.transform.SetParent(hero.transform, false);
            cameraTarget.transform.localPosition = Vector3.zero;
            SetObject(cameraFollow, "target", cameraTarget.transform);
            SetObject(cameraFollow, "session", session);
            cameraObject.SetActive(true);

            GameObject bridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bridge.name = "Bridge";
            bridge.transform.SetParent(root.transform, false);
            bridge.transform.position = new Vector3(0f, -0.25f, 52f);
            bridge.transform.localScale = new Vector3(8f, 0.5f, 110f);
            bridge.GetComponent<Renderer>().sharedMaterial = CreateMaterialAsset("Bridge_Slate", new Color(0.055f, 0.09f, 0.15f));

            Material bridgeTrim = CreateMaterialAsset("Bridge_Cyan", new Color(0.08f, 0.62f, 0.78f));
            CreateVisualCube(root.transform, "BridgeRail_Left",
                new Vector3(-3.9f, 0.55f, 52f), new Vector3(0.18f, 1.1f, 110f),
                CreateMaterialAsset("Bridge_Rail", new Color(0.10f, 0.16f, 0.23f)));
            CreateVisualCube(root.transform, "BridgeRail_Right",
                new Vector3(3.9f, 0.55f, 52f), new Vector3(0.18f, 1.1f, 110f),
                CreateMaterialAsset("Bridge_Rail", new Color(0.10f, 0.16f, 0.23f)));
            CreateVisualCube(root.transform, "BridgeTrim_Left",
                new Vector3(-3.78f, 1.12f, 52f), new Vector3(0.08f, 0.06f, 110f), bridgeTrim);
            CreateVisualCube(root.transform, "BridgeTrim_Right",
                new Vector3(3.78f, 1.12f, 52f), new Vector3(0.08f, 0.06f, 110f), bridgeTrim);

            CreateGateRow(root.transform, session, 12f, addFive, subtractThree, "GateRow_01");
            CreateGateRow(root.transform, session, 28f, multiplyTwo, addTwo, "GateRow_02");
            CreateGateRow(root.transform, session, 44f, addTen, subtractOne, "GateRow_03");

            GameObject spawnerObject = new GameObject("EnemyWaveSpawner");
            spawnerObject.SetActive(false);
            spawnerObject.transform.SetParent(root.transform, false);
            BridgeEnemyWaveSpawner spawner = spawnerObject.AddComponent<BridgeEnemyWaveSpawner>();
            SetObject(spawner, "session", session);
            SetObject(spawner, "hero", hero.transform);
            SetObject(spawner, "enemyPrefab", enemyPrefab);
            SetObject(spawner, "hostileProjectilePrefab", bossProjectilePrefab);
            SetInt(spawner, "enemyCount", 3);
            SetFloat(spawner, "spawnDistance", 18f);
            SetFloat(spawner, "rowSpacing", 2f);
            SetFloatArray(spawner, "laneOffsets", new[] { -2f, 0f, 2f });
            spawnerObject.SetActive(true);

            CreateWaveMarker(root.transform, session, spawner, 18f, "WaveMarker_01");
            CreateWaveMarker(root.transform, session, spawner, 38f, "WaveMarker_02");

            GameObject bossSpawnerObject = new GameObject("BossSpawner");
            bossSpawnerObject.SetActive(false);
            bossSpawnerObject.transform.SetParent(root.transform, false);
            BridgeBossSpawner bossSpawner = bossSpawnerObject.AddComponent<BridgeBossSpawner>();
            SetObject(bossSpawner, "session", session);
            SetObject(bossSpawner, "hero", hero.transform);
            SetObject(bossSpawner, "bossPrefab", bossPrefab);
            SetObject(bossSpawner, "projectilePrefab", bossProjectilePrefab);
            SetFloat(bossSpawner, "spawnDistance", 24f);
            bossSpawnerObject.SetActive(true);
            CreateBossMarker(root.transform, session, bossSpawner, 60f, "BossMarker");
            CreateOutcomeMarker(root.transform, session, 94f, "FinishMarker", RunOutcome.Clear, bossSpawner);

            BridgeRunPauseCommands pauseCommands = root.AddComponent<BridgeRunPauseCommands>();
            SetObject(pauseCommands, "session", session);
            BridgeRunReplayCommands replayCommands = root.AddComponent<BridgeRunReplayCommands>();
            SetObject(replayCommands, "session", session);

            Canvas canvas = CreateCanvas();
            CreateTouchZone(canvas.transform, session, motor);

            GameObject hudObject = CreateRectObject("HUD", canvas.transform);
            hudObject.SetActive(false);
            Stretch((RectTransform)hudObject.transform);
            hudObject.AddComponent<SafeAreaFitter>();
            TMP_Text squadLabel = CreateText("SquadCount", hudObject.transform, "SQUAD  003",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -32f),
                new Vector2(300f, 48f), 30f, TextAlignmentOptions.MidlineLeft);
            TMP_Text bossStatusLabel = CreateText("BossStatus", hudObject.transform, "BOSS  INCOMING",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -34f),
                new Vector2(360f, 44f), 24f, TextAlignmentOptions.Center);
            TMP_Text phaseLabel = CreateText("RunStatus", hudObject.transform, "READY",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -82f),
                new Vector2(300f, 42f), 24f, TextAlignmentOptions.MidlineLeft);
            TMP_Text killsLabel = CreateText("Kills", hudObject.transform, "DEFEATED  00",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -128f),
                new Vector2(300f, 40f), 22f, TextAlignmentOptions.MidlineLeft);
            TMP_Text healthLabel = CreateText("HeroHealth", hudObject.transform, "HERO  100",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -216f),
                new Vector2(320f, 40f), 22f, TextAlignmentOptions.MidlineLeft);
            TMP_Text rewardLabel = CreateText("Reward", hudObject.transform, "CREDITS  +000",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -172f),
                new Vector2(320f, 40f), 22f, TextAlignmentOptions.MidlineLeft);
            TMP_Text steerHint = CreateText("SteerHint", hudObject.transform, "TOUCH & DRAG TO STEER",
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 78f),
                new Vector2(560f, 48f), 24f, TextAlignmentOptions.Center);

            GameObject pausePanel = CreatePanel("PausePanel", hudObject.transform,
                new Vector2(500f, 280f), new Color(0.035f, 0.055f, 0.08f, 0.96f));
            CreateText("PauseTitle", pausePanel.transform, "RUN PAUSED",
                new Vector2(0.08f, 0.62f), new Vector2(0.92f, 0.9f),
                Vector2.zero, Vector2.zero, 34f, TextAlignmentOptions.Center);
            CreateButton("ResumeButton", pausePanel.transform, "RESUME",
                new Vector2(0.22f, 0.12f), new Vector2(0.78f, 0.42f),
                GameButtonStyle.Primary, pauseCommands.Resume);
            pausePanel.SetActive(false);

            GameObject resultPanel = CreatePanel("ResultPanel", hudObject.transform,
                new Vector2(600f, 360f), new Color(0.035f, 0.055f, 0.08f, 0.97f));
            TMP_Text resultTitle = CreateText("ResultTitle", resultPanel.transform, "RUN CLEARED",
                new Vector2(0.08f, 0.58f), new Vector2(0.92f, 0.9f),
                Vector2.zero, Vector2.zero, 38f, TextAlignmentOptions.Center);
            CreateButton("RetryButton", resultPanel.transform, "RUN AGAIN",
                new Vector2(0.18f, 0.1f), new Vector2(0.82f, 0.42f),
                GameButtonStyle.Primary, replayCommands.Replay);
            resultPanel.SetActive(false);

            BridgeRunHudPresenter hudPresenter = hudObject.AddComponent<BridgeRunHudPresenter>();
            SetObject(hudPresenter, "session", session);
            SetObject(hudPresenter, "heroHealth", heroHealth);
            SetObject(hudPresenter, "bossSpawner", bossSpawner);
            SetObject(hudPresenter, "bossStatusLabel", bossStatusLabel);
            SetObject(hudPresenter, "healthLabel", healthLabel);
            SetObject(hudPresenter, "squadCountLabel", squadLabel);
            SetObject(hudPresenter, "phaseLabel", phaseLabel);
            SetObject(hudPresenter, "killsLabel", killsLabel);
            SetObject(hudPresenter, "rewardLabel", rewardLabel);
            SetObject(hudPresenter, "resultTitleLabel", resultTitle);
            SetObject(hudPresenter, "steerHintLabel", steerHint);
            SetObject(hudPresenter, "resultPanel", resultPanel);
            SetObject(hudPresenter, "pausePanel", pausePanel);

            CreateButton("PauseButton", hudObject.transform, "PAUSE",
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                GameButtonStyle.Secondary, pauseCommands.Pause,
                new Vector2(-36f, -34f), new Vector2(170f, 62f));
            hudObject.SetActive(true);

            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem));
            eventSystemObject.AddComponent<InputSystemUIInputModule>();

            if (GetDefaultFontAsset() == null)
                Debug.LogWarning("TextMeshPro default font is missing. Verify the TMP Essential Resources import.");

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.Refresh();
            BridgeRunPrototypeValidator.Validate();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            Debug.Log("Bridge Run prototype generated at " + ScenePath);
        }

        private static Canvas CreateCanvas()
        {
            GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static void CreateTouchZone(Transform canvas, BridgeRunSession session, BridgeRunnerMotor motor)
        {
            GameObject zone = new GameObject("TouchSteeringZone", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            zone.transform.SetParent(canvas, false);
            RectTransform rect = (RectTransform)zone.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(1f, 0.48f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image image = zone.GetComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0f);
            image.raycastTarget = true;

            BridgeRunTouchSteering steering = zone.AddComponent<BridgeRunTouchSteering>();
            SetObject(steering, "session", session);
            SetObject(steering, "motor", motor);
            SetFloat(steering, "steeringSensitivity", 6f);
        }

        private static void CreateVisualCube(Transform parent, string name,
            Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = name;
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = localPosition;
            visual.transform.localScale = localScale;
            visual.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = visual.GetComponent<Collider>();
            if (collider != null)
                Object.DestroyImmediate(collider);
        }

        private static void CreateGateRow(Transform root, BridgeRunSession session, float z,
            GateDefinition leftGate, GateDefinition rightGate, string rowName)
        {
            GameObject row = new GameObject(rowName);
            row.transform.SetParent(root, false);
            row.transform.localPosition = new Vector3(0f, 0f, z);

            CreateGateVolume(row.transform, session, leftGate, -1.7f, "Gate_Left");
            CreateGateVolume(row.transform, session, rightGate, 1.7f, "Gate_Right");
        }

        private static void CreateGateVolume(Transform parent, BridgeRunSession session,
            GateDefinition definition, float x, string name)
        {
            GameObject gate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gate.SetActive(false);
            gate.name = name;
            gate.transform.SetParent(parent, false);
            gate.transform.localPosition = new Vector3(x, 1.1f, 0f);
            gate.transform.localScale = new Vector3(2f, 2.2f, 2.8f);

            Collider collider = gate.GetComponent<Collider>();
            collider.isTrigger = true;
            Rigidbody body = gate.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;

            Renderer gateRenderer = gate.GetComponent<Renderer>();
            gateRenderer.sharedMaterial = GetGateMaterial(definition.Operation);

            GameObject labelObject = new GameObject("GateLabel", typeof(TextMeshPro));
            labelObject.transform.SetParent(parent, false);
            labelObject.transform.localPosition = new Vector3(x, 2.4f, 0f);
            labelObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMeshPro gateLabel = labelObject.GetComponent<TextMeshPro>();
            gateLabel.text = definition.ShortLabel;
            gateLabel.fontSize = 36f;
            gateLabel.alignment = TextAlignmentOptions.Center;
            gateLabel.color = Color.white;
            TMP_FontAsset defaultFont = GetDefaultFontAsset();
            if (defaultFont != null)
                gateLabel.font = defaultFont;

            GateTrigger trigger = gate.AddComponent<GateTrigger>();
            SetObject(trigger, "gate", definition);
            SetObject(trigger, "session", session);
            gate.SetActive(true);
        }

        private static void CreateWaveMarker(Transform root, BridgeRunSession session,
            BridgeEnemyWaveSpawner spawner, float z, string name)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.SetActive(false);
            marker.name = name;
            marker.transform.SetParent(root, false);
            marker.transform.localPosition = new Vector3(0f, 1f, z);
            marker.transform.localScale = new Vector3(8f, 2f, 1f);
            marker.GetComponent<Renderer>().enabled = false;

            Collider collider = marker.GetComponent<Collider>();
            collider.isTrigger = true;
            Rigidbody body = marker.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;

            BridgeEnemyWaveTrigger trigger = marker.AddComponent<BridgeEnemyWaveTrigger>();
            SetObject(trigger, "session", session);
            SetObject(trigger, "spawner", spawner);
            CreateWorldLabel(root, name + "_Label", "ENEMY WAVE", new Vector3(0f, 2.4f, z));
            marker.SetActive(true);
        }

        private static void CreateOutcomeMarker(Transform root, BridgeRunSession session,
            float z, string name, RunOutcome outcome, BridgeBossSpawner requiredBossSpawner = null)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.SetActive(false);
            marker.name = name;
            marker.transform.SetParent(root, false);
            marker.transform.localPosition = new Vector3(0f, 1f, z);
            marker.transform.localScale = new Vector3(8f, 2f, 1f);
            marker.GetComponent<Renderer>().enabled = false;

            Collider collider = marker.GetComponent<Collider>();
            collider.isTrigger = true;
            Rigidbody body = marker.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;

            BridgeRunOutcomeTrigger trigger = marker.AddComponent<BridgeRunOutcomeTrigger>();
            SetObject(trigger, "session", session);
            SetEnum(trigger, "outcome", (int)outcome);
            SetObject(trigger, "requiredBossSpawner", requiredBossSpawner);
            CreateWorldLabel(root, name + "_Label", outcome == RunOutcome.Clear ? "FINISH" : "DANGER", new Vector3(0f, 2.4f, z));
            marker.SetActive(true);
        }

        private static void CreateBossMarker(Transform root, BridgeRunSession session,
            BridgeBossSpawner spawner, float z, string name)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.SetActive(false);
            marker.name = name;
            marker.transform.SetParent(root, false);
            marker.transform.localPosition = new Vector3(0f, 1f, z);
            marker.transform.localScale = new Vector3(8f, 2f, 1f);

            marker.GetComponent<Renderer>().enabled = false;

            Collider collider = marker.GetComponent<Collider>();
            collider.isTrigger = true;
            Rigidbody body = marker.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;

            BridgeBossSpawnTrigger trigger = marker.AddComponent<BridgeBossSpawnTrigger>();
            SetObject(trigger, "session", session);
            SetObject(trigger, "spawner", spawner);
            CreateWorldLabel(root, name + "_Label", "BOSS ENCOUNTER", new Vector3(0f, 2.4f, z));
            marker.SetActive(true);
        }

        private static void CreateWorldLabel(Transform parent, string name, string value, Vector3 localPosition)
        {
            GameObject labelObject = new GameObject(name, typeof(TextMeshPro));
            labelObject.transform.SetParent(parent, false);
            labelObject.transform.localPosition = localPosition;
            labelObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMeshPro label = labelObject.GetComponent<TextMeshPro>();
            label.text = value;
            label.fontSize = 24f;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            TMP_FontAsset defaultFont = GetDefaultFontAsset();
            if (defaultFont != null)
                label.font = defaultFont;
        }

        private static BridgeEnemyHealth CreateEnemyPrefab()
        {
            string path = PrefabFolder + "/Enemy.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                BridgeEnemyHealth existingHealth = existing.GetComponent<BridgeEnemyHealth>();
                if (existingHealth != null && existing.GetComponent<BridgeEnemyRangedAttack>() != null)
                    return existingHealth;
            }

            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.SetActive(false);
            enemy.name = "Enemy";
            enemy.GetComponent<Renderer>().sharedMaterial = CreateMaterialAsset("Enemy_Crimson", new Color(0.78f, 0.18f, 0.22f));
            BridgeEnemyHealth health = enemy.AddComponent<BridgeEnemyHealth>();
            SetInt(health, "startingHealth", 3);
            BridgeEnemyRangedAttack rangedAttack = enemy.AddComponent<BridgeEnemyRangedAttack>();
            SetFloat(rangedAttack, "fireInterval", 2.6f);
            SetFloat(rangedAttack, "projectileSpeed", 10f);
            SetInt(rangedAttack, "projectileDamage", 5);
            enemy.SetActive(true);
            BridgeEnemyHealth prefab = PrefabUtility.SaveAsPrefabAsset(enemy, path)
                .GetComponent<BridgeEnemyHealth>();
            Object.DestroyImmediate(enemy);
            return prefab;
        }

        private static BridgeProjectile CreateProjectilePrefab()
        {
            string path = PrefabFolder + "/Projectile.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                BridgeProjectile existingProjectile = existing.GetComponent<BridgeProjectile>();
                if (existingProjectile != null)
                    return existingProjectile;
            }

            GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            projectile.name = "Projectile";
            projectile.transform.localScale = Vector3.one * 0.22f;
            projectile.GetComponent<Renderer>().sharedMaterial = CreateMaterialAsset("Projectile_Cyan", new Color(0.2f, 0.85f, 1f));
            projectile.GetComponent<Collider>().isTrigger = true;

            Rigidbody body = projectile.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;

            projectile.AddComponent<BridgeProjectile>();
            BridgeProjectile prefab = PrefabUtility.SaveAsPrefabAsset(projectile, path)
                .GetComponent<BridgeProjectile>();
            Object.DestroyImmediate(projectile);
            return prefab;
        }

        private static Material GetGateMaterial(GateOperation operation)
        {
            switch (operation)
            {
                case GateOperation.Add:
                    return CreateMaterialAsset("Gate_Add_Green", new Color(0.12f, 0.55f, 0.32f));
                case GateOperation.Multiply:
                    return CreateMaterialAsset("Gate_Multiply_Blue", new Color(0.12f, 0.42f, 0.78f));
                case GateOperation.Subtract:
                    return CreateMaterialAsset("Gate_Subtract_Red", new Color(0.72f, 0.20f, 0.22f));
                default:
                    return CreateMaterialAsset("Gate_Default", Color.gray);
            }
        }

        private static Material CreateMaterialAsset(string materialName, Color color)
        {
            string path = MaterialFolder + "/" + materialName + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                    shader = Shader.Find("Standard");
                if (shader == null)
                    return null;

                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static BridgeBossController CreateBossPrefab()
        {
            string path = PrefabFolder + "/Boss.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                BridgeBossController existingBoss = existing.GetComponent<BridgeBossController>();
                BridgeEnemyHealth existingHealth = existing.GetComponent<BridgeEnemyHealth>();
                if (existingBoss != null && existingHealth != null && existingHealth.StartingHealth > 3)
                    return existingBoss;
            }

            GameObject boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            boss.SetActive(false);
            boss.name = "BridgeBoss";
            boss.transform.localScale = Vector3.one * 2f;
            boss.GetComponent<Renderer>().sharedMaterial = CreateMaterialAsset("Boss_Amber", new Color(0.78f, 0.22f, 0.12f));
            BridgeEnemyHealth health = boss.AddComponent<BridgeEnemyHealth>();
            SetInt(health, "startingHealth", 12);
            boss.AddComponent<BridgeBossController>();
            boss.SetActive(true);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(boss, path);
            BridgeBossController result = prefab.GetComponent<BridgeBossController>();
            Object.DestroyImmediate(boss);
            return result;
        }

        private static BridgeBossProjectile CreateBossProjectilePrefab()
        {
            string path = PrefabFolder + "/BossProjectile.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                BridgeBossProjectile existingProjectile = existing.GetComponent<BridgeBossProjectile>();
                if (existingProjectile != null)
                    return existingProjectile;
            }

            GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            projectile.name = "BossProjectile";
            projectile.transform.localScale = Vector3.one * 0.35f;
            projectile.GetComponent<Renderer>().sharedMaterial = CreateMaterialAsset("BossProjectile_Orange", new Color(1f, 0.55f, 0.08f));
            projectile.GetComponent<Collider>().isTrigger = true;
            Rigidbody body = projectile.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            projectile.AddComponent<BridgeBossProjectile>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(projectile, path);
            BridgeBossProjectile result = prefab.GetComponent<BridgeBossProjectile>();
            Object.DestroyImmediate(projectile);
            return result;
        }

        private static GameObject CreateSquadUnitPrefab()
        {
            string path = PrefabFolder + "/SquadUnit.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
                return existing;

            GameObject unit = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            unit.name = "SquadUnit";
            Collider collider = unit.GetComponent<Collider>();
            Object.DestroyImmediate(collider);
            unit.transform.localScale = Vector3.one * 0.42f;
            Renderer renderer = unit.GetComponent<Renderer>();
            renderer.sharedMaterial = CreateMaterialAsset("SquadUnit_Cyan", new Color(0.15f, 0.78f, 0.92f));

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(unit, path);
            Object.DestroyImmediate(unit);
            return prefab;
        }

        private static GateDefinition CreateGateAsset(string fileName, string displayName,
            GateOperation operation, int operand)
        {
            string path = GateFolder + "/" + fileName + ".asset";
            GateDefinition asset = AssetDatabase.LoadAssetAtPath<GateDefinition>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<GateDefinition>();
                AssetDatabase.CreateAsset(asset, path);
            }

            SetString(asset, "displayName", displayName);
            SetEnum(asset, "operation", (int)operation);
            SetInt(asset, "operand", operand);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static GameObject CreatePanel(string name, Transform parent, Vector2 size, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(parent, false);
            RectTransform rect = (RectTransform)panel.transform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = Vector2.zero;
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private static GameObject CreateButton(string name, Transform parent, string label,
            Vector2 anchorMin, Vector2 anchorMax, GameButtonStyle style, UnityEngine.Events.UnityAction action,
            Vector2? anchoredPosition = null, Vector2? size = null)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer),
                typeof(Image), typeof(Button), typeof(GameButton));
            buttonObject.transform.SetParent(parent, false);

            RectTransform rect = (RectTransform)buttonObject.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition ?? Vector2.zero;
            rect.sizeDelta = size ?? (anchorMin == anchorMax ? new Vector2(300f, 84f) : Vector2.zero);

            Image background = buttonObject.GetComponent<Image>();
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = background;
            GameButton gameButton = buttonObject.GetComponent<GameButton>();

            GameObject labelObject = new GameObject("Label", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = (RectTransform)labelObject.transform;
            Stretch(labelRect);
            TMP_Text labelText = labelObject.GetComponent<TMP_Text>();
            labelText.text = label;
            labelText.fontSize = 25f;
            labelText.alignment = TextAlignmentOptions.Center;
            labelText.raycastTarget = false;
            TMP_FontAsset defaultFont = GetDefaultFontAsset();
            if (defaultFont != null)
                labelText.font = defaultFont;

            SerializedObject serialized = new SerializedObject(gameButton);
            serialized.FindProperty("button").objectReferenceValue = button;
            serialized.FindProperty("background").objectReferenceValue = background;
            serialized.FindProperty("label").objectReferenceValue = labelText;
            serialized.FindProperty("style").enumValueIndex = (int)style;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            UnityEventTools.AddPersistentListener(button.onClick, action);
            return buttonObject;
        }

        private static TMP_Text CreateText(string name, Transform parent, string value,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size,
            float fontSize, TextAlignmentOptions alignment)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform),
                typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);

            RectTransform rect = (RectTransform)textObject.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(anchorMin.x, anchorMax.y);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            TMP_Text text = textObject.GetComponent<TMP_Text>();
            text.text = value;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.raycastTarget = false;
            TMP_FontAsset defaultFont = GetDefaultFontAsset();
            if (defaultFont != null)
                text.font = defaultFont;
            return text;
        }

        private static GameObject CreateRectObject(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetObject(Object target, string propertyName, Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property != null)
            {
                property.objectReferenceValue = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetInt(Object target, string propertyName, int value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property != null)
            {
                property.intValue = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetFloat(Object target, string propertyName, float value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property != null)
            {
                property.floatValue = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetFloatArray(Object target, string propertyName, float[] values)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null || !property.isArray)
                return;

            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                property.GetArrayElementAtIndex(i).floatValue = values[i];

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetString(Object target, string propertyName, string value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property != null)
            {
                property.stringValue = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetEnum(Object target, string propertyName, int value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property != null)
            {
                property.enumValueIndex = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            bool found = false;

            for (int i = 0; i < scenes.Count; i++)
            {
                if (scenes[i].path != scenePath)
                    continue;

                scenes[i] = new EditorBuildSettingsScene(scenePath, true);
                found = true;
                break;
            }

            if (!found)
                scenes.Add(new EditorBuildSettingsScene(scenePath, true));

            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            string folderName = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);

            if (!string.IsNullOrEmpty(parent))
                AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
#endif
