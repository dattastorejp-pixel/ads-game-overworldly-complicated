using System;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Pure gate arithmetic, independent of scene objects and persistent player data.</summary>
    public static class GateMath
    {
        public const int MinimumSquadCount = 0;
        public const int MaximumSquadCount = 999;

        public static int Apply(int currentCount, GateOperation operation, int operand)
        {
            int safeCurrent = Clamp(currentCount);
            int safeOperand = Math.Max(1, operand);
            long result;

            switch (operation)
            {
                case GateOperation.Add:
                    result = (long)safeCurrent + safeOperand;
                    break;
                case GateOperation.Multiply:
                    result = (long)safeCurrent * safeOperand;
                    break;
                case GateOperation.Subtract:
                    result = (long)safeCurrent - safeOperand;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(operation), operation, "Unknown gate operation.");
            }

            return Clamp(result);
        }

        public static int Clamp(long count)
        {
            if (count < MinimumSquadCount) return MinimumSquadCount;
            if (count > MaximumSquadCount) return MaximumSquadCount;
            return (int)count;
        }
    }
}