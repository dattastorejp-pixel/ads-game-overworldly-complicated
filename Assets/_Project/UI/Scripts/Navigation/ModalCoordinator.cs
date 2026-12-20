using System.Collections.Generic;
using UnityEngine;

namespace Overworldly.UI
{
    /// <summary>Serializes modal presentation so two blocking dialogs cannot overlap accidentally.</summary>
    public sealed class ModalCoordinator : MonoBehaviour
    {
        [SerializeField] private GameObject dimmer;
        private readonly Stack<GameObject> modalStack = new Stack<GameObject>();

        public bool HasOpenModal => modalStack.Count > 0;

        public void Open(GameObject modal)
        {
            if (modal == null || modalStack.Contains(modal)) return;
            modalStack.Push(modal);
            modal.SetActive(true);
            RefreshDimmer();
        }

        public bool CloseTop()
        {
            if (modalStack.Count == 0) return false;
            GameObject modal = modalStack.Pop();
            if (modal != null) modal.SetActive(false);
            RefreshDimmer();
            return true;
        }

        public void CloseAll()
        {
            while (modalStack.Count > 0)
            {
                GameObject modal = modalStack.Pop();
                if (modal != null) modal.SetActive(false);
            }
            RefreshDimmer();
        }

        private void RefreshDimmer()
        {
            if (dimmer != null) dimmer.SetActive(modalStack.Count > 0);
        }
    }
}
