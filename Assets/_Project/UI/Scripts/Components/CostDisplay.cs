using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Overworldly.UI
{
    /// <summary>Displays a formatted resource cost and whether the player can afford it.</summary>
    public sealed class CostDisplay : MonoBehaviour
    {
        [SerializeField] private TMP_Text amountLabel;
        [SerializeField] private Image resourceIcon;
        [SerializeField] private Image affordabilityIndicator;
        [SerializeField] private Color affordableColor = new Color(0.25f, 0.85f, 0.48f);
        [SerializeField] private Color insufficientColor = new Color(0.95f, 0.30f, 0.28f);

        public void Present(string formattedAmount, Sprite icon, bool canAfford)
        {
            if (amountLabel != null) amountLabel.text = formattedAmount ?? string.Empty;
            if (resourceIcon != null)
            {
                resourceIcon.sprite = icon;
                resourceIcon.enabled = icon != null;
            }
            if (affordabilityIndicator != null)
                affordabilityIndicator.color = canAfford ? affordableColor : insufficientColor;
        }
    }
}
