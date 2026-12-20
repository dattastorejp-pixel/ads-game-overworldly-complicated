using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Lightweight follow camera for the prototype bridge lane; no Cinemachine dependency.</summary>
    public sealed class BridgeRunCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private Vector3 offset = new Vector3(0f, 7f, -10f);
        [SerializeField, Min(0f)] private float positionSmoothTime = 0.12f;
        [SerializeField, Min(0f)] private float rotationSharpness = 8f;
        [SerializeField, Min(0f)] private float lookAheadDistance = 8f;
        [SerializeField] private bool lookAtTarget = true;

        private Vector3 velocity;

        private void OnEnable()
        {
            if (session == null)
                return;

            session.PhaseChanged.AddListener(HandlePhaseChanged);
            if (session.Phase == RunPhase.Ready)
                SnapToTarget();
        }

        private void OnDisable()
        {
            if (session != null)
                session.PhaseChanged.RemoveListener(HandlePhaseChanged);
        }

        public void SnapToTarget()
        {
            if (target == null)
                return;

            velocity = Vector3.zero;
            transform.position = target.position + offset;
            if (lookAtTarget)
            {
                Vector3 lookTarget = target.position + target.forward * lookAheadDistance;
                Vector3 direction = lookTarget - transform.position;
                if (direction.sqrMagnitude > 0.001f)
                    transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            }
        }

        private void HandlePhaseChanged(RunPhase phase)
        {
            if (phase == RunPhase.Ready)
                SnapToTarget();
        }

        public void SetTarget(Transform value)
        {
            target = value;
            velocity = Vector3.zero;
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref velocity,
                positionSmoothTime);

            if (lookAtTarget)
            {
                Vector3 lookTarget = target.position + target.forward * lookAheadDistance;
                Vector3 direction = lookTarget - transform.position;
                if (direction.sqrMagnitude > 0.001f)
                {
                    Quaternion desiredRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                    float blend = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
                    transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, blend);
                }
            }
        }

        private void OnValidate()
        {
            positionSmoothTime = Mathf.Max(0f, positionSmoothTime);
            rotationSharpness = Mathf.Max(0f, rotationSharpness);
            lookAheadDistance = Mathf.Max(0f, lookAheadDistance);
        }
    }
}