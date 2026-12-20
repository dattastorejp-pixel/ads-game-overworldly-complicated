using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Overworldly.UI
{
    /// <summary>Reusable confirmation modal. The caller supplies the action and consequence text.</summary>
    public sealed class ConfirmationDialog : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private ModalCoordinator modalCoordinator;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text messageLabel;
        [SerializeField] private GameButton confirmButton;
        [SerializeField] private GameButton cancelButton;
        [SerializeField] private UnityEvent onConfirmed = new UnityEvent();
        [SerializeField] private UnityEvent onCancelled = new UnityEvent();

        public UnityEvent Confirmed => onConfirmed;
        public UnityEvent Cancelled => onCancelled;

        private void Awake()
        {
            if (confirmButton != null) confirmButton.Clicked.AddListener(Confirm);
            if (cancelButton != null) cancelButton.Clicked.AddListener(Cancel);
            if (panel != null) panel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (confirmButton != null) confirmButton.Clicked.RemoveListener(Confirm);
            if (cancelButton != null) cancelButton.Clicked.RemoveListener(Cancel);
        }

        public void Open(string title, string consequence, string confirmLabel = "Confirm",
            string cancelLabel = "Cancel", bool isDestructive = false)
        {
            if (titleLabel != null) titleLabel.text = title ?? string.Empty;
            if (messageLabel != null) messageLabel.text = consequence ?? string.Empty;

            if (confirmButton != null)
            {
                confirmButton.SetLabel(confirmLabel);
                confirmButton.SetStyle(isDestructive ? GameButtonStyle.Destructive : GameButtonStyle.Primary);
                confirmButton.SetState(GameButtonState.Normal);
            }

            if (cancelButton != null)
            {
                cancelButton.SetLabel(cancelLabel);
                cancelButton.SetStyle(GameButtonStyle.Secondary);
                cancelButton.SetState(GameButtonState.Normal);
            }

            if (modalCoordinator != null)
                modalCoordinator.Open(panel);
            else if (panel != null)
                panel.SetActive(true);
        }

        private bool TryClosePanel()
        {
            if (panel == null) return false;
            if (modalCoordinator != null) return modalCoordinator.Close(panel);

            panel.SetActive(false);
            return true;
        }

        private void Confirm()
        {
            if (TryClosePanel()) onConfirmed.Invoke();
        }

        private void Cancel()
        {
            if (TryClosePanel()) onCancelled.Invoke();
        }
    }
}
