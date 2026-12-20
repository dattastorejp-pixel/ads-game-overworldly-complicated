using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public sealed class BridgeBossSpawnTrigger : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private BridgeBossSpawner spawner;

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

        private void Update()
        {
            if (blockedMotor != null && spawner != null && spawner.BossDefeated)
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
            if (consumed || session == null || spawner == null ||
                session.Phase != RunPhase.Running ||
                other.GetComponentInParent<BridgeRunnerMotor>() == null)
                return;

            BridgeRunnerMotor motor = other.GetComponentInParent<BridgeRunnerMotor>();
            if (!spawner.SpawnBoss())
                return;

            consumed = true;
            blockedMotor = motor;
            blockedMotor.SetForwardBlocked(true);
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