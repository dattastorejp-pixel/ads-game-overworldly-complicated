using UnityEngine;

namespace Overworldly.UI
{
    /// <summary>Fits a root RectTransform to the current device safe area.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        [SerializeField] private bool refreshEveryFrame;

        private RectTransform rectTransform;
        private Rect lastSafeArea;
        private Vector2Int lastResolution;
        private ScreenOrientation lastOrientation;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            Refresh();
        }

        private void Update()
        {
            if (refreshEveryFrame || lastSafeArea != Screen.safeArea ||
                lastResolution.x != Screen.width || lastResolution.y != Screen.height ||
                lastOrientation != Screen.orientation)
            {
                Refresh();
            }
        }

        public void Refresh()
        {
            if (rectTransform == null)
                rectTransform = GetComponent<RectTransform>();

            // A zero-sized display can occur briefly during startup or a resolution change.
            // Keep the last valid anchors and retry on the next Update instead of dividing by zero.
            if (Screen.width <= 0 || Screen.height <= 0)
                return;

            Rect safe = Screen.safeArea;
            Vector2 anchorMin = safe.position;
            Vector2 anchorMax = safe.position + safe.size;

            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;

            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;

            lastSafeArea = safe;
            lastResolution = new Vector2Int(Screen.width, Screen.height);
            lastOrientation = Screen.orientation;
        }
    }
}
