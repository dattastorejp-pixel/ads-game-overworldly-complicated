using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Void-returning UI command adapter for the run's pause lifecycle.</summary>
    public sealed class BridgeRunPauseCommands : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;

        public void Pause()
        {
            if (session != null)
                session.Pause();
        }

        public void Resume()
        {
            if (session != null)
                session.Resume();
        }

        public void TogglePause()
        {
            if (session == null)
                return;

            if (session.Phase == RunPhase.Running)
                session.Pause();
            else if (session.Phase == RunPhase.Paused)
                session.Resume();
        }
    }
}