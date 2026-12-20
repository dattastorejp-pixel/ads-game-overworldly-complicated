using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    public enum RunOutcome
    {
        Clear,
        Fail
    }

    /// <summary>Ends the current attempt when the lead hero crosses a finish or failure volume.</summary>
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public sealed class BridgeRunOutcomeTrigger : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private RunOutcome outcome = RunOutcome.Clear;
        [SerializeField] private BridgeBossSpawner requiredBossSpawner;

        private Collider triggerCollider;
        private BridgeRunnerMotor blockedMotor;
        private bool consumed;

        private void Awake()
        {
            triggerCollider = GetComponent<Collider>();
        }

        private void OnEnable()
        {
            if (session != null)
            {
                session.PhaseChanged.AddListener(HandlePhaseChanged);
                if (session.Phase == RunPhase.Ready)
                    ResetTrigger();
            }
        }

        private void OnDisable()
        {
            if (session != null)
                session.PhaseChanged.RemoveListener(HandlePhaseChanged);

            ClearForwardBlock();
        }

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;

            Rigidbody body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        private void OnValidate()
        {
            Collider trigger = GetComponent<Collider>();
            if (trigger != null)
                trigger.isTrigger = true;

            Rigidbody body = GetComponent<Rigidbody>();
            if (body != null)
            {
                body.isKinematic = true;
                body.useGravity = false;
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (consumed || session == null || session.Phase != RunPhase.Running)
                return;

            BridgeRunnerMotor motor = other.GetComponentInParent<BridgeRunnerMotor>();
            if (motor == null)
                return;

            if (outcome == RunOutcome.Clear && requiredBossSpawner != null &&
                !requiredBossSpawner.BossDefeated)
            {
                // Fallback if the dedicated boss marker was missed: spawn the boss ahead
                // and hold the runner here until the encounter is actually complete.
                if (requiredBossSpawner.ActiveBoss == null)
                    requiredBossSpawner.SpawnBoss();

                blockedMotor = motor;
                blockedMotor.SetForwardBlocked(true);
                return;
            }

            ClearForwardBlock();
            consumed = true;
            if (outcome == RunOutcome.Clear)
                session.CompleteRun();
            else
                session.FailRun();

            if (triggerCollider != null)
                triggerCollider.enabled = false;
        }

        private void OnTriggerExit(Collider other)
        {
            BridgeRunnerMotor motor = other.GetComponentInParent<BridgeRunnerMotor>();
            if (motor != null && motor == blockedMotor)
                ClearForwardBlock();
        }

        private void HandlePhaseChanged(RunPhase phase)
        {
            if (phase == RunPhase.Ready)
                ResetTrigger();
        }

        private void ResetTrigger()
        {
            ClearForwardBlock();
            consumed = false;
            if (triggerCollider != null)
                triggerCollider.enabled = true;
        }

        private void ClearForwardBlock()
        {
            if (blockedMotor != null)
                blockedMotor.SetForwardBlocked(false);

            blockedMotor = null;
        }
    }
}