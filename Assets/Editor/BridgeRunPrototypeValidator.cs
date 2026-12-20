#if UNITY_EDITOR
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Overworldly.Gameplay.BridgeRun;
using Overworldly.UI;

namespace Overworldly.EditorTools
{
    /// <summary>Checks generated prototype scene references and expected gameplay/UI wiring.</summary>
    public static class BridgeRunPrototypeValidator
    {
        private const string ScenePath = "Assets/_Project/Scenes/BridgeRun_Prototype.unity";
        private const string PrefabFolder = "Assets/_Project/Prefabs/BridgeRun/";

        [MenuItem("Tools/Overworldly/Validate Bridge Run Prototype")]
        public static void Validate()
        {
            ValidateInternal();
        }

        /// <summary>Returns false when the generated prototype scene has any validation errors.</summary>
        public static bool ValidateForCI()
        {
            return ValidateInternal();
        }

        private static bool ValidateInternal()
        {
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath))
            {
                Debug.LogError("Bridge Run scene is missing. Run Build Bridge Run Prototype first.");
                return false;
            }

            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool openedByValidator = false;
            try
            {
                if (!scene.IsValid() || !scene.isLoaded)
                {
                    scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
                    openedByValidator = true;
                }
            }
            catch (System.Exception exception)
            {
                Debug.LogError("Could not open Bridge Run prototype scene: " + exception.Message);
                return false;
            }

            int errors = 0;
            int warnings = 0;
            List<string> report = new List<string>();

            void Error(string message)
            {
                errors++;
                report.Add("ERROR: " + message);
            }

            void Warning(string message)
            {
                warnings++;
                report.Add("WARNING: " + message);
            }

            ValidateGateMath(Error);

            GameObject[] roots = scene.GetRootGameObjects();
            BridgeRunSession[] sessions = FindAll<BridgeRunSession>(roots);
            BridgeRunnerMotor[] motors = FindAll<BridgeRunnerMotor>(roots);
            BridgeRunCameraFollow[] cameras = FindAll<BridgeRunCameraFollow>(roots);
            BridgeHeroHealth[] heroHealth = FindAll<BridgeHeroHealth>(roots);
            BridgeRunMotorBinding[] motorBindings = FindAll<BridgeRunMotorBinding>(roots);
            BridgeSquadVisuals[] squadVisuals = FindAll<BridgeSquadVisuals>(roots);
            BridgeAutoWeapon[] weapons = FindAll<BridgeAutoWeapon>(roots);
            BridgeEnemyWaveSpawner[] waveSpawners = FindAll<BridgeEnemyWaveSpawner>(roots);
            BridgeBossSpawner[] bossSpawners = FindAll<BridgeBossSpawner>(roots);
            BridgeRunTouchSteering[] touchZones = FindAll<BridgeRunTouchSteering>(roots);
            BridgeRunHudPresenter[] hudPresenters = FindAll<BridgeRunHudPresenter>(roots);
            BridgeRunPauseCommands[] pauseCommands = FindAll<BridgeRunPauseCommands>(roots);
            BridgeRunReplayCommands[] replayCommands = FindAll<BridgeRunReplayCommands>(roots);
            GameButton[] gameButtons = FindAll<GameButton>(roots);
            Button[] buttons = FindAll<Button>(roots);
            GateTrigger[] gates = FindAll<GateTrigger>(roots);
            BridgeEnemyWaveTrigger[] waves = FindAll<BridgeEnemyWaveTrigger>(roots);
            BridgeBossSpawnTrigger[] bossTriggers = FindAll<BridgeBossSpawnTrigger>(roots);
            BridgeRunOutcomeTrigger[] outcomes = FindAll<BridgeRunOutcomeTrigger>(roots);

            RequireCount(sessions.Length, 1, "BridgeRunSession", Error);
            RequireCount(motors.Length, 1, "BridgeRunnerMotor", Error);
            RequireCount(cameras.Length, 1, "BridgeRunCameraFollow", Error);
            RequireCount(heroHealth.Length, 1, "BridgeHeroHealth", Error);
            RequireCount(motorBindings.Length, 1, "BridgeRunMotorBinding", Error);
            RequireCount(squadVisuals.Length, 1, "BridgeSquadVisuals", Error);
            RequireCount(weapons.Length, 1, "BridgeAutoWeapon", Error);
            RequireCount(waveSpawners.Length, 1, "BridgeEnemyWaveSpawner", Error);
            RequireCount(bossSpawners.Length, 1, "BridgeBossSpawner", Error);
            RequireCount(touchZones.Length, 1, "BridgeRunTouchSteering", Error);
            RequireCount(hudPresenters.Length, 1, "BridgeRunHudPresenter", Error);
            RequireCount(pauseCommands.Length, 1, "BridgeRunPauseCommands", Error);
            RequireCount(replayCommands.Length, 1, "BridgeRunReplayCommands", Error);
            RequireCount(gameButtons.Length, 3, "GameButton", Error);
            RequireCount(buttons.Length, 3, "uGUI Button", Error);
            RequireCount(gates.Length, 6, "GateTrigger", Error);
            RequireCount(waves.Length, 2, "BridgeEnemyWaveTrigger", Error);
            RequireCount(bossTriggers.Length, 1, "BridgeBossSpawnTrigger", Error);
            RequireCount(outcomes.Length, 1, "BridgeRunOutcomeTrigger", Error);

            if (sessions.Length == 1)
            {
                CheckReference(motorBindings, "session", sessions[0], Error);
                CheckReference(cameras, "session", sessions[0], Error);
                CheckReference(heroHealth, "session", sessions[0], Error);
                CheckReference(squadVisuals, "session", sessions[0], Error);
                CheckReference(weapons, "session", sessions[0], Error);
                CheckReference(waveSpawners, "session", sessions[0], Error);
                CheckReference(bossSpawners, "session", sessions[0], Error);
                CheckReference(touchZones, "session", sessions[0], Error);
                CheckReference(hudPresenters, "session", sessions[0], Error);
                CheckReference(pauseCommands, "session", sessions[0], Error);
                CheckReference(replayCommands, "session", sessions[0], Error);
                CheckReference(gates, "session", sessions[0], Error);
                CheckReference(waves, "session", sessions[0], Error);
                CheckReference(bossTriggers, "session", sessions[0], Error);
                CheckReference(outcomes, "session", sessions[0], Error);
            }

            if (cameras.Length == 1)
                CheckObjectReference(cameras[0], "target", Error, "Follow camera has no hero target.");

            if (motors.Length == 1)
            {
                CheckReference(touchZones, "motor", motors[0], Error);
                if (motors[0].GetComponent<CharacterController>() == null)
                    Error("Hero is missing CharacterController.");
            }

            for (int i = 0; i < touchZones.Length; i++)
            {
                Image touchImage = touchZones[i].GetComponent<Image>();
                if (touchImage == null || !touchImage.raycastTarget)
                    Error("Touch steering zone must have a raycast-target Image so pointer and touch events can reach it.");
            }

            if (heroHealth.Length == 1)
                CheckReference(hudPresenters, "heroHealth", heroHealth[0], Error);

            if (bossSpawners.Length == 1)
            {
                CheckReference(hudPresenters, "bossSpawner", bossSpawners[0], Error);
                CheckReference(outcomes, "requiredBossSpawner", bossSpawners[0], Error);
                CheckReference(bossSpawners, "hero", motors.Length == 1 ? motors[0].transform : null, Error);
                CheckReference(bossTriggers, "spawner", bossSpawners[0], Error);
            }

            if (waveSpawners.Length == 1)
            {
                CheckReference(waveSpawners, "hero", motors.Length == 1 ? motors[0].transform : null, Error);
                CheckReference(waves, "spawner", waveSpawners[0], Error);
                CheckObjectReference(waveSpawners[0], "enemyPrefab", Error, "Wave spawner has no enemy prefab.");
                CheckObjectReference(waveSpawners[0], "hostileProjectilePrefab", Error, "Wave spawner has no hostile projectile prefab.");
            }

            if (gates.Length == 6)
            {
                for (int i = 0; i < gates.Length; i++)
                {
                    CheckObjectReference(gates[i], "gate", Error, "GateTrigger has no GateDefinition.");
                    SerializedProperty gateProperty = new SerializedObject(gates[i]).FindProperty("gate");
                    GateDefinition definition = gateProperty == null
                        ? null
                        : gateProperty.objectReferenceValue as GateDefinition;
                    if (definition != null)
                    {
                        if (!System.Enum.IsDefined(typeof(GateOperation), definition.Operation))
                            Error("Gate '" + gates[i].name + "' uses an unsupported operation.");
                        if (definition.Operand < 1)
                            Error("Gate '" + gates[i].name + "' has an operand below one.");
                    }
                }
            }

            ValidateTriggerPhysics(gates, Error);
            ValidateTriggerPhysics(waves, Error);
            ValidateTriggerPhysics(bossTriggers, Error);
            ValidateTriggerPhysics(outcomes, Error);

            if (squadVisuals.Length == 1)
                CheckObjectReference(squadVisuals[0], "unitPrefab", Error, "Squad visuals have no unit prefab.");

            if (weapons.Length == 1)
            {
                CheckObjectReference(weapons[0], "muzzle", Error, "Auto weapon has no muzzle.");
                CheckObjectReference(weapons[0], "projectilePrefab", Error, "Auto weapon has no projectile prefab.");
            }

            if (bossSpawners.Length == 1)
            {
                CheckObjectReference(bossSpawners[0], "bossPrefab", Error, "Boss spawner has no boss prefab.");
                CheckObjectReference(bossSpawners[0], "projectilePrefab", Error, "Boss spawner has no projectile prefab.");
            }

            if (hudPresenters.Length == 1)
            {
                CheckObjectReference(hudPresenters[0], "bossStatusLabel", Error, "HUD has no boss status label.");
                CheckObjectReference(hudPresenters[0], "healthLabel", Error, "HUD has no hero health label.");
                CheckObjectReference(hudPresenters[0], "squadCountLabel", Error, "HUD has no squad count label.");
                CheckObjectReference(hudPresenters[0], "phaseLabel", Error, "HUD has no phase label.");
                CheckObjectReference(hudPresenters[0], "killsLabel", Error, "HUD has no kill label.");
                CheckObjectReference(hudPresenters[0], "rewardLabel", Error, "HUD has no reward label.");
                CheckObjectReference(hudPresenters[0], "resultTitleLabel", Error, "HUD has no result title label.");
                CheckObjectReference(hudPresenters[0], "steerHintLabel", Error, "HUD has no steering hint label.");
                CheckObjectReference(hudPresenters[0], "resultPanel", Error, "HUD has no result panel.");
                CheckObjectReference(hudPresenters[0], "pausePanel", Error, "HUD has no pause panel.");
            }

            for (int i = 0; i < gameButtons.Length; i++)
            {
                CheckObjectReference(gameButtons[i], "button", Error, "GameButton has no uGUI Button reference.");
                CheckObjectReference(gameButtons[i], "background", Error, "GameButton has no background Image reference.");
                CheckObjectReference(gameButtons[i], "label", Error, "GameButton has no TMP label reference.");
                SerializedProperty styleProperty = new SerializedObject(gameButtons[i]).FindProperty("style");
                if (styleProperty == null)
                    Error("GameButton style is not serialized and cannot be configured by the Editor builder.");
            }

            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].onClick.GetPersistentEventCount() == 0)
                    Error("Button '" + buttons[i].name + "' has no persistent click action.");
            }

            if (pauseCommands.Length == 1 && replayCommands.Length == 1)
            {
                CheckButtonAction(buttons, "PauseButton", pauseCommands[0], "Pause", Error);
                CheckButtonAction(buttons, "ResumeButton", pauseCommands[0], "Resume", Error);
                CheckButtonAction(buttons, "RetryButton", replayCommands[0], "Replay", Error);
            }

            SafeAreaFitter[] safeAreaFitters = FindAll<SafeAreaFitter>(roots);
            RequireCount(safeAreaFitters.Length, 1, "SafeAreaFitter", Error);

            Canvas[] canvases = FindAll<Canvas>(roots);
            RequireCount(canvases.Length, 1, "Canvas", Error);
            if (canvases.Length == 1 && canvases[0].GetComponent<GraphicRaycaster>() == null)
                Error("Canvas is missing GraphicRaycaster.");

            EventSystem[] eventSystems = FindAll<EventSystem>(roots);
            RequireCount(eventSystems.Length, 1, "EventSystem", Error);
            if (eventSystems.Length == 1)
            {
                InputSystemUIInputModule inputModule = eventSystems[0].GetComponent<InputSystemUIInputModule>();
                if (inputModule == null)
                    Error("EventSystem is missing InputSystemUIInputModule.");
                else if (inputModule.actionsAsset == null)
                    Error("InputSystemUIInputModule has no actions asset; UI pointer and touch input will not be processed.");
            }

            GameObject squadPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "SquadUnit.prefab");
            GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "Enemy.prefab");
            GameObject projectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "Projectile.prefab");
            GameObject bossPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "Boss.prefab");
            GameObject bossProjectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "BossProjectile.prefab");

            if (squadPrefab == null) Error("SquadUnit.prefab is missing.");
            if (enemyPrefab == null || enemyPrefab.GetComponent<BridgeEnemyHealth>() == null)
                Error("Enemy.prefab is missing or has no BridgeEnemyHealth.");
            else if (enemyPrefab.GetComponent<BridgeEnemyRangedAttack>() == null)
                Error("Enemy.prefab is missing BridgeEnemyRangedAttack.");
            if (projectilePrefab == null || projectilePrefab.GetComponent<BridgeProjectile>() == null)
                Error("Projectile.prefab is missing or has no BridgeProjectile.");
            if (bossPrefab == null || bossPrefab.GetComponent<BridgeBossController>() == null)
                Error("Boss.prefab is missing or has no BridgeBossController.");
            if (bossProjectilePrefab == null || bossProjectilePrefab.GetComponent<BridgeBossProjectile>() == null)
                Error("BossProjectile.prefab is missing or has no BridgeBossProjectile.");

            if (bossPrefab != null && bossPrefab.GetComponent<BridgeEnemyHealth>() != null &&
                bossPrefab.GetComponent<BridgeEnemyHealth>().StartingHealth <= 3)
                Error("Boss prefab health was not initialized to its authored boss value.");

            bool inBuildSettings = false;
            EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;
            for (int i = 0; i < buildScenes.Length; i++)
            {
                if (buildScenes[i].path == ScenePath && buildScenes[i].enabled)
                {
                    inBuildSettings = true;
                    break;
                }
            }
            if (!inBuildSettings)
                Warning("Bridge Run scene is not enabled in Build Settings.");

            if (TMP_Settings.instance == null || TMP_Settings.defaultFontAsset == null)
                Warning("TMP default font is missing; verify that TMP Essential Resources are imported before Play Mode.");

            if (report.Count == 0)
                Debug.Log("Bridge Run prototype validation passed. All expected scene components and references are present.");
            else
            {
                for (int i = 0; i < report.Count; i++)
                    Debug.LogWarning(report[i]);
                if (errors > 0)
                    Debug.LogError($"Bridge Run validation failed: {errors} error(s), {warnings} warning(s).");
                else
                    Debug.Log($"Bridge Run validation passed with {warnings} warning(s).");
            }

            if (openedByValidator)
                EditorSceneManager.CloseScene(scene, true);

            return errors == 0;
        }

        private static void ValidateTriggerPhysics<T>(T[] triggers, System.Action<string> error)
            where T : Component
        {
            for (int i = 0; i < triggers.Length; i++)
            {
                Collider collider = triggers[i].GetComponent<Collider>();
                Rigidbody body = triggers[i].GetComponent<Rigidbody>();
                if (collider == null || !collider.isTrigger)
                    error(triggers[i].name + " must have a trigger Collider.");
                if (body == null || !body.isKinematic || body.useGravity)
                    error(triggers[i].name + " must have a kinematic, gravity-free Rigidbody.");
            }
        }

        private static void ValidateGateMath(System.Action<string> error)
        {
            CheckValue("Add gate", 8, GateMath.Apply(3, GateOperation.Add, 5), error);
            CheckValue("Multiply gate", 6, GateMath.Apply(3, GateOperation.Multiply, 2), error);
            CheckValue("Subtraction floor", 0, GateMath.Apply(3, GateOperation.Subtract, 5), error);
            CheckValue("Upper clamp", 999, GateMath.Apply(999, GateOperation.Multiply, int.MaxValue), error);
            CheckValue("Negative input clamp", 5, GateMath.Apply(-100, GateOperation.Add, 5), error);
        }

        private static void CheckValue<T>(string label, T expected, T actual, System.Action<string> error)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                error($"{label}: expected {expected}, got {actual}.");
        }

        private static T[] FindAll<T>(GameObject[] roots) where T : Component
        {
            List<T> found = new List<T>();
            for (int i = 0; i < roots.Length; i++)
                found.AddRange(roots[i].GetComponentsInChildren<T>(true));
            return found.ToArray();
        }

        private static void RequireCount(int actual, int expected, string label, System.Action<string> error)
        {
            if (actual != expected)
                error($"Expected {expected} {label} component(s), found {actual}.");
        }

        private static void CheckReference<T>(T[] components, string propertyName, Object expected,
            System.Action<string> error) where T : Component
        {
            if (expected == null)
                return;

            for (int i = 0; i < components.Length; i++)
            {
                SerializedObject serialized = new SerializedObject(components[i]);
                SerializedProperty property = serialized.FindProperty(propertyName);
                if (property == null || property.objectReferenceValue != expected)
                    error($"{typeof(T).Name}.{propertyName} is not wired to the expected reference.");
            }
        }

        private static void CheckButtonAction(Button[] buttons, string buttonName,
            Object expectedTarget, string expectedMethod, System.Action<string> error)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].name != buttonName)
                    continue;

                int listenerCount = buttons[i].onClick.GetPersistentEventCount();
                for (int listener = 0; listener < listenerCount; listener++)
                {
                    if (buttons[i].onClick.GetPersistentTarget(listener) == expectedTarget &&
                        buttons[i].onClick.GetPersistentMethodName(listener) == expectedMethod)
                        return;
                }

                error(buttonName + " is not wired to " + expectedTarget.GetType().Name + "." + expectedMethod + ".");
                return;
            }

            error("Expected button '" + buttonName + "' was not found.");
        }

        private static void CheckObjectReference(Component component, string propertyName,
            System.Action<string> error, string message)
        {
            SerializedObject serialized = new SerializedObject(component);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null || property.objectReferenceValue == null)
                error(message);
        }
    }
}
#endif
