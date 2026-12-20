using TMPro;
using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Read-only HUD and result binding for the current bridge attempt.</summary>
    public sealed class BridgeRunHudPresenter : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private BridgeHeroHealth heroHealth;
        [SerializeField] private BridgeBossSpawner bossSpawner;
        [SerializeField] private TMP_Text bossStatusLabel;
        [SerializeField] private TMP_Text healthLabel;
        [SerializeField] private TMP_Text squadCountLabel;
        [SerializeField] private TMP_Text phaseLabel;
        [SerializeField] private TMP_Text killsLabel;
        [SerializeField] private TMP_Text rewardLabel;
        [SerializeField] private TMP_Text resultTitleLabel;
        [SerializeField] private TMP_Text steerHintLabel;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private GameObject pausePanel;

        private BridgeBossController trackedBoss;
        private int trackedBossHealth = -1;
        private bool trackedBossDefeated;
        private bool bossStatusInitialized;

        private void Update()
        {
            UpdateBossStatus();
        }

        private void OnEnable()
        {
            if (session == null)
                return;

            session.SquadCountChanged.AddListener(UpdateSquadCount);
            session.PhaseChanged.AddListener(UpdatePhase);
            session.EnemyDefeated.AddListener(UpdateKills);
            session.RewardCreditsChanged.AddListener(UpdateReward);
            if (heroHealth != null)
            {
                heroHealth.HealthChanged.AddListener(UpdateHealth);
                UpdateHealth(heroHealth.CurrentHealth);
            }

            UpdateSquadCount(session.SquadCount);
            UpdatePhase(session.Phase);
            UpdateKills(session.EnemiesDefeated);
            UpdateReward(session.RewardCredits);
            UpdateBossStatus();
        }

        private void OnDisable()
        {
            if (session == null)
                return;

            session.SquadCountChanged.RemoveListener(UpdateSquadCount);
            session.PhaseChanged.RemoveListener(UpdatePhase);
            session.EnemyDefeated.RemoveListener(UpdateKills);
            session.RewardCreditsChanged.RemoveListener(UpdateReward);
            if (heroHealth != null)
                heroHealth.HealthChanged.RemoveListener(UpdateHealth);
        }

        private void UpdateSquadCount(int count)
        {
            if (squadCountLabel != null)
                squadCountLabel.text = $"SQUAD  {count:000}";
        }

        private void UpdateKills(int count)
        {
            if (killsLabel != null)
                killsLabel.text = $"DEFEATED  {count:00}";
        }

        private void UpdateBossStatus()
        {
            if (bossStatusLabel == null || bossSpawner == null)
                return;

            if (bossSpawner.BossDefeated)
            {
                if (!bossStatusInitialized || !trackedBossDefeated)
                    bossStatusLabel.text = "BOSS  DEFEATED";

                trackedBoss = null;
                trackedBossHealth = -1;
                trackedBossDefeated = true;
                bossStatusInitialized = true;
                return;
            }

            BridgeBossController activeBoss = bossSpawner.ActiveBoss;
            if (activeBoss == null || activeBoss.Health == null)
            {
                if (!bossStatusInitialized || trackedBoss != null || trackedBossHealth != -1 || trackedBossDefeated)
                    bossStatusLabel.text = "BOSS  INCOMING";

                trackedBoss = null;
                trackedBossHealth = -1;
                trackedBossDefeated = false;
                bossStatusInitialized = true;
                return;
            }

            int health = activeBoss.Health.CurrentHealth;
            if (!bossStatusInitialized || activeBoss != trackedBoss ||
                health != trackedBossHealth || trackedBossDefeated)
                bossStatusLabel.text = $"BOSS  {health:00}/{activeBoss.Health.StartingHealth:00}";

            trackedBoss = activeBoss;
            trackedBossHealth = health;
            trackedBossDefeated = false;
            bossStatusInitialized = true;
        }

        private void UpdateHealth(int health)
        {
            if (healthLabel != null)
                healthLabel.text = $"HERO  {health:000}";
        }

        private void UpdateReward(int credits)
        {
            if (rewardLabel != null)
                rewardLabel.text = $"CREDITS  +{credits:000}";
        }

        private void UpdatePhase(RunPhase phase)
        {
            if (phaseLabel != null)
            {
                phaseLabel.text = phase switch
                {
                    RunPhase.Ready => "READY",
                    RunPhase.Running => "RUNNING",
                    RunPhase.Paused => "PAUSED",
                    RunPhase.Won => "CLEARED",
                    RunPhase.Lost => "FAILED",
                    _ => phase.ToString().ToUpperInvariant()
                };
            }

            if (steerHintLabel != null)
                steerHintLabel.gameObject.SetActive(phase == RunPhase.Ready);

            bool isTerminal = phase == RunPhase.Won || phase == RunPhase.Lost;
            if (pausePanel != null)
                pausePanel.SetActive(phase == RunPhase.Paused);
            if (resultPanel != null)
                resultPanel.SetActive(isTerminal);

            if (resultTitleLabel != null && isTerminal)
                resultTitleLabel.text = phase == RunPhase.Won ? "RUN CLEARED" : "RUN FAILED";
        }
    }
}