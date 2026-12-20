using System;
using UnityEngine;
using UnityEngine.Events;

namespace Overworldly.Gameplay.BridgeRun
{
    [Serializable] public sealed class RunPhaseEvent : UnityEvent<RunPhase> { }
    [Serializable] public sealed class SquadCountEvent : UnityEvent<int> { }
    [Serializable] public sealed class RunRewardEvent : UnityEvent<int> { }

    /// <summary>
    /// Owns only the current run's temporary state and prototype reward summary.
    /// Persistent currency, saves, hero stats, and account progression remain external.
    /// </summary>
    public sealed class BridgeRunSession : MonoBehaviour
    {
        [Header("Prototype defaults")]
        [SerializeField, Min(0)] private int startingSquadCount = 3;

        [Header("Prototype reward tuning")]
        [SerializeField, Min(0)] private int creditsPerEnemyDefeated = 10;
        [SerializeField, Min(0)] private int clearBonusCredits = 25;
        [SerializeField, Min(0)] private int creditsPerEnemyOnFailure = 5;

        [Header("Events")]
        [SerializeField] private RunPhaseEvent onPhaseChanged = new RunPhaseEvent();
        [SerializeField] private SquadCountEvent onSquadCountChanged = new SquadCountEvent();
        [SerializeField] private SquadCountEvent onEnemyDefeated = new SquadCountEvent();
        [SerializeField] private RunRewardEvent onRewardCreditsChanged = new RunRewardEvent();
        [SerializeField] private UnityEvent onRunWon = new UnityEvent();
        [SerializeField] private UnityEvent onRunLost = new UnityEvent();

        public RunPhase Phase { get; private set; } = RunPhase.Ready;
        public int SquadCount { get; private set; }
        public int EnemiesDefeated { get; private set; }
        public int RewardCredits { get; private set; }
        public RunPhaseEvent PhaseChanged => onPhaseChanged;
        public SquadCountEvent SquadCountChanged => onSquadCountChanged;
        public SquadCountEvent EnemyDefeated => onEnemyDefeated;
        public RunRewardEvent RewardCreditsChanged => onRewardCreditsChanged;

        private void Awake()
        {
            SquadCount = GateMath.Clamp(startingSquadCount);
            onSquadCountChanged.Invoke(SquadCount);
            onEnemyDefeated.Invoke(EnemiesDefeated);
            onRewardCreditsChanged.Invoke(RewardCredits);
        }

        public bool StartRun()
        {
            if (Phase != RunPhase.Ready)
                return false;

            SetPhase(RunPhase.Running);
            return true;
        }

        public bool Pause()
        {
            if (Phase != RunPhase.Running)
                return false;

            SetPhase(RunPhase.Paused);
            return true;
        }

        public bool Resume()
        {
            if (Phase != RunPhase.Paused)
                return false;

            SetPhase(RunPhase.Running);
            return true;
        }

        public bool ApplyGate(GateDefinition gate)
        {
            if (Phase != RunPhase.Running || gate == null)
                return false;

            int nextCount = GateMath.Apply(SquadCount, gate.Operation, gate.Operand);
            if (nextCount == SquadCount)
                return true;

            SquadCount = nextCount;
            onSquadCountChanged.Invoke(SquadCount);
            return true;
        }

        public bool RegisterEnemyDefeat()
        {
            if (Phase != RunPhase.Running)
                return false;

            if (EnemiesDefeated < int.MaxValue)
                EnemiesDefeated++;
            onEnemyDefeated.Invoke(EnemiesDefeated);
            return true;
        }

        public bool CompleteRun()
        {
            if (Phase != RunPhase.Running)
                return false;

            RewardCredits = ClampReward((long)clearBonusCredits + (long)EnemiesDefeated * creditsPerEnemyDefeated);
            onRewardCreditsChanged.Invoke(RewardCredits);
            SetPhase(RunPhase.Won);
            onRunWon.Invoke();
            return true;
        }

        public bool FailRun()
        {
            if (Phase != RunPhase.Running)
                return false;

            RewardCredits = ClampReward((long)EnemiesDefeated * creditsPerEnemyOnFailure);
            onRewardCreditsChanged.Invoke(RewardCredits);
            SetPhase(RunPhase.Lost);
            onRunLost.Invoke();
            return true;
        }

        /// <summary>Starts a fresh attempt with prototype defaults; does not write persistent progression.</summary>
        public bool ResetForNextRun()
        {
            if (Phase != RunPhase.Won && Phase != RunPhase.Lost)
                return false;

            SquadCount = GateMath.Clamp(startingSquadCount);
            EnemiesDefeated = 0;
            RewardCredits = 0;
            onSquadCountChanged.Invoke(SquadCount);
            onEnemyDefeated.Invoke(EnemiesDefeated);
            onRewardCreditsChanged.Invoke(RewardCredits);
            SetPhase(RunPhase.Ready);
            return true;
        }

        private static int ClampReward(long value)
        {
            return (int)Math.Max(0L, Math.Min(int.MaxValue, value));
        }

        private void SetPhase(RunPhase next)
        {
            if (Phase == next)
                return;

            Phase = next;
            onPhaseChanged.Invoke(Phase);
        }

        private void OnValidate()
        {
            startingSquadCount = Mathf.Max(0, startingSquadCount);
            creditsPerEnemyDefeated = Mathf.Max(0, creditsPerEnemyDefeated);
            clearBonusCredits = Mathf.Max(0, clearBonusCredits);
            creditsPerEnemyOnFailure = Mathf.Max(0, creditsPerEnemyOnFailure);
        }
    }
}