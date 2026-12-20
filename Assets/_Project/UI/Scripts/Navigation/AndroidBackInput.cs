using UnityEngine;
namespace Overworldly.UI
{
    public sealed class AndroidBackInput : MonoBehaviour
    {
        [SerializeField] private ModalCoordinator modals;
        [SerializeField] private NavigationCoordinator navigation;

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape) && !Input.GetKeyDown(KeyCode.Backspace)) return;
            if (modals != null && modals.CloseTop()) return;
            if (navigation != null) navigation.GoBack();
        }
    }
}