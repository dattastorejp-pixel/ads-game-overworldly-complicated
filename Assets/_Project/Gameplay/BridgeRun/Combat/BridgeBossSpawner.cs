using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    public sealed class BridgeBossSpawner : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private Transform hero;
        [SerializeField] private BridgeBossController bossPrefab;
        [SerializeField] private BridgeBossProjectile projectilePrefab;
        [SerializeField, Min(1f)] private float spawnDistance = 24f;
        [SerializeField] private float spawnHeight = 1f;

        private BridgeBossController activeBoss;

        public bool BossDefeated { get; private set; }
        public BridgeBossController ActiveBoss => activeBoss;

        private void OnEnable()
        {
            if (session != null)
            {
                session.PhaseChanged.AddListener(HandlePhaseChanged);
                if (session.Phase == RunPhase.Ready)
                    ResetBoss();
            }
        }

        private void OnDisable()
        {
            if (session != null)
                session.PhaseChanged.RemoveListener(HandlePhaseChanged);

            DespawnActiveBoss();
        }

        public bool SpawnBoss()
        {
            if (session == null || session.Phase != RunPhase.Running ||
                hero == null || bossPrefab == null || projectilePrefab == null ||
                activeBoss != null || BossDefeated)
                return false;

            Vector3 position = hero.position + hero.forward * spawnDistance + Vector3.up * spawnHeight;
            activeBoss = Instantiate(bossPrefab, position, Quaternion.LookRotation(-hero.forward, Vector3.up));
            activeBoss.Initialize(session, hero, projectilePrefab);
            activeBoss.Health.Died.AddListener(HandleBossDefeated);
            return true;
        }

        private void HandleBossDefeated()
        {
            if (BossDefeated)
                return;

            BossDefeated = true;
            if (session != null)
                session.RegisterEnemyDefeat();

            activeBoss = null;
        }

        private void HandlePhaseChanged(RunPhase phase)
        {
            if (phase == RunPhase.Ready)
            {
                ResetBoss();
                return;
            }

            if (phase == RunPhase.Won || phase == RunPhase.Lost)
                DespawnActiveBoss();
        }

        private void DespawnActiveBoss()
        {
            if (activeBoss == null)
                return;

            GameObject bossObject = activeBoss.gameObject;
            activeBoss = null;

            // Runtime destruction is deferred by Unity; EditMode teardown must be immediate.
            if (Application.isPlaying)
                Destroy(bossObject);
            else
                DestroyImmediate(bossObject);
        }

        private void ResetBoss()
        {
            DespawnActiveBoss();
            BossDefeated = false;
        }

        private void OnValidate()
        {
            spawnDistance = Mathf.Max(1f, spawnDistance);
            spawnHeight = Mathf.Max(0f, spawnHeight);
        }
    }
}