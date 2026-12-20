using UnityEngine;
using UnityEngine.Events;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Minimal target health for the first bridge combat prototype.</summary>
    public sealed class BridgeEnemyHealth : MonoBehaviour
    {
        [SerializeField, Min(1)] private int startingHealth = 3;
        [SerializeField] private UnityEvent onDied = new UnityEvent();

        public int CurrentHealth { get; private set; }
        public int StartingHealth => Mathf.Max(1, startingHealth);
        public bool IsAlive => CurrentHealth > 0;
        public UnityEvent Died => onDied;

        private void Awake()
        {
            CurrentHealth = Mathf.Max(1, startingHealth);
        }

        public bool TakeDamage(int amount)
        {
            if (!IsAlive || amount <= 0)
                return false;

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
            if (CurrentHealth > 0)
                return true;

            onDied.Invoke();
            Destroy(gameObject);
            return true;
        }
    }
}