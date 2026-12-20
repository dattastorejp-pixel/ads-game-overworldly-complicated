using NUnit.Framework;
using Overworldly.Gameplay.BridgeRun;
using UnityEditor;
using UnityEngine;

namespace Overworldly.Tests.EditMode
{
    public sealed class BridgeBossSpawnerTests
    {
        private GameObject sessionHost;
        private GameObject hero;
        private GameObject bossPrefabHost;
        private GameObject projectilePrefabHost;
        private GameObject spawnerHost;
        private GameObject spawnedBoss;
        private BridgeRunSession session;
        private BridgeBossSpawner spawner;

        [SetUp]
        public void SetUp()
        {
            sessionHost = new GameObject("BridgeBossSpawnerTests_Session");
            session = sessionHost.AddComponent<BridgeRunSession>();

            hero = new GameObject("BridgeBossSpawnerTests_Hero");

            bossPrefabHost = new GameObject("BridgeBossSpawnerTests_BossPrefab");
            bossPrefabHost.AddComponent<BridgeEnemyHealth>();
            bossPrefabHost.AddComponent<BridgeBossController>();

            projectilePrefabHost = new GameObject("BridgeBossSpawnerTests_ProjectilePrefab");
            projectilePrefabHost.AddComponent<SphereCollider>();
            projectilePrefabHost.AddComponent<Rigidbody>();
            projectilePrefabHost.AddComponent<BridgeBossProjectile>();

            spawnerHost = new GameObject("BridgeBossSpawnerTests_Spawner");
            spawnerHost.SetActive(false);
            spawner = spawnerHost.AddComponent<BridgeBossSpawner>();

            SerializedObject serialized = new SerializedObject(spawner);
            serialized.FindProperty("session").objectReferenceValue = session;
            serialized.FindProperty("hero").objectReferenceValue = hero.transform;
            serialized.FindProperty("bossPrefab").objectReferenceValue = bossPrefabHost.GetComponent<BridgeBossController>();
            serialized.FindProperty("projectilePrefab").objectReferenceValue = projectilePrefabHost.GetComponent<BridgeBossProjectile>();
            serialized.ApplyModifiedPropertiesWithoutUndo();

            spawnerHost.SetActive(true);
        }

        [TearDown]
        public void TearDown()
        {
            if (spawnerHost != null) Object.DestroyImmediate(spawnerHost);
            if (sessionHost != null) Object.DestroyImmediate(sessionHost);
            if (hero != null) Object.DestroyImmediate(hero);
            if (bossPrefabHost != null) Object.DestroyImmediate(bossPrefabHost);
            if (projectilePrefabHost != null) Object.DestroyImmediate(projectilePrefabHost);
            if (spawnedBoss != null) Object.DestroyImmediate(spawnedBoss);
        }

        [Test]
        public void SpawnBoss_RequiresRunningAndRejectsDuplicateSpawn()
        {
            Assert.That(spawner.SpawnBoss(), Is.False);
            Assert.That(spawner.ActiveBoss, Is.Null);

            Assert.That(session.StartRun(), Is.True);
            Assert.That(spawner.SpawnBoss(), Is.True);
            Assert.That(spawner.ActiveBoss, Is.Not.Null);
            Assert.That(spawner.BossDefeated, Is.False);

            Assert.That(spawner.SpawnBoss(), Is.False);
        }

        [Test]
        public void PauseKeepsBossAliveButFailureDespawnsIt()
        {
            Assert.That(session.StartRun(), Is.True);
            Assert.That(spawner.SpawnBoss(), Is.True);
            spawnedBoss = spawner.ActiveBoss.gameObject;

            Assert.That(session.Pause(), Is.True);
            Assert.That(spawner.ActiveBoss, Is.Not.Null);

            Assert.That(session.Resume(), Is.True);
            Assert.That(session.FailRun(), Is.True);
            Assert.That(spawner.ActiveBoss, Is.Null);
        }

        [Test]
        public void BossDefeat_RegistersOneDefeatAndReplayResetsEncounter()
        {
            session.StartRun();
            Assert.That(spawner.SpawnBoss(), Is.True);

            BridgeBossController boss = spawner.ActiveBoss;
            spawnedBoss = boss.gameObject;
            // Invoke the death event directly: this isolates spawner lifecycle logic
            // without exercising Unity's deferred Destroy behavior in EditMode.
            boss.Health.Died.Invoke();
            boss.Health.Died.Invoke();
            Assert.That(spawner.BossDefeated, Is.True);
            Assert.That(spawner.ActiveBoss, Is.Null);
            Assert.That(session.EnemiesDefeated, Is.EqualTo(1));
            Assert.That(spawner.SpawnBoss(), Is.False, "A defeated boss must not respawn during the same attempt.");

            Assert.That(session.CompleteRun(), Is.True);
            Assert.That(session.ResetForNextRun(), Is.True);
            Assert.That(spawner.BossDefeated, Is.False);
            Assert.That(spawner.ActiveBoss, Is.Null);
        }
    }
}
