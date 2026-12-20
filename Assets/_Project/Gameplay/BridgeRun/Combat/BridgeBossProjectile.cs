using UnityEngine;

namespace Overworldly.Gameplay.BridgeRun
{
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public sealed class BridgeBossProjectile : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float maxLifetime = 6f;

        private Rigidbody body;
        private BridgeRunSession session;
        private Vector3 direction;
        private float speed;
        private int damage;
        private float age;
        private bool launched;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            GetComponent<Collider>().isTrigger = true;
        }

        public void Launch(Vector3 travelDirection, float travelSpeed, int damageAmount, BridgeRunSession runSession)
        {
            session = runSession;
            if (session != null)
            {
                session.PhaseChanged.AddListener(HandlePhaseChanged);
                if (session.Phase != RunPhase.Running)
                {
                    Destroy(gameObject);
                    return;
                }
            }

            direction = travelDirection.sqrMagnitude > 0.001f
                ? travelDirection.normalized
                : transform.forward;
            speed = Mathf.Max(0f, travelSpeed);
            damage = Mathf.Max(1, damageAmount);
            age = 0f;
            launched = true;
        }

        private void FixedUpdate()
        {
            if (!launched || body == null ||
                (session != null && session.Phase != RunPhase.Running))
                return;

            body.MovePosition(body.position + direction * (speed * Time.fixedDeltaTime));
            age += Time.fixedDeltaTime;
            if (age >= maxLifetime)
            {
                launched = false;
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!launched || session == null || session.Phase != RunPhase.Running)
                return;

            BridgeHeroHealth hero = other.GetComponentInParent<BridgeHeroHealth>();
            if (hero == null)
                return;

            launched = false;
            hero.TakeDamage(damage);
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (session != null)
                session.PhaseChanged.RemoveListener(HandlePhaseChanged);
        }

        private void HandlePhaseChanged(RunPhase phase)
        {
            if (phase == RunPhase.Ready || phase == RunPhase.Won || phase == RunPhase.Lost)
            {
                launched = false;
                Destroy(gameObject);
            }
        }

        private void OnValidate()
        {
            maxLifetime = Mathf.Max(0.1f, maxLifetime);
        }
    }
}