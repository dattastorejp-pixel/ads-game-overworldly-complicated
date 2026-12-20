using System.Collections.Generic;
using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Spawns a small lane-distributed enemy group ahead of the lead hero.</summary>
    public sealed class BridgeEnemyWaveSpawner : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private Transform hero;
        [SerializeField] private BridgeEnemyHealth enemyPrefab;
        [SerializeField] private BridgeBossProjectile hostileProjectilePrefab;
        [SerializeField, Min(1)] private int enemyCount = 3;
        [SerializeField, Min(1f)] private float spawnDistance = 18f;
        [SerializeField, Min(0.5f)] private float rowSpacing = 2f;
        [SerializeField] private float[] laneOffsets = { -2f, 0f, 2f };

        private readonly List<BridgeEnemyHealth> spawnedEnemies = new List<BridgeEnemyHealth>();

        private void OnEnable()
        {
            if (session != null)
                session.PhaseChanged.AddListener(HandlePhaseChanged);
        }

        private void OnDisable()
        {
            if (session != null)
                session.PhaseChanged.RemoveListener(HandlePhaseChanged);

            ClearWave();
        }

        public bool SpawnWave()
        {
            if (session == null || session.Phase != RunPhase.Running ||
                hero == null || enemyPrefab == null || hostileProjectilePrefab == null)
                return false;

            PruneDestroyedEnemies();
            int laneCount = Mathf.Max(1, laneOffsets == null ? 0 : laneOffsets.Length);

            for (int i = 0; i < enemyCount; i++)
            {
                float laneOffset = laneOffsets != null && laneOffsets.Length > 0
                    ? laneOffsets[i % laneOffsets.Length]
                    : 0f;
                int row = i / laneCount;

                Vector3 spawnPosition = hero.position
                    + hero.forward * (spawnDistance + row * rowSpacing)
                    + hero.right * laneOffset;

                BridgeEnemyHealth enemy = Instantiate(
                    enemyPrefab,
                    spawnPosition,
                    Quaternion.LookRotation(-hero.forward, Vector3.up));

                enemy.Died.AddListener(HandleEnemyDied);
                BridgeEnemyRangedAttack rangedAttack = enemy.GetComponent<BridgeEnemyRangedAttack>();
                if (rangedAttack != null)
                    rangedAttack.Initialize(session, hero, hostileProjectilePrefab);
                spawnedEnemies.Add(enemy);
            }

            return true;
        }

        private void HandleEnemyDied()
        {
            if (session != null)
                session.RegisterEnemyDefeat();
        }

        private void HandlePhaseChanged(RunPhase phase)
        {
            if (phase == RunPhase.Ready || phase == RunPhase.Won || phase == RunPhase.Lost)
                ClearWave();
        }

        private void ClearWave()
        {
            for (int i = 0; i < spawnedEnemies.Count; i++)
            {
                if (spawnedEnemies[i] != null)
                    Destroy(spawnedEnemies[i].gameObject);
            }

            spawnedEnemies.Clear();
        }

        private void PruneDestroyedEnemies()
        {
            for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
            {
                if (spawnedEnemies[i] == null)
                    spawnedEnemies.RemoveAt(i);
            }
        }

        private void OnValidate()
        {
            enemyCount = Mathf.Max(1, enemyCount);
            spawnDistance = Mathf.Max(1f, spawnDistance);
            rowSpacing = Mathf.Max(0.5f, rowSpacing);
        }
    }
}