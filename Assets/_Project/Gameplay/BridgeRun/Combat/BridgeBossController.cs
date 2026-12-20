using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Prototype boss: a slow single shot followed by a three-shot fan at half health.</summary>
    [RequireComponent(typeof(BridgeEnemyHealth))]
    public sealed class BridgeBossController : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float firstPhaseInterval = 1.6f;
        [SerializeField, Min(0.1f)] private float secondPhaseInterval = 1f;
        [SerializeField, Min(0f)] private float projectileSpeed = 12f;
        [SerializeField, Min(1)] private int projectileDamage = 8;
        [SerializeField, Min(0f)] private float muzzleForwardOffset = 1.2f;
        [SerializeField, Min(0f)] private float muzzleHeight = 1.1f;

        private BridgeEnemyHealth health;
        private BridgeRunSession session;
        private Transform hero;
        private BridgeBossProjectile projectilePrefab;
        private float attackCooldown = 0.6f;

        public BridgeEnemyHealth Health => health;

        private void Awake()
        {
            health = GetComponent<BridgeEnemyHealth>();
        }

        public void Initialize(BridgeRunSession runSession, Transform heroTarget, BridgeBossProjectile projectile)
        {
            session = runSession;
            hero = heroTarget;
            projectilePrefab = projectile;
            attackCooldown = 0.6f;
        }

        private void Update()
        {
            if (session == null || session.Phase != RunPhase.Running ||
                hero == null || projectilePrefab == null || health == null || !health.IsAlive)
                return;

            attackCooldown -= Time.deltaTime;
            if (attackCooldown > 0f)
                return;

            bool secondPhase = health.CurrentHealth <= Mathf.CeilToInt(health.StartingHealth * 0.5f);
            FireVolley(secondPhase);
            attackCooldown = secondPhase ? secondPhaseInterval : firstPhaseInterval;
        }

        private void FireVolley(bool fan)
        {
            Vector3 origin = transform.position + transform.forward * muzzleForwardOffset
                + Vector3.up * muzzleHeight;
            Vector3 target = hero.position + Vector3.up;
            Vector3 baseDirection = (target - origin).normalized;
            int shotCount = fan ? 3 : 1;

            for (int i = 0; i < shotCount; i++)
            {
                float angle = fan ? (i - 1) * 12f : 0f;
                Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * baseDirection;
                BridgeBossProjectile projectile = Instantiate(
                    projectilePrefab,
                    origin,
                    Quaternion.LookRotation(direction, Vector3.up));
                projectile.Launch(direction, projectileSpeed, projectileDamage, session);
            }
        }

        private void OnValidate()
        {
            firstPhaseInterval = Mathf.Max(0.1f, firstPhaseInterval);
            secondPhaseInterval = Mathf.Max(0.1f, secondPhaseInterval);
            projectileSpeed = Mathf.Max(0f, projectileSpeed);
            projectileDamage = Mathf.Max(1, projectileDamage);
            muzzleForwardOffset = Mathf.Max(0f, muzzleForwardOffset);
            muzzleHeight = Mathf.Max(0f, muzzleHeight);
        }
    }
}