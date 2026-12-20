using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Overworldly.UI
{
    /// <summary>
    /// Small stack-based screen navigator for preloaded screen roots.
    /// Register screen views in the Inspector; gameplay state is not stored here.
    /// </summary>
    public sealed class NavigationCoordinator : MonoBehaviour
    {
        [System.Serializable]
        private sealed class ScreenEntry
        {
            public string id;
            public ScreenView view;
        }

        [SerializeField] private List<ScreenEntry> screens = new List<ScreenEntry>();
        [SerializeField] private string initialScreenId;
        [SerializeField] private UnityEvent<string> onScreenChanged = new UnityEvent<string>();

        private readonly Stack<string> history = new Stack<string>();
        private readonly Dictionary<string, ScreenView> lookup = new Dictionary<string, ScreenView>();
        private string currentId;

        public string CurrentScreenId => currentId;
        public int HistoryCount => history.Count;

        private void Awake()
        {
            lookup.Clear();
            foreach (var entry in screens)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.id) || entry.view == null)
                    continue;

                if (lookup.ContainsKey(entry.id))
                {
                    Debug.LogWarning($"Duplicate screen id '{entry.id}' ignored.", this);
                    continue;
                }

                lookup.Add(entry.id, entry.view);
                entry.view.OnScreenHidden();
            }

            if (!string.IsNullOrWhiteSpace(initialScreenId))
            {
                if (!Show(initialScreenId, false))
                    Debug.LogWarning($"Initial screen '{initialScreenId}' is not registered.", this);
            }
        }

        public bool NavigateTo(string screenId) => Show(screenId, true);

        public bool GoBack()
        {
            // Do not consume history until the target is known to be valid.
            while (history.Count > 0)
            {
                string previous = history.Peek();
                if (lookup.TryGetValue(previous, out var view) && view != null)
                {
                    history.Pop();
                    return Show(previous, false);
                }

                history.Pop();
                Debug.LogWarning($"Removed stale screen '{previous}' from navigation history.", this);
            }

            return false;
        }

        public bool Show(string screenId, bool addHistory)
        {
            if (string.IsNullOrWhiteSpace(screenId) ||
                !lookup.TryGetValue(screenId, out var next) || next == null)
                return false;

            if (currentId == screenId)
                return true;

            if (addHistory && !string.IsNullOrEmpty(currentId))
                history.Push(currentId);

            if (!string.IsNullOrEmpty(currentId) &&
                lookup.TryGetValue(currentId, out var current) && current != null)
                current.OnScreenHidden();

            currentId = screenId;
            next.OnScreenShown();
            onScreenChanged.Invoke(currentId);
            return true;
        }

        public void ClearHistory() => history.Clear();
    }
}