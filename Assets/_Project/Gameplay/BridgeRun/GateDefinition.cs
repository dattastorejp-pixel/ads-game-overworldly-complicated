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

        public string DisplayName => displayName;
        public GateOperation Operation => operation;
        public int Operand => operand;
        public string ShortLabel => operation switch
        {
            GateOperation.Add => $"+{operand}",
            GateOperation.Multiply => $"×{operand}",
            GateOperation.Subtract => $"−{operand}",
            _ => operand.ToString()
        };

        private void OnValidate()
        {
            operand = Mathf.Max(1, operand);
            if (string.IsNullOrWhiteSpace(displayName))
                displayName = operation.ToString();
        }
    }
}