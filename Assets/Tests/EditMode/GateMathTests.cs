using System;
using NUnit.Framework;
using Overworldly.Gameplay.BridgeRun;

namespace Overworldly.Tests.EditMode
{
    public sealed class GateMathTests
    {
        [TestCase(3, GateOperation.Add, 5, 8)]
        [TestCase(3, GateOperation.Multiply, 2, 6)]
        [TestCase(3, GateOperation.Subtract, 1, 2)]
        [TestCase(3, GateOperation.Subtract, 5, 0)]
        [TestCase(0, GateOperation.Multiply, 99, 0)]
        [TestCase(998, GateOperation.Add, 10, 999)]
        [TestCase(999, GateOperation.Multiply, 999, 999)]
        public void Apply_UsesExpectedArithmeticAndClamps(
            int current, GateOperation operation, int operand, int expected)
        {
            Assert.That(GateMath.Apply(current, operation, operand), Is.EqualTo(expected));
        }

        [Test]
        public void Apply_ClampsNegativeCurrentBeforeApplyingOperation()
        {
            Assert.That(GateMath.Apply(-100, GateOperation.Add, 5), Is.EqualTo(5));
        }

        [Test]
        public void Apply_TreatsNonPositiveOperandAsOne()
        {
            Assert.That(GateMath.Apply(7, GateOperation.Add, 0), Is.EqualTo(8));
            Assert.That(GateMath.Apply(7, GateOperation.Multiply, -5), Is.EqualTo(7));
        }

        [Test]
        public void Apply_UsesWideIntermediateForOverflowingMultiplication()
        {
            Assert.That(GateMath.Apply(999, GateOperation.Multiply, int.MaxValue), Is.EqualTo(999));
        }

        [Test]
        public void Apply_RejectsUnknownOperation()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => GateMath.Apply(3, (GateOperation)999, 2));
        }

        [TestCase(-10, 0)]
        [TestCase(0, 0)]
        [TestCase(1, 1)]
        [TestCase(999, 999)]
        [TestCase(1000, 999)]
        public void Clamp_EnforcesSquadBounds(int value, int expected)
        {
            Assert.That(GateMath.Clamp(value), Is.EqualTo(expected));
        }
    }
}