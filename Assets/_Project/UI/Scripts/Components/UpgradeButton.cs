using TMPro;
using UnityEngine;

namespace Overworldly.UI
{
    /// <summary>Displays an upgrade offer; it never changes progression or spends resources itself.</summary>
    public sealed class UpgradeButton : MonoBehaviour
    {
        [SerializeField] private GameButton button;
        [SerializeField] private TMP_Text costLabel;
        [SerializeField] private TMP_Text valuePreviewLabel;

        public void Present(string actionLabel, string formattedCost, string beforeAfter,
            bool canUpgrade, bool isMaxLevel, bool isProcessing)
        {
            if (button == null) return;

            button.SetStyle(GameButtonStyle.Primary);
            button.SetLabel(isMaxLevel ? "MAX LEVEL" : actionLabel);
            if (costLabel != null) costLabel.text = formattedCost ?? string.Empty;
            if (valuePreviewLabel != null) valuePreviewLabel.text = beforeAfter ?? string.Empty;

            if (isProcessing) button.SetState(GameButtonState.Loading);
            else if (isMaxLevel || !canUpgrade) button.SetState(GameButtonState.Disabled);
            else button.SetState(GameButtonState.Normal);
        }
    }
}
