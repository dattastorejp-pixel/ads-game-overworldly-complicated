using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Overworldly.UI
{
    /// <summary>Routes platform Back/Escape input to the top modal, then screen history.</summary>
    public sealed class AndroidBackInput : MonoBehaviour
    {
        [SerializeField] private ModalCoordinator modals;
        [SerializeField] private NavigationCoordinator navigation;

        private void Update()
        {
            if (!WasBackPressed())
                return;

            if (modals != null && modals.CloseTop())
                return;

            if (navigation != null)
                navigation.GoBack();
        }

        private static bool WasBackPressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            return keyboard != null &&
                   (keyboard.escapeKey.wasPressedThisFrame ||
                    keyboard.backspaceKey.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace);
#endif
        }
    }
}
