using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Overworldly.UI
{
    public enum StateBadgeType { Owned, Equipped, Locked, MaxLevel, New, Available, Warning }

    /// <summary>Reusable short status label. Supply localized text from the presenter.</summary>
    public sealed class StateBadge : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private Image background;
        [SerializeField] private Color positive = new Color(0.16f, 0.48f, 0.34f);
        [SerializeField] private Color neutral = new Color(0.25f, 0.30f, 0.38f);
        [SerializeField] private Color warning = new Color(0.72f, 0.38f, 0.12f);

        public void Present(string localizedLabel, StateBadgeType type)
        {
            if (label != null) label.text = localizedLabel ?? string.Empty;
            if (background == null) return;

            background.color = type switch
            {
                StateBadgeType.Owned or StateBadgeType.Equipped or StateBadgeType.Available => positive,
                StateBadgeType.Warning or StateBadgeType.Locked => warning,
                _ => neutral
            };
        }
    }
}
