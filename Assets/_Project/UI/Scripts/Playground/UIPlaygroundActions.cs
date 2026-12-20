using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Overworldly.UI
{
    /// <summary>
    /// Presentation-only wiring for the UI Playground scene. No currency, save data,
    /// progression, or gameplay state is changed by this sample controller.
    /// </summary>
    public sealed class UIPlaygroundActions : MonoBehaviour
    {
        [SerializeField] private NavigationCoordinator navigation;
        [SerializeField] private ConfirmationDialog confirmation;
        [SerializeField] private TMP_Text feedbackLabel;
        [SerializeField] private GameButton characterButton;
        [SerializeField] private GameButton settingsButton;
        [SerializeField] private GameButton backButton;
        [SerializeField] private GameButton settingsBackButton;
        [SerializeField] private GameButton openConfirmationButton;
        [SerializeField] private GameButton sampleUpgradeButton;
        [SerializeField] private GameButton sampleBuyButton;
        [SerializeField] private GameButton runPreviewButton;

        private void Awake()
        {
            if (characterButton != null) characterButton.Clicked.AddListener(ShowCharacter);
            if (settingsButton != null) settingsButton.Clicked.AddListener(ShowSettings);
            if (backButton != null) backButton.Clicked.AddListener(GoBack);
            if (settingsBackButton != null) settingsBackButton.Clicked.AddListener(GoBack);
            if (openConfirmationButton != null) openConfirmationButton.Clicked.AddListener(OpenConfirmation);
            if (sampleUpgradeButton != null) sampleUpgradeButton.Clicked.AddListener(PreviewUpgrade);
            if (sampleBuyButton != null) sampleBuyButton.Clicked.AddListener(PreviewPurchase);
            if (runPreviewButton != null) runPreviewButton.SetInteractable(false);

            if (confirmation != null)
            {
                confirmation.Confirmed.AddListener(HandleConfirmed);
                confirmation.Cancelled.AddListener(HandleCancelled);
            }
        }

        private void OnDestroy()
        {
            if (characterButton != null) characterButton.Clicked.RemoveListener(ShowCharacter);
            if (settingsButton != null) settingsButton.Clicked.RemoveListener(ShowSettings);
            if (backButton != null) backButton.Clicked.RemoveListener(GoBack);
            if (settingsBackButton != null) settingsBackButton.Clicked.RemoveListener(GoBack);
            if (openConfirmationButton != null) openConfirmationButton.Clicked.RemoveListener(OpenConfirmation);
            if (sampleUpgradeButton != null) sampleUpgradeButton.Clicked.RemoveListener(PreviewUpgrade);
            if (sampleBuyButton != null) sampleBuyButton.Clicked.RemoveListener(PreviewPurchase);

            if (confirmation != null)
            {
                confirmation.Confirmed.RemoveListener(HandleConfirmed);
                confirmation.Cancelled.RemoveListener(HandleCancelled);
            }
        }

        private void ShowCharacter()
        {
            if (navigation != null && navigation.NavigateTo("character"))
                SetFeedback("Character preview. No persistent stats are connected.");
        }

        private void ShowSettings()
        {
            if (navigation != null && navigation.NavigateTo("settings"))
                SetFeedback("Settings preview. No device settings are changed.");
        }

        private void GoBack()
        {
            if (navigation != null && navigation.GoBack())
                SetFeedback("Returned to the previous preview screen.");
        }

        private void OpenConfirmation()
        {
            if (confirmation != null)
                confirmation.Open("Reset preview?", "This only resets the sample screen state. It does not erase player data.",
                    "RESET PREVIEW", "CANCEL", true);
        }

        private void PreviewUpgrade()
        {
            SetFeedback("Upgrade preview only. No currency or character stats were changed.");
        }

        private void PreviewPurchase()
        {
            SetFeedback("Purchase preview only. No currency or inventory was changed.");
        }

        private void HandleConfirmed()
        {
            SetFeedback("Confirmed in the UI preview. No game data was changed.");
        }

        private void HandleCancelled()
        {
            SetFeedback("Action cancelled. Nothing was changed.");
        }

        private void SetFeedback(string message)
        {
            if (feedbackLabel != null)
                feedbackLabel.text = message;
        }
    }
}
