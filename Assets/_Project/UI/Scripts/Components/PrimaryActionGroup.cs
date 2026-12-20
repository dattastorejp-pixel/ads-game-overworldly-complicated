using UnityEngine;

namespace Overworldly.UI
{
    /// <summary>Applies consistent primary/secondary hierarchy to a paired action group.</summary>
    public sealed class PrimaryActionGroup : MonoBehaviour
    {
        [SerializeField] private GameButton primaryButton;
        [SerializeField] private GameButton secondaryButton;

        private void Awake() => ApplyStyles();

        public void ApplyStyles()
        {
            if (primaryButton != null) primaryButton.SetStyle(GameButtonStyle.Primary);
            if (secondaryButton != null) secondaryButton.SetStyle(GameButtonStyle.Secondary);
        }

        public void SetPrimaryEnabled(bool enabled)
        {
            if (primaryButton != null) primaryButton.SetInteractable(enabled);
        }

        public void SetSecondaryEnabled(bool enabled)
        {
            if (secondaryButton != null) secondaryButton.SetInteractable(enabled);
        }
    }
}
