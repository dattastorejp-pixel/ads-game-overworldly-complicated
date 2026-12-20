using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    /// <summary>
    /// Minimal prototype motor: forward auto-run plus externally supplied horizontal steering.
    /// Uses CharacterController.Move so gate triggers and bridge collisions are physics-aware.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class BridgeRunnerMotor : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float forwardSpeed = 6f;
        [SerializeField, Min(0f)] private float laneHalfWidth = 3f;
        [SerializeField, Min(0f)] private float lateralSpeed = 8f;
        [SerializeField] private bool moveOnStart;

        private CharacterController characterController;
        private float steering;
        private bool isRunning;
        private bool forwardBlocked;
        private Vector3 initialPosition;
        private Quaternion initialRotation;

        public float ForwardSpeed => forwardSpeed;
        public float Steering => steering;
        public bool IsForwardBlocked => forwardBlocked;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            initialPosition = transform.position;
            initialRotation = transform.rotation;
            isRunning = moveOnStart;
        }

        private void Update()
        {
            if (!isRunning || characterController == null)
                return;

            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
                return;

            Vector3 position = transform.position;
            float nextX = Mathf.Clamp(
                position.x + steering * lateralSpeed * deltaTime,
                -laneHalfWidth,
                laneHalfWidth);

            Vector3 motion = Vector3.forward * (forwardBlocked ? 0f : forwardSpeed);
            motion.x = (nextX - position.x) / deltaTime;
            characterController.Move(motion * deltaTime);
        }

        /// <summary>Restores the exact authored start transform before a replay attempt.</summary>
        public void ResetForRun()
        {
            steering = 0f;
            forwardBlocked = false;
            isRunning = false;
            if (characterController != null)
                characterController.enabled = false;

            transform.SetPositionAndRotation(initialPosition, initialRotation);

            if (characterController != null)
                characterController.enabled = true;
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

        /// <summary>Stops forward progress while preserving lateral steering, for boss-gated finish lines.</summary>
        public void SetForwardBlocked(bool value)
        {
            forwardBlocked = value;
        }

        private void OnValidate()
        {
            forwardSpeed = Mathf.Max(0f, forwardSpeed);
            laneHalfWidth = Mathf.Max(0f, laneHalfWidth);
            lateralSpeed = Mathf.Max(0f, lateralSpeed);
        }
    }
}