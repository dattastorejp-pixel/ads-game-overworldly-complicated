using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    public enum GateOperation
    {
        Add,
        Multiply,
        Subtract
    }

    /// <summary>Designer-authored gate effect. The first prototype applies it to supporting squad count.</summary>
    [CreateAssetMenu(menuName = "Overworldly/Bridge Run/Gate Definition", fileName = "Gate_")]
    public sealed class GateDefinition : ScriptableObject
    {
        [SerializeField] private string displayName = "Recruit";
        [SerializeField] private GateOperation operation = GateOperation.Add;
        [SerializeField, Min(1)] private int operand = 5;
        [SerializeField] private string shortLabel = "+5";

        public string DisplayName => displayName;
        public GateOperation Operation => operation;
        public int Operand => operand;
        public string ShortLabel => shortLabel;

        private void OnValidate()
        {
            operand = Mathf.Max(1, operand);
            if (string.IsNullOrWhiteSpace(displayName))
                displayName = operation.ToString();
            if (string.IsNullOrWhiteSpace(shortLabel))
                shortLabel = operation switch
                {
                    GateOperation.Add => $"+{operand}",
                    GateOperation.Multiply => $"×{operand}",
                    GateOperation.Subtract => $"−{operand}",
                    _ => operand.ToString()
                };
        }
    }
}