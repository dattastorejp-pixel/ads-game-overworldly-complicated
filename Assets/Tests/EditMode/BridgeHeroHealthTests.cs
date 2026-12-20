using NUnit.Framework;
using Overworldly.Gameplay.BridgeRun;
using UnityEditor;
using UnityEngine;

namespace Overworldly.Tests.EditMode
{
    public sealed class BridgeHeroHealthTests
    {
        private GameObject host;
        private BridgeRunSession session;
        private BridgeHeroHealth health;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("BridgeHeroHealthTests");
            host.SetActive(false);

            session = host.AddComponent<BridgeRunSession>();
            host.AddComponent<CharacterController>();
            health = host.AddComponent<BridgeHeroHealth>();

            SerializedObject serialized = new SerializedObject(health);
            serialized.FindProperty("session").objectReferenceValue = session;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            host.SetActive(true);
        }

        [TearDown]
        public void TearDown()
        {
            if (host != null)
                Object.DestroyImmediate(host);
        }

        [Test]
        public void Damage_IsRejectedOutsideRunningPhase()
        {
            Assert.That(health.CurrentHealth, Is.EqualTo(100));
            Assert.That(health.TakeDamage(25), Is.False);
            Assert.That(health.CurrentHealth, Is.EqualTo(100));
        }

        [Test]
        public void Damage_ReducesHealthAndFailsRunAtZero()
        {
            Assert.That(session.StartRun(), Is.True);
            Assert.That(health.TakeDamage(35), Is.True);
            Assert.That(health.CurrentHealth, Is.EqualTo(65));
            Assert.That(health.TakeDamage(100), Is.True);
            Assert.That(health.CurrentHealth, Is.Zero);
            Assert.That(session.Phase, Is.EqualTo(RunPhase.Lost));
        }

        [Test]
        public void Retry_RestoresMaximumHealth()
        {
            session.StartRun();
            health.TakeDamage(40);
            Assert.That(health.CurrentHealth, Is.EqualTo(60));

            health.TakeDamage(100);
            Assert.That(session.Phase, Is.EqualTo(RunPhase.Lost));
            Assert.That(session.ResetForNextRun(), Is.True);
            Assert.That(health.CurrentHealth, Is.EqualTo(100));
        }
    }
}