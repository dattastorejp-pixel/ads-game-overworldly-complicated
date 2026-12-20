using System;
using UnityEngine;
using UnityEngine.Events;

namespace Overworldly.Gameplay.BridgeRun
{
    [Serializable] public sealed class RunPhaseEvent : UnityEvent<RunPhase> { }
    [Serializable] public sealed class SquadCountEvent : UnityEvent<int> { }

    /// <summary>
    /// Owns only the current run's temporary state. Saving, rewards, hero stats, and account progression
    /// are handled by application/progression services after a terminal result.
    /// </summary>
    public sealed class BridgeRunSession : MonoBehaviour
    {
        [Header("Prototype defaults")]
        [SerializeField, Min(0)] private int startingSquadCount = 3;

        [Header("Events")]
        [SerializeField] private RunPhaseEvent onPhaseChanged = new RunPhaseEvent();
        [SerializeField] private SquadCountEvent onSquadCountChanged = new SquadCountEvent();
        [SerializeField] private UnityEvent onRunWon = new UnityEvent();
        [SerializeField] private UnityEvent onRunLost = new UnityEvent();

        public RunPhase Phase { get; private set; } = RunPhase.Ready;
        public int SquadCount { get; private set; }
        public RunPhaseEvent PhaseChanged => onPhaseChanged;
        public SquadCountEvent SquadCountChanged => onSquadCountChanged;

        private void Awake()
        {
            SquadCount = GateMath.Clamp(startingSquadCount);
            onSquadCountChanged.Invoke(SquadCount);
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

        public bool CompleteRun()
        {
            if (Phase != RunPhase.Running)
                return false;

            SetPhase(RunPhase.Won);
            onRunWon.Invoke();
            return true;
        }

        public bool FailRun()
        {
            if (Phase != RunPhase.Running)
                return false;

            SetPhase(RunPhase.Lost);
            onRunLost.Invoke();
            return true;
        }

        /// <summary>Starts a fresh attempt with the prototype baseline; does not write persistent progression.</summary>
        public bool ResetForNextRun()
        {
            if (Phase != RunPhase.Won && Phase != RunPhase.Lost)
                return false;

            SquadCount = GateMath.Clamp(startingSquadCount);
            onSquadCountChanged.Invoke(SquadCount);
            SetPhase(RunPhase.Ready);
            return true;
        }

        private void SetPhase(RunPhase next)
        {
            if (Phase == next)
                return;

            Phase = next;
            onPhaseChanged.Invoke(Phase);
        }
    }
}