#if UNITY_EDITOR
using System.Collections.Generic;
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
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath))
            {
                Debug.LogError("Bridge Run scene is missing. Run Build Bridge Run Prototype first.");
                return;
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
                return;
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
            ValidateSessionLifecycle(Error);

            GameObject[] roots = scene.GetRootGameObjects();
            BridgeRunSession[] sessions = FindAll<BridgeRunSession>(roots);
            BridgeRunnerMotor[] motors = FindAll<BridgeRunnerMotor>(roots);
            BridgeHeroHealth[] heroHealth = FindAll<BridgeHeroHealth>(roots);
            BridgeRunMotorBinding[] motorBindings = FindAll<BridgeRunMotorBinding>(roots);
            BridgeSquadVisuals[] squadVisuals = FindAll<BridgeSquadVisuals>(roots);
            BridgeAutoWeapon[] weapons = FindAll<BridgeAutoWeapon>(roots);
            BridgeEnemyWaveSpawner[] waveSpawners = FindAll<BridgeEnemyWaveSpawner>(roots);
            BridgeBossSpawner[] bossSpawners = FindAll<BridgeBossSpawner>(roots);
            BridgeRunTouchSteering[] touchZones = FindAll<BridgeRunTouchSteering>(roots);
            BridgeRunHudPresenter[] hudPresenters = FindAll<BridgeRunHudPresenter>(roots);
            GateTrigger[] gates = FindAll<GateTrigger>(roots);
            BridgeEnemyWaveTrigger[] waves = FindAll<BridgeEnemyWaveTrigger>(roots);
            BridgeBossSpawnTrigger[] bossTriggers = FindAll<BridgeBossSpawnTrigger>(roots);
            BridgeRunOutcomeTrigger[] outcomes = FindAll<BridgeRunOutcomeTrigger>(roots);

            RequireCount(sessions.Length, 1, "BridgeRunSession", Error);
            RequireCount(motors.Length, 1, "BridgeRunnerMotor", Error);
            RequireCount(heroHealth.Length, 1, "BridgeHeroHealth", Error);
            RequireCount(motorBindings.Length, 1, "BridgeRunMotorBinding", Error);
            RequireCount(squadVisuals.Length, 1, "BridgeSquadVisuals", Error);
            RequireCount(weapons.Length, 1, "BridgeAutoWeapon", Error);
            RequireCount(waveSpawners.Length, 1, "BridgeEnemyWaveSpawner", Error);
            RequireCount(bossSpawners.Length, 1, "BridgeBossSpawner", Error);
            RequireCount(touchZones.Length, 1, "BridgeRunTouchSteering", Error);
            RequireCount(hudPresenters.Length, 1, "BridgeRunHudPresenter", Error);
            RequireCount(gates.Length, 6, "GateTrigger", Error);
            RequireCount(waves.Length, 2, "BridgeEnemyWaveTrigger", Error);
            RequireCount(bossTriggers.Length, 1, "BridgeBossSpawnTrigger", Error);
            RequireCount(outcomes.Length, 1, "BridgeRunOutcomeTrigger", Error);

            if (sessions.Length == 1)
            {
                CheckReference(motorBindings, "session", sessions[0], Error);
                CheckReference(heroHealth, "session", sessions[0], Error);
                CheckReference(squadVisuals, "session", sessions[0], Error);
                CheckReference(weapons, "session", sessions[0], Error);
                CheckReference(waveSpawners, "session", sessions[0], Error);
                CheckReference(bossSpawners, "session", sessions[0], Error);
                CheckReference(touchZones, "session", sessions[0], Error);
                CheckReference(hudPresenters, "session", sessions[0], Error);
                CheckReference(gates, "session", sessions[0], Error);
                CheckReference(waves, "session", sessions[0], Error);
                CheckReference(bossTriggers, "session", sessions[0], Error);
                CheckReference(outcomes, "session", sessions[0], Error);
            }

            if (motors.Length == 1)
            {
                CheckReference(touchZones, "motor", motors[0], Error);
                if (motors[0].GetComponent<CharacterController>() == null)
                    Error("Hero is missing CharacterController.");
            }

            if (heroHealth.Length == 1)
                CheckReference(hudPresenters, "heroHealth", heroHealth[0], Error);

            if (bossSpawners.Length == 1)
            {
                CheckReference(hudPresenters, "bossSpawner", bossSpawners[0], Error);
                CheckReference(outcomes, "requiredBossSpawner", bossSpawners[0], Error);
                CheckReference(bossSpawners, "hero", motors.Length == 1 ? motors[0].transform : null, Error);
            }

            if (waveSpawners.Length == 1)
            {
                CheckReference(waveSpawners, "hero", motors.Length == 1 ? motors[0].transform : null, Error);
                CheckReference(waves, "spawner", waveSpawners[0], Error);
            }

            if (gates.Length == 6)
            {
                for (int i = 0; i < gates.Length; i++)
                    CheckObjectReference(gates[i], "gate", Error, "GateTrigger has no GateDefinition.");
            }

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

            SafeAreaFitter[] safeAreaFitters = FindAll<SafeAreaFitter>(roots);
            RequireCount(safeAreaFitters.Length, 1, "SafeAreaFitter", Error);

            Canvas[] canvases = FindAll<Canvas>(roots);
            RequireCount(canvases.Length, 1, "Canvas", Error);
            if (canvases.Length == 1 && canvases[0].GetComponent<GraphicRaycaster>() == null)
                Error("Canvas is missing GraphicRaycaster.");

            EventSystem[] eventSystems = FindAll<EventSystem>(roots);
            RequireCount(eventSystems.Length, 1, "EventSystem", Error);
            if (eventSystems.Length == 1 && eventSystems[0].GetComponent<InputSystemUIInputModule>() == null)
                Error("EventSystem is missing InputSystemUIInputModule.");

            GameObject squadPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "SquadUnit.prefab");
            GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "Enemy.prefab");
            GameObject projectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "Projectile.prefab");
            GameObject bossPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "Boss.prefab");
            GameObject bossProjectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "BossProjectile.prefab");

            if (squadPrefab == null) Error("SquadUnit.prefab is missing.");
            if (enemyPrefab == null || enemyPrefab.GetComponent<BridgeEnemyHealth>() == null)
                Error("Enemy.prefab is missing or has no BridgeEnemyHealth.");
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

            if (TMP_Settings.defaultFontAsset == null)
                Warning("TMP default font is missing; import TMP Essential Resources before Play Mode.");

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
        }

        private static void ValidateGateMath(System.Action<string> error)
        {
            CheckValue("Add gate", 8, GateMath.Apply(3, GateOperation.Add, 5), error);
            CheckValue("Multiply gate", 6, GateMath.Apply(3, GateOperation.Multiply, 2), error);
            CheckValue("Subtraction floor", 0, GateMath.Apply(3, GateOperation.Subtract, 5), error);
            CheckValue("Upper clamp", 999, GateMath.Apply(999, GateOperation.Multiply, int.MaxValue), error);
            CheckValue("Negative input clamp", 5, GateMath.Apply(-100, GateOperation.Add, 5), error);
        }

        private static void ValidateSessionLifecycle(System.Action<string> error)
        {
            GameObject testObject = new GameObject("BridgeRunSession_SmokeTest");
            GateDefinition testGate = ScriptableObject.CreateInstance<GateDefinition>();
            try
            {
                BridgeRunSession session = testObject.AddComponent<BridgeRunSession>();
                CheckValue("Initial run phase", RunPhase.Ready, session.Phase, error);
                CheckValue("Initial squad count", 3, session.SquadCount, error);

                if (!session.StartRun()) error("Session smoke test could not start a run.");
                if (!session.ApplyGate(testGate)) error("Session smoke test could not apply a gate.");
                CheckValue("Gate-updated squad count", 8, session.SquadCount, error);

                if (!session.Pause()) error("Session smoke test could not pause.");
                if (session.ApplyGate(testGate)) error("Session accepted a gate while paused.");
                if (!session.Resume()) error("Session smoke test could not resume.");

                session.RegisterEnemyDefeat();
                if (!session.CompleteRun()) error("Session smoke test could not complete.");
                CheckValue("Clear reward", 35, session.RewardCredits, error);
                if (!session.ResetForNextRun()) error("Session smoke test could not reset after clear.");
                CheckValue("Replay phase", RunPhase.Ready, session.Phase, error);
                CheckValue("Replay squad count", 3, session.SquadCount, error);
                CheckValue("Replay defeat count", 0, session.EnemiesDefeated, error);
                CheckValue("Replay reward", 0, session.RewardCredits, error);

                if (!session.StartRun()) error("Session smoke test could not start failure attempt.");
                session.RegisterEnemyDefeat();
                if (!session.FailRun()) error("Session smoke test could not fail.");
                CheckValue("Failure reward", 5, session.RewardCredits, error);
                if (!session.ResetForNextRun()) error("Session smoke test could not reset after failure.");
            }
            finally
            {
                Object.DestroyImmediate(testGate);
                Object.DestroyImmediate(testObject);
            }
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
