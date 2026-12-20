using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>
    /// Minimal prototype motor: forward auto-run plus externally supplied horizontal steering.
    /// Input, animation, combat, and camera presentation remain separate components.
    /// </summary>
    public sealed class BridgeRunnerMotor : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float forwardSpeed = 6f;
        [SerializeField, Min(0f)] private float laneHalfWidth = 3f;
        [SerializeField, Min(0f)] private float lateralSpeed = 8f;
        [SerializeField] private bool moveOnStart = false;

        private float steering;
        private bool isRunning;

        public float ForwardSpeed => forwardSpeed;
        public float Steering => steering;

        private void Start()
        {
            isRunning = moveOnStart;
        }

        private void Update()
        {
            if (!isRunning)
                return;

            Vector3 position = transform.position;
            position += Vector3.forward * (forwardSpeed * Time.deltaTime);
            position += Vector3.right * (steering * lateralSpeed * Time.deltaTime);
            position.x = Mathf.Clamp(position.x, -laneHalfWidth, laneHalfWidth);
            transform.position = position;
        }

        public void SetSteering(float value)
        {
            steering = Mathf.Clamp(value, -1f, 1f);
        }

        public void SetRunning(bool value)
        {
            isRunning = value;
            if (!value)
                steering = 0f;
        }

        private void OnValidate()
        {
            forwardSpeed = Mathf.Max(0f, forwardSpeed);
            laneHalfWidth = Mathf.Max(0f, laneHalfWidth);
            lateralSpeed = Mathf.Max(0f, lateralSpeed);
        }
    }
}