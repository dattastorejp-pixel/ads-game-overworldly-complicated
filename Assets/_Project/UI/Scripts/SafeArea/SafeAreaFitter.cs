using UnityEngine;
namespace Overworldly.UI
{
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
                Refresh();
        }

        public void Refresh()
        {
            if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
            Rect safe = Screen.safeArea;
            Vector2 anchorMin = safe.position;
            Vector2 anchorMax = safe.position + safe.size;
            anchorMin.x /= Screen.width; anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width; anchorMax.y /= Screen.height;
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            lastSafeArea = safe;
            lastResolution = new Vector2Int(Screen.width, Screen.height);
            lastOrientation = Screen.orientation;
        }
    }
}