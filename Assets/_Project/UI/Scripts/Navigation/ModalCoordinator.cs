using System.Collections.Generic;
using UnityEngine;

namespace Overworldly.UI
{
    /// <summary>Serializes modal presentation so blocking dialogs close in last-in, first-out order.</summary>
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
            CloseEntry(modalStack.Pop());
            RefreshDimmer();
            return true;
        }

        /// <summary>Closes a modal only when it is the current top entry.</summary>
        public bool Close(GameObject modal)
        {
            if (modal == null || modalStack.Count == 0 || modalStack.Peek() != modal)
                return false;

            CloseEntry(modalStack.Pop());
            RefreshDimmer();
            return true;
        }

        public void CloseAll()
        {
            while (modalStack.Count > 0)
                CloseEntry(modalStack.Pop());

            RefreshDimmer();
        }

        private static void CloseEntry(GameObject modal)
        {
            if (modal != null) modal.SetActive(false);
        }

        private void RefreshDimmer()
        {
            if (dimmer != null) dimmer.SetActive(modalStack.Count > 0);
        }
    }
}
