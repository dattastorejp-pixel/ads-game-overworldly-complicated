using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Simple enemy ranged pressure; attacks only while the current run is active.</summary>
    [RequireComponent(typeof(BridgeEnemyHealth))]
    public sealed class BridgeEnemyRangedAttack : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float fireInterval = 2.6f;
        [SerializeField, Min(0f)] private float projectileSpeed = 10f;
        [SerializeField, Min(1)] private int projectileDamage = 5;
        [SerializeField, Min(0f)] private float muzzleForwardOffset = 0.65f;
        [SerializeField, Min(0f)] private float muzzleHeight = 0.8f;

        private BridgeEnemyHealth health;
        private BridgeRunSession session;
        private Transform hero;
        private BridgeBossProjectile projectilePrefab;
        private float cooldown;
        private bool initialized;

        private void Awake()
        {
            health = GetComponent<BridgeEnemyHealth>();
        }

        public void Initialize(BridgeRunSession runSession, Transform heroTarget,
            BridgeBossProjectile hostileProjectilePrefab)
        {
            session = runSession;
            hero = heroTarget;
            projectilePrefab = hostileProjectilePrefab;
            cooldown = 1.1f;
            initialized = true;
        }

        private void Update()
        {
            if (!initialized || session == null || session.Phase != RunPhase.Running ||
                hero == null || projectilePrefab == null || health == null || !health.IsAlive)
                return;

            cooldown -= Time.deltaTime;
            if (cooldown > 0f)
                return;

            Fire();
            cooldown = Mathf.Max(0.1f, fireInterval);
        }

        private void Fire()
        {
            Vector3 origin = transform.position + transform.forward * muzzleForwardOffset
                + Vector3.up * muzzleHeight;
            Vector3 target = hero.position + Vector3.up;
            Vector3 direction = target - origin;
            if (direction.sqrMagnitude < 0.001f)
                direction = -transform.forward;
            direction.Normalize();

            BridgeBossProjectile projectile = Instantiate(
                projectilePrefab,
                origin,
                Quaternion.LookRotation(direction, Vector3.up));
            projectile.Launch(direction, projectileSpeed, projectileDamage, session);
        }

        private void OnValidate()
        {
            fireInterval = Mathf.Max(0.1f, fireInterval);
            projectileSpeed = Mathf.Max(0f, projectileSpeed);
            projectileDamage = Mathf.Max(1, projectileDamage);
            muzzleForwardOffset = Mathf.Max(0f, muzzleForwardOffset);
            muzzleHeight = Mathf.Max(0f, muzzleHeight);
        }
    }
}