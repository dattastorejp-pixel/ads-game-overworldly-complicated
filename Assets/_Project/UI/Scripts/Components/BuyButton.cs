using TMPro;
using UnityEngine;

namespace Overworldly.UI
{
    /// <summary>Presentation wrapper. The owning presenter still performs and validates purchases.</summary>
    public sealed class BuyButton : MonoBehaviour
    {
        [SerializeField] private GameButton button;
        [SerializeField] private TMP_Text costLabel;

        public void Present(string actionLabel, string formattedCost, bool isAffordable, bool isUnlocked, bool isProcessing)
        {
            if (button == null) return;

            button.SetStyle(GameButtonStyle.Economy);
            button.SetLabel(actionLabel);
            if (costLabel != null) costLabel.text = formattedCost ?? string.Empty;

            if (isProcessing) button.SetState(GameButtonState.Loading);
            else if (!isUnlocked || !isAffordable) button.SetState(GameButtonState.Disabled);
            else button.SetState(GameButtonState.Normal);
        }
    }
}
