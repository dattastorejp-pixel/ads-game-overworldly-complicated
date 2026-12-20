using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Triggers one enemy wave when the lead hero crosses the wave marker.</summary>
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public sealed class BridgeEnemyWaveTrigger : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private BridgeEnemyWaveSpawner spawner;

        private Collider triggerCollider;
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

        private void OnTriggerEnter(Collider other)
        {
            if (consumed || session == null || spawner == null ||
                session.Phase != RunPhase.Running ||
                other.GetComponentInParent<BridgeRunnerMotor>() == null)
                return;

            if (!spawner.SpawnWave())
                return;

            consumed = true;
            if (triggerCollider != null)
                triggerCollider.enabled = false;
        }

        private void HandlePhaseChanged(RunPhase phase)
        {
            if (phase == RunPhase.Ready)
                ResetTrigger();
        }

        private void ResetTrigger()
        {
            consumed = false;
            if (triggerCollider != null)
                triggerCollider.enabled = true;
        }
    }
}