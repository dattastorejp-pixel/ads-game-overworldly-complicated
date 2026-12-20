using UnityEngine;

namespace Overworldly.UI
{
    /// <summary>Minimal screen lifecycle. Domain state remains outside the view.</summary>
    public abstract class ScreenView : MonoBehaviour
    {
        public virtual void OnScreenShown() => gameObject.SetActive(true);
        public virtual void OnScreenHidden() => gameObject.SetActive(false);
    }
}
