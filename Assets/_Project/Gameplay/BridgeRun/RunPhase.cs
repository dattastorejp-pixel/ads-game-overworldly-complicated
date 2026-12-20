namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Transient state of one bridge attempt. Persistent progression lives outside this session.</summary>
    public enum RunPhase
    {
        Ready,
        Running,
        Paused,
        Won,
        Lost
    }
}