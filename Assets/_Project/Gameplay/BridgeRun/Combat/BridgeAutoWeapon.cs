using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Prototype auto-fire with allocation-free nearest-target acquisition inside a forward cone.</summary>
    public sealed class BridgeAutoWeapon : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private Transform muzzle;
        [SerializeField] private BridgeProjectile projectilePrefab;
        [SerializeField, Min(0.05f)] private float fireInterval = 0.45f;
        [SerializeField, Min(0f)] private float projectileSpeed = 24f;
        [SerializeField, Min(1)] private int damage = 1;
        [SerializeField, Min(1f)] private float targetRange = 55f;
        [SerializeField, Range(-1f, 1f)] private float forwardConeDot = 0.25f;
        [SerializeField] private LayerMask targetLayers = Physics.DefaultRaycastLayers;

        private readonly Collider[] targetBuffer = new Collider[32];
        private float cooldown;

        private void OnEnable()
        {
            if (session != null)
                session.PhaseChanged.AddListener(HandlePhaseChanged);
        }

        private void OnDisable()
        {
            if (session != null)
                session.PhaseChanged.RemoveListener(HandlePhaseChanged);
        }

        private void Update()
        {
            if (session == null || session.Phase != RunPhase.Running)
                return;

            cooldown -= Time.deltaTime;
            if (cooldown > 0f)
                return;

            Fire();
            cooldown = Mathf.Max(0.05f, fireInterval);
        }

        private void Fire()
        {
            if (projectilePrefab == null)
                return;

            Transform origin = muzzle != null ? muzzle : transform;
            Vector3 direction = FindTargetDirection(origin);
            BridgeProjectile projectile = Instantiate(
                projectilePrefab,
                origin.position,
                Quaternion.LookRotation(direction, Vector3.up));

            projectile.Launch(direction, projectileSpeed, damage, session);
        }

        private Vector3 FindTargetDirection(Transform origin)
        {
            Vector3 forward = origin.forward;
            int hitCount = Physics.OverlapSphereNonAlloc(
                origin.position,
                targetRange,
                targetBuffer,
                targetLayers,
                QueryTriggerInteraction.Ignore);

            float nearestDistanceSquared = float.MaxValue;
            Vector3 bestDirection = forward;

            for (int i = 0; i < hitCount; i++)
            {
                Collider candidate = targetBuffer[i];
                if (candidate == null)
                    continue;

                BridgeEnemyHealth enemy = candidate.GetComponentInParent<BridgeEnemyHealth>();
                if (enemy == null || !enemy.IsAlive)
                    continue;

                Vector3 offset = enemy.transform.position - origin.position;
                float distanceSquared = offset.sqrMagnitude;
                if (distanceSquared < 0.01f || distanceSquared >= nearestDistanceSquared)
                    continue;

                Vector3 candidateDirection = offset / Mathf.Sqrt(distanceSquared);
                if (Vector3.Dot(forward, candidateDirection) < forwardConeDot)
                    continue;

                nearestDistanceSquared = distanceSquared;
                bestDirection = candidateDirection;
            }

            return bestDirection;
        }

        private void HandlePhaseChanged(RunPhase phase)
        {
            if (phase == RunPhase.Ready)
                cooldown = 0f;
        }

        private void OnValidate()
        {
            fireInterval = Mathf.Max(0.05f, fireInterval);
            projectileSpeed = Mathf.Max(0f, projectileSpeed);
            damage = Mathf.Max(1, damage);
            targetRange = Mathf.Max(1f, targetRange);
        }
    }
}