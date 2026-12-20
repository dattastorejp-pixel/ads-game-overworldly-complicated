using TMPro;
using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Read-only HUD binding for the current run phase and supporting squad count.</summary>
    public sealed class BridgeRunHudPresenter : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private TMP_Text squadCountLabel;
        [SerializeField] private TMP_Text phaseLabel;

        private void OnEnable()
        {
            if (session == null)
                return;

            session.SquadCountChanged.AddListener(UpdateSquadCount);
            session.PhaseChanged.AddListener(UpdatePhase);
            UpdateSquadCount(session.SquadCount);
            UpdatePhase(session.Phase);
        }

        private void OnDisable()
        {
            if (session == null)
                return;

            session.SquadCountChanged.RemoveListener(UpdateSquadCount);
            session.PhaseChanged.RemoveListener(UpdatePhase);
        }

        private void UpdateSquadCount(int count)
        {
            if (squadCountLabel != null)
                squadCountLabel.text = $"SQUAD  {count:000}";
        }

        private void UpdatePhase(RunPhase phase)
        {
            if (phaseLabel == null)
                return;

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
    }
}