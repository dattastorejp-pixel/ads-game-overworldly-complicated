using System.Collections.Generic;
using UnityEngine;

namespace Overworldly.UI
{
    /// <summary>Serializes modal presentation so blocking dialogs close in last-in, first-out order.</summary>
    public sealed class ModalCoordinator : MonoBehaviour
    {
        [SerializeField] private GameObject dimmer;
        private readonly List<GameObject> modalStack = new List<GameObject>();

        public bool HasOpenModal
        {
            get
            {
                PruneInvalidEntries();
                return modalStack.Count > 0;
            }
        }

        public void Open(GameObject modal)
        {
            PruneInvalidEntries();
            if (modal == null || modalStack.Contains(modal))
                return;

            modalStack.Add(modal);
            modal.SetActive(true);
            RefreshDimmer();
        }

        public bool CloseTop()
        {
            PruneInvalidEntries();
            if (modalStack.Count == 0)
                return false;

            int topIndex = modalStack.Count - 1;
            CloseEntry(modalStack[topIndex]);
            modalStack.RemoveAt(topIndex);
            RefreshDimmer();
            return true;
        }

        /// <summary>Closes a modal only when it is the current top entry.</summary>
        public bool Close(GameObject modal)
        {
            PruneInvalidEntries();
            int topIndex = modalStack.Count - 1;
            if (modal == null || topIndex < 0 || modalStack[topIndex] != modal)
                return false;

            CloseEntry(modalStack[topIndex]);
            modalStack.RemoveAt(topIndex);
            RefreshDimmer();
            return true;
        }

        public void CloseAll()
        {
            for (int i = modalStack.Count - 1; i >= 0; i--)
                CloseEntry(modalStack[i]);

            modalStack.Clear();
            RefreshDimmer();
        }

        private void PruneInvalidEntries()
        {
            // A destroyed or externally deactivated modal must not trap Android Back.
            for (int i = modalStack.Count - 1; i >= 0; i--)
            {
                GameObject modal = modalStack[i];
                if (modal == null || !modal.activeInHierarchy)
                    modalStack.RemoveAt(i);
            }

            RefreshDimmer();
        }

        private static void CloseEntry(GameObject modal)
        {
            if (modal != null)
                modal.SetActive(false);
        }

        private void RefreshDimmer()
        {
            if (dimmer != null)
                dimmer.SetActive(modalStack.Count > 0);
        }
    }
}