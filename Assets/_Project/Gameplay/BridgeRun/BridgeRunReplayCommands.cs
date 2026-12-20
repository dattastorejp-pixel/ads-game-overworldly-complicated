using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Void-returning replay command suitable for a result-screen Button OnClick event.</summary>
    public sealed class BridgeRunReplayCommands : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;

        public void Replay()
        {
            if (session != null)
                session.ResetForNextRun();
        }
    }
}