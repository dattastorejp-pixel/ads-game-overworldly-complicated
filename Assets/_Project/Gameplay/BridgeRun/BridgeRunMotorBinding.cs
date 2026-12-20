using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Keeps the hero motor synchronized with the current run phase.</summary>
    [RequireComponent(typeof(BridgeRunnerMotor))]
    public sealed class BridgeRunMotorBinding : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        private BridgeRunnerMotor motor;
        private bool hasStarted;

        private void Awake()
        {
            motor = GetComponent<BridgeRunnerMotor>();
        }

        private void OnEnable()
        {
            if (session == null)
                return;

            session.PhaseChanged.AddListener(HandlePhaseChanged);
            if (hasStarted)
                HandlePhaseChanged(session.Phase);
        }

        private void Start()
        {
            // Start runs after all active objects have completed Awake, avoiding script-order races
            // with BridgeRunnerMotor's initial moveOnStart value.
            hasStarted = true;
            if (session != null)
                HandlePhaseChanged(session.Phase);
        }

        private void OnDisable()
        {
            if (session != null)
                session.PhaseChanged.RemoveListener(HandlePhaseChanged);

            if (motor != null)
                motor.SetRunning(false);
        }

        private void HandlePhaseChanged(RunPhase phase)
        {
            if (motor == null)
                return;

            if (phase == RunPhase.Ready)
                motor.ResetForRun();

            motor.SetRunning(phase == RunPhase.Running);
        }
    }
}