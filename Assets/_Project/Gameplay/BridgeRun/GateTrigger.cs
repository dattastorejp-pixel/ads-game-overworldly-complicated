using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>Applies one designer-authored gate when the lead hero crosses its trigger volume.</summary>
    [RequireComponent(typeof(Collider))]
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