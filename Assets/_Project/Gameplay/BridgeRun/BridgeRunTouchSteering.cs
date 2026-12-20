using UnityEngine;
using UnityEngine.EventSystems;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>
    /// Pointer/touch steering adapter for a dedicated transparent gameplay zone.
    /// First contact starts a Ready run; horizontal drag steers the lead hero.
    /// </summary>
    public sealed class BridgeRunTouchSteering : MonoBehaviour,
        IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private BridgeRunnerMotor motor;
        [SerializeField, Min(0.1f)] private float steeringSensitivity = 4f;

        private int activePointerId = int.MinValue;
        private float pointerStartX;

        private void Start()
        {
            if (session != null)
                session.PhaseChanged.AddListener(HandlePhaseChanged);
        }

        private void OnDestroy()
        {
            if (session != null)
                session.PhaseChanged.RemoveListener(HandlePhaseChanged);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (session == null || motor == null || activePointerId != int.MinValue)
                return;

            if (session.Phase == RunPhase.Ready && !session.StartRun())
                return;

            if (session.Phase != RunPhase.Running)
                return;

            activePointerId = eventData.pointerId;
            pointerStartX = eventData.position.x;
            UpdateSteering(eventData.position.x);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId)
                return;

            UpdateSteering(eventData.position.x);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ReleasePointer(eventData.pointerId);
        }

        private void OnDisable()
        {
            if (motor != null)
                motor.SetSteering(0f);

            activePointerId = int.MinValue;
        }

        private void HandlePhaseChanged(RunPhase phase)
        {
            if (phase != RunPhase.Running && activePointerId != int.MinValue)
                ReleasePointer(activePointerId);
        }

        private void UpdateSteering(float pointerX)
        {
            float width = Mathf.Max(1f, Screen.width);
            float normalizedDelta = (pointerX - pointerStartX) / width;
            motor.SetSteering(Mathf.Clamp(normalizedDelta * steeringSensitivity, -1f, 1f));
        }

        private void ReleasePointer(int pointerId)
        {
            if (pointerId != activePointerId)
                return;

            activePointerId = int.MinValue;
            if (motor != null)
                motor.SetSteering(0f);
        }
    }
}