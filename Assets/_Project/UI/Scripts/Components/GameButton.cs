using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace Overworldly.UI
{
    public enum GameButtonStyle { Primary, Secondary, Tertiary, Destructive, Economy, IconOnly }
    public enum GameButtonState { Normal, Selected, Disabled, Loading, Success, Error }

    /// <summary>Shared visual and interaction foundation for all runtime buttons.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class GameButton : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text label;
        [SerializeField] private GameObject loadingIndicator;

        [Header("Style colours")]
        [SerializeField] private Color primary = new Color(0.12f, 0.72f, 0.95f);
        [SerializeField] private Color secondary = new Color(0.16f, 0.22f, 0.30f);
        [SerializeField] private Color tertiary = new Color(0.10f, 0.14f, 0.20f);
        [SerializeField] private Color destructive = new Color(0.78f, 0.20f, 0.22f);
        [SerializeField] private Color economy = new Color(0.18f, 0.58f, 0.38f);
        [SerializeField] private Color disabled = new Color(0.25f, 0.28f, 0.32f);
        [SerializeField] private Color selected = new Color(0.12f, 0.52f, 0.72f);
        [SerializeField] private Color success = new Color(0.16f, 0.62f, 0.36f);
        [SerializeField] private Color error = new Color(0.75f, 0.18f, 0.20f);

        [Header("Events")]
        [SerializeField] private UnityEvent onClicked = new UnityEvent();

        [SerializeField] private GameButtonStyle style = GameButtonStyle.Primary;
        private GameButtonState state = GameButtonState.Normal;
        private GameButtonState stateBeforeLoading = GameButtonState.Normal;

        public bool IsInteractable => button != null && button.interactable;
        public GameButtonState State => state;
        public UnityEvent Clicked => onClicked;

        private void Reset() => button = GetComponent<Button>();

        private void Awake()
        {
            if (button == null) button = GetComponent<Button>();
            if (button == null)
            {
                Debug.LogError("GameButton requires a uGUI Button component.", this);
                enabled = false;
                return;
            }

            button.onClick.AddListener(HandleClick);
            ConfigureButtonFeedback();
            ApplyVisuals();
        }

        private void OnDestroy()
        {
            if (button != null) button.onClick.RemoveListener(HandleClick);
        }

        public void SetLabel(string value)
        {
            if (label != null) label.text = value ?? string.Empty;
        }

        public void SetStyle(GameButtonStyle value)
        {
            style = value;
            ApplyVisuals();
        }

        public void SetState(GameButtonState value)
        {
            if (value == GameButtonState.Loading)
            {
                SetLoading(true);
                return;
            }

            state = value;
            if (stateBeforeLoading == GameButtonState.Loading)
                stateBeforeLoading = value;
            ApplyVisuals();
        }

        public void SetInteractable(bool value)
        {
            if (!value)
            {
                SetState(GameButtonState.Disabled);
                return;
            }

            if (state == GameButtonState.Disabled)
                SetState(GameButtonState.Normal);
            else
                ApplyVisuals();
        }

        public void SetLoading(bool value)
        {
            if (value)
            {
                if (state != GameButtonState.Loading)
                    stateBeforeLoading = state;

                state = GameButtonState.Loading;
            }
            else if (state == GameButtonState.Loading)
            {
                state = stateBeforeLoading;
            }

            ApplyVisuals();
        }

        private void ConfigureButtonFeedback()
        {
            // The component owns the base colour; Button tinting adds lightweight hover/press feedback.
            if (background != null && button.targetGraphic == null)
                button.targetGraphic = background;

            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            colors.pressedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = Color.white;
            colors.colorMultiplier = 1f;
            button.colors = colors;
        }

        private void HandleClick()
        {
            if (state == GameButtonState.Loading || state == GameButtonState.Disabled) return;
            onClicked.Invoke();
        }

        private void ApplyVisuals()
        {
            if (button == null) return;

            bool canClick = state != GameButtonState.Disabled && state != GameButtonState.Loading;
            button.interactable = canClick;

            if (background != null)
            {
                Color baseColor = style switch
                {
                    GameButtonStyle.Primary => primary,
                    GameButtonStyle.Secondary => secondary,
                    GameButtonStyle.Tertiary => tertiary,
                    GameButtonStyle.Destructive => destructive,
                    GameButtonStyle.Economy => economy,
                    _ => tertiary
                };

                background.color = state switch
                {
                    GameButtonState.Disabled => disabled,
                    GameButtonState.Selected => selected,
                    GameButtonState.Loading => baseColor * 0.8f,
                    GameButtonState.Success => success,
                    GameButtonState.Error => error,
                    _ => baseColor
                };
            }

            if (loadingIndicator != null)
                loadingIndicator.SetActive(state == GameButtonState.Loading);
        }
    }
}