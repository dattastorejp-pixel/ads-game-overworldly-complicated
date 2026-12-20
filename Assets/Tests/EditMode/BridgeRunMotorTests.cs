using NUnit.Framework;
using Overworldly.Gameplay.BridgeRun;
using UnityEngine;

namespace Overworldly.Tests.EditMode
{
    public sealed class BridgeRunMotorTests
    {
        private GameObject host;
        private BridgeRunnerMotor motor;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("BridgeRunMotorTests");
            host.AddComponent<CharacterController>();
            motor = host.AddComponent<BridgeRunnerMotor>();
        }

        [TearDown]
        public void TearDown()
        {
            if (host != null)
                Object.DestroyImmediate(host);
        }

        [Test]
        public void ForwardBlock_PreservesSteeringAndCanBeReleased()
        {
            motor.SetSteering(0.5f);
            motor.SetForwardBlocked(true);

            Assert.That(motor.IsForwardBlocked, Is.True);
            Assert.That(motor.Steering, Is.EqualTo(0.5f));

            motor.SetForwardBlocked(false);
            Assert.That(motor.IsForwardBlocked, Is.False);
        }

        [Test]
        public void ResetForRun_ClearsForwardBlockAndSteering()
        {
            motor.SetSteering(-1f);
            motor.SetForwardBlocked(true);

            motor.ResetForRun();

            Assert.That(motor.IsForwardBlocked, Is.False);
            Assert.That(motor.Steering, Is.Zero);
        }
    }
}
