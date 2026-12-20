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

        private void Awake()
        {
            lookup.Clear();
            foreach (var entry in screens)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.id) || entry.view == null) continue;
                if (!lookup.ContainsKey(entry.id)) lookup.Add(entry.id, entry.view);
                entry.view.OnScreenHidden();
            }

            if (!string.IsNullOrWhiteSpace(initialScreenId))
                Show(initialScreenId, false);
        }

        public bool NavigateTo(string screenId) => Show(screenId, true);

        public bool GoBack()
        {
            if (history.Count == 0) return false;
            string previous = history.Pop();
            return Show(previous, false);
        }

        public bool Show(string screenId, bool addHistory)
        {
            if (!lookup.TryGetValue(screenId, out var next) || next == null) return false;
            if (currentId == screenId) return true;

            if (addHistory && !string.IsNullOrEmpty(currentId)) history.Push(currentId);
            if (!string.IsNullOrEmpty(currentId) && lookup.TryGetValue(currentId, out var current))
                current.OnScreenHidden();

            currentId = screenId;
            next.OnScreenShown();
            onScreenChanged.Invoke(currentId);
            return true;
        }

        public void ClearHistory() => history.Clear();
    }
}
