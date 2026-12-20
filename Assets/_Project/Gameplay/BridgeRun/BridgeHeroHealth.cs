using System;
using UnityEngine;
using UnityEngine.Events;

namespace Overworldly.Gameplay.BridgeRun
{
    [Serializable] public sealed class HeroHealthEvent : UnityEvent<int> { }

    /// <summary>Transient health for the lead hero. Refilled when a new attempt begins.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class BridgeHeroHealth : MonoBehaviour
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField, Min(1)] private int maximumHealth = 100;
        [SerializeField] private HeroHealthEvent onHealthChanged = new HeroHealthEvent();

        public int CurrentHealth { get; private set; }
        public int MaximumHealth => maximumHealth;
        public HeroHealthEvent HealthChanged => onHealthChanged;

        private void Awake()
        {
            CurrentHealth = Mathf.Max(1, maximumHealth);
        }

        private void OnEnable()
        {
            if (session == null)
                return;

            session.PhaseChanged.AddListener(HandlePhaseChanged);
            if (session.Phase == RunPhase.Ready)
                ResetHealth();
        }

        private void OnDisable()
        {
            if (session != null)
                session.PhaseChanged.RemoveListener(HandlePhaseChanged);
        }

        public bool TakeDamage(int amount)
        {
            if (session == null || session.Phase != RunPhase.Running ||
                amount <= 0 || CurrentHealth <= 0)
                return false;

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
            onHealthChanged.Invoke(CurrentHealth);
            if (CurrentHealth == 0)
                session.FailRun();

            return true;
        }

        private void HandlePhaseChanged(RunPhase phase)
        {
            if (phase == RunPhase.Ready)
                ResetHealth();
        }

        private void ResetHealth()
        {
            CurrentHealth = Mathf.Max(1, maximumHealth);
            onHealthChanged.Invoke(CurrentHealth);
        }

        private void OnValidate()
        {
            maximumHealth = Mathf.Max(1, maximumHealth);
        }
    }
}