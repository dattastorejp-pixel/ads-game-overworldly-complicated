using NUnit.Framework;
using Overworldly.Gameplay.BridgeRun;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Overworldly.Tests.EditMode
{
    public sealed class BridgeRunTouchSteeringTests
    {
        private GameObject sessionHost;
        private GameObject motorHost;
        private GameObject touchHost;
        private GameObject eventSystemHost;
        private BridgeRunSession session;
        private BridgeRunnerMotor motor;
        private BridgeRunTouchSteering touchSteering;
        private EventSystem eventSystem;

        [SetUp]
        public void SetUp()
        {
            sessionHost = new GameObject("BridgeRunTouchSteeringTests_Session");
            session = sessionHost.AddComponent<BridgeRunSession>();

            motorHost = new GameObject("BridgeRunTouchSteeringTests_Motor");
            motorHost.AddComponent<CharacterController>();
            motor = motorHost.AddComponent<BridgeRunnerMotor>();

            eventSystemHost = new GameObject("BridgeRunTouchSteeringTests_EventSystem");
            eventSystem = eventSystemHost.AddComponent<EventSystem>();

            touchHost = new GameObject("BridgeRunTouchSteeringTests_TouchZone");
            touchHost.SetActive(false);
            touchSteering = touchHost.AddComponent<BridgeRunTouchSteering>();

            SerializedObject serialized = new SerializedObject(touchSteering);
            serialized.FindProperty("session").objectReferenceValue = session;
            serialized.FindProperty("motor").objectReferenceValue = motor;
            serialized.FindProperty("steeringSensitivity").floatValue = 6f;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            touchHost.SetActive(true);
        }

        [TearDown]
        public void TearDown()
        {
            if (touchHost != null) Object.DestroyImmediate(touchHost);
            if (eventSystemHost != null) Object.DestroyImmediate(eventSystemHost);
            if (motorHost != null) Object.DestroyImmediate(motorHost);
            if (sessionHost != null) Object.DestroyImmediate(sessionHost);
        }

        [Test]
        public void FirstPointerContactStartsRunAndDragSteersHero()
        {
            PointerEventData pointer = CreatePointer(7, 100f);
            touchSteering.OnPointerDown(pointer);

            Assert.That(session.Phase, Is.EqualTo(RunPhase.Running));

            pointer.position = new Vector2(200f, 100f);
            touchSteering.OnDrag(pointer);

            Assert.That(motor.Steering, Is.GreaterThan(0f));
            Assert.That(motor.Steering, Is.LessThanOrEqualTo(1f));
        }

        [Test]
        public void PointerReleaseAndPauseBothClearSteering()
        {
            PointerEventData pointer = CreatePointer(9, 100f);
            touchSteering.OnPointerDown(pointer);
            pointer.position = new Vector2(200f, 100f);
            touchSteering.OnDrag(pointer);
            Assert.That(motor.Steering, Is.GreaterThan(0f));

            touchSteering.OnPointerUp(pointer);
            Assert.That(motor.Steering, Is.Zero);

            pointer = CreatePointer(10, 100f);
            touchSteering.OnPointerDown(pointer);
            pointer.position = new Vector2(200f, 100f);
            touchSteering.OnDrag(pointer);
            Assert.That(motor.Steering, Is.GreaterThan(0f));

            Assert.That(session.Pause(), Is.True);
            Assert.That(motor.Steering, Is.Zero);
        }

        private PointerEventData CreatePointer(int pointerId, float x)
        {
            return new PointerEventData(eventSystem)
            {
                pointerId = pointerId,
                position = new Vector2(x, 100f)
            };
        }
    }
}
