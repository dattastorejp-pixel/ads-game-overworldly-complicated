using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Applies one designer-authored gate when the lead hero crosses its trigger volume.</summary>
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public sealed class GateTrigger : MonoBehaviour
    {
        [SerializeField] private GateDefinition gate;
        [SerializeField] private BridgeRunSession session;
        [SerializeField] private bool disableAfterUse = true;

        private bool consumed;

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;

            Rigidbody body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        private void OnValidate()
        {
            Collider trigger = GetComponent<Collider>();
            if (trigger != null)
                trigger.isTrigger = true;

            Rigidbody body = GetComponent<Rigidbody>();
            if (body != null)
            {
                body.isKinematic = true;
                body.useGravity = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (consumed || gate == null || session == null)
                return;

            if (other.GetComponentInParent<BridgeRunnerMotor>() == null)
                return;

            if (!session.ApplyGate(gate))
                return;

            consumed = true;
            if (disableAfterUse)
                gameObject.SetActive(false);
        }
    }
}