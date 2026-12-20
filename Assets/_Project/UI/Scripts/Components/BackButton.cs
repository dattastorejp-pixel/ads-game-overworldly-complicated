using UnityEngine;

namespace Overworldly.UI
{
    /// <summary>Consistent back-action presentation. Bind its GameButton click event to the navigation presenter.</summary>
    public sealed class BackButton : MonoBehaviour
    {
        [SerializeField] private GameButton button;
        [SerializeField] private string label = "Back";

        private void Awake()
        {
            if (button == null) return;
            button.SetStyle(GameButtonStyle.Tertiary);
            button.SetLabel(label);
        }

        public void SetLabel(string value)
        {
            label = value;
            if (button != null) button.SetLabel(label);
        }
    }
}
