using NUnit.Framework;
using Overworldly.Gameplay.BridgeRun;
using UnityEngine;

namespace Overworldly.Tests.EditMode
{
    public sealed class BridgeRunSessionTests
    {
        private GameObject host;
        private BridgeRunSession session;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("BridgeRunSessionTests");
            session = host.AddComponent<BridgeRunSession>();
        }

        [TearDown]
        public void TearDown()
        {
            if (host != null)
                Object.DestroyImmediate(host);
        }

        [Test]
        public void NewSession_StartsReadyWithPrototypeSquad()
        {
            Assert.That(session.Phase, Is.EqualTo(RunPhase.Ready));
            Assert.That(session.SquadCount, Is.EqualTo(3));
            Assert.That(session.EnemiesDefeated, Is.Zero);
            Assert.That(session.RewardCredits, Is.Zero);
        }

        [Test]
        public void RunPhaseTransitions_RejectInvalidCommands()
        {
            Assert.That(session.Pause(), Is.False);
            Assert.That(session.Resume(), Is.False);
            Assert.That(session.CompleteRun(), Is.False);
            Assert.That(session.StartRun(), Is.True);
            Assert.That(session.StartRun(), Is.False);
            Assert.That(session.Pause(), Is.True);
            Assert.That(session.Pause(), Is.False);
            Assert.That(session.Resume(), Is.True);
            Assert.That(session.Phase, Is.EqualTo(RunPhase.Running));
        }

        [Test]
        public void GateApplication_RequiresRunningPhaseAndChangesSquad()
        {
            GateDefinition gate = ScriptableObject.CreateInstance<GateDefinition>();
            try
            {
                Assert.That(session.ApplyGate(gate), Is.False);
                Assert.That(session.StartRun(), Is.True);
                Assert.That(session.ApplyGate(gate), Is.True);
                Assert.That(session.SquadCount, Is.EqualTo(8));
            }
            finally
            {
                Object.DestroyImmediate(gate);
            }
        }

        [Test]
        public void ClearReward_IncludesDefeatsAndClearBonus()
        {
            session.StartRun();
            session.RegisterEnemyDefeat();
            session.RegisterEnemyDefeat();

            Assert.That(session.CompleteRun(), Is.True);
            Assert.That(session.Phase, Is.EqualTo(RunPhase.Won));
            Assert.That(session.RewardCredits, Is.EqualTo(45));
            Assert.That(session.RegisterEnemyDefeat(), Is.False);
        }

        [Test]
        public void FailureReward_UsesReducedDefeatValue()
        {
            session.StartRun();
            session.RegisterEnemyDefeat();
            session.RegisterEnemyDefeat();

            Assert.That(session.FailRun(), Is.True);
            Assert.That(session.Phase, Is.EqualTo(RunPhase.Lost));
            Assert.That(session.RewardCredits, Is.EqualTo(10));
        }

        [Test]
        public void PhaseChanged_EmitsOnlySuccessfulTransitions()
        {
            int notifications = 0;
            RunPhase lastPhase = RunPhase.Ready;
            session.PhaseChanged.AddListener(phase =>
            {
                notifications++;
                lastPhase = phase;
            });

            Assert.That(session.Pause(), Is.False);
            Assert.That(session.StartRun(), Is.True);
            Assert.That(session.StartRun(), Is.False);
            Assert.That(session.Pause(), Is.True);
            Assert.That(session.Resume(), Is.True);

            Assert.That(notifications, Is.EqualTo(3));
            Assert.That(lastPhase, Is.EqualTo(RunPhase.Running));
        }

        [Test]
        public void Replay_EmitsFreshDefaultValuesBeforeReadyPhase()
        {
            GateDefinition gate = ScriptableObject.CreateInstance<GateDefinition>();
            try
            {
                session.StartRun();
                session.ApplyGate(gate);
                session.RegisterEnemyDefeat();
                session.CompleteRun();

                int squadNotifications = 0;
                int defeatNotifications = 0;
                int rewardNotifications = 0;
                session.SquadCountChanged.AddListener(_ => squadNotifications++);
                session.EnemyDefeated.AddListener(_ => defeatNotifications++);
                session.RewardCreditsChanged.AddListener(_ => rewardNotifications++);

                Assert.That(session.ResetForNextRun(), Is.True);
                Assert.That(squadNotifications, Is.EqualTo(1));
                Assert.That(defeatNotifications, Is.EqualTo(1));
                Assert.That(rewardNotifications, Is.EqualTo(1));
                Assert.That(session.Phase, Is.EqualTo(RunPhase.Ready));
            }
            finally
            {
                Object.DestroyImmediate(gate);
            }
        }

        [Test]
        public void Replay_ResetsTemporaryRunState()
        {
            GateDefinition gate = ScriptableObject.CreateInstance<GateDefinition>();
            try
            {
                session.StartRun();
                session.ApplyGate(gate);
                session.RegisterEnemyDefeat();
                session.CompleteRun();

                Assert.That(session.ResetForNextRun(), Is.True);
                Assert.That(session.Phase, Is.EqualTo(RunPhase.Ready));
                Assert.That(session.SquadCount, Is.EqualTo(3));
                Assert.That(session.EnemiesDefeated, Is.Zero);
                Assert.That(session.RewardCredits, Is.Zero);
            }
            finally
            {
                Object.DestroyImmediate(gate);
            }
        }
    }
}