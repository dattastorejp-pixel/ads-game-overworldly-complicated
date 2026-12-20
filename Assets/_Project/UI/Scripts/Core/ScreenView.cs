using UnityEngine;
using UnityEngine.Events;

namespace Overworldly.UI
{
    /// <summary>
    /// Reusable lifecycle for a preloaded screen root. Bind optional presentation events in the Inspector;
    /// keep all domain state and commands in presenters or application services.
    /// </summary>
    public class ScreenView : MonoBehaviour
    {
        [SerializeField] private UnityEvent onShown = new UnityEvent();
        [SerializeField] private UnityEvent onHidden = new UnityEvent();

        public virtual void OnScreenShown()
        {
            gameObject.SetActive(true);
            onShown.Invoke();
        }

        public virtual void OnScreenHidden()
        {
            onHidden.Invoke();
            gameObject.SetActive(false);
        }
    }
}
