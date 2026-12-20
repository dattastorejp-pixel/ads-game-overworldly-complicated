using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Prototype auto-fire that shoots forward only while the run is active.</summary>
    public sealed class BridgeAutoWeapon : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private Transform muzzle;
        [SerializeField] private BridgeProjectile projectilePrefab;
        [SerializeField, Min(0.05f)] private float fireInterval = 0.45f;
        [SerializeField, Min(0f)] private float projectileSpeed = 24f;
        [SerializeField, Min(1)] private int damage = 1;

        private float cooldown;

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
            BridgeProjectile projectile = Instantiate(
                projectilePrefab,
                origin.position,
                origin.rotation);

            projectile.Launch(origin.forward, projectileSpeed, damage, session);
        }
    }
}