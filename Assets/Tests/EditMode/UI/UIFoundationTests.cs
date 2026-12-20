using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Overworldly.UI;

namespace Overworldly.Tests.UI
{
    public sealed class UIFoundationTests
    {
        private GameObject buttonHost;
        private GameObject navigationHost;
        private GameObject modalHost;
        private GameObject hubScreen;
        private GameObject characterScreen;
        private GameObject dimmer;
        private GameObject firstModal;
        private GameObject secondModal;

        [TearDown]
        public void TearDown()
        {
            Destroy(buttonHost);
            Destroy(navigationHost);
            Destroy(modalHost);
            Destroy(hubScreen);
            Destroy(characterScreen);
            Destroy(dimmer);
            Destroy(firstModal);
            Destroy(secondModal);
        }

        [Test]
        public void GameButton_LoadingRestoresDisabledState()
        {
            GameButton gameButton = CreateGameButton();
            gameButton.SetState(GameButtonState.Disabled);

            gameButton.SetLoading(true);
            Assert.That(gameButton.State, Is.EqualTo(GameButtonState.Loading));
            Assert.That(gameButton.IsInteractable, Is.False);

            gameButton.SetLoading(false);
            Assert.That(gameButton.State, Is.EqualTo(GameButtonState.Disabled));
            Assert.That(gameButton.IsInteractable, Is.False);
        }

        [Test]
        public void GameButton_DisabledAndLoadingStatesRejectClicks()
        {
            GameButton gameButton = CreateGameButton();
            int clickCount = 0;
            gameButton.Clicked.AddListener(() => clickCount++);

            Button button = buttonHost.GetComponent<Button>();
            gameButton.SetState(GameButtonState.Disabled);
            button.onClick.Invoke();
            Assert.That(clickCount, Is.Zero);

            gameButton.SetState(GameButtonState.Normal);
            button.onClick.Invoke();
            Assert.That(clickCount, Is.EqualTo(1));

            gameButton.SetLoading(true);
            button.onClick.Invoke();
            Assert.That(clickCount, Is.EqualTo(1));
        }

        [Test]
        public void NavigationCoordinator_NavigatesAndReturnsWithoutDuplicatingCurrentScreen()
        {
            hubScreen = new GameObject("UI_Test_Hub");
            ScreenView hub = hubScreen.AddComponent<ScreenView>();
            characterScreen = new GameObject("UI_Test_Character");
            ScreenView character = characterScreen.AddComponent<ScreenView>();

            navigationHost = new GameObject("UI_Test_Navigation");
            navigationHost.SetActive(false);
            NavigationCoordinator navigation = navigationHost.AddComponent<NavigationCoordinator>();

            SerializedObject serialized = new SerializedObject(navigation);
            SerializedProperty screens = serialized.FindProperty("screens");
            screens.arraySize = 2;
            ConfigureScreen(screens.GetArrayElementAtIndex(0), "hub", hub);
            ConfigureScreen(screens.GetArrayElementAtIndex(1), "character", character);
            serialized.FindProperty("initialScreenId").stringValue = "hub";
            serialized.ApplyModifiedPropertiesWithoutUndo();

            InvokeLifecycle(navigation, "Awake");
            navigationHost.SetActive(true);

            Assert.That(navigation.CurrentScreenId, Is.EqualTo("hub"));
            Assert.That(hubScreen.activeSelf, Is.True);
            Assert.That(characterScreen.activeSelf, Is.False);

            Assert.That(navigation.NavigateTo("hub"), Is.True);
            Assert.That(navigation.HistoryCount, Is.Zero);
            Assert.That(navigation.NavigateTo("character"), Is.True);
            Assert.That(navigation.HistoryCount, Is.EqualTo(1));
            Assert.That(navigation.GoBack(), Is.True);
            Assert.That(navigation.CurrentScreenId, Is.EqualTo("hub"));
            Assert.That(navigation.HistoryCount, Is.Zero);
        }

        [Test]
        public void ModalCoordinator_ClosesInLastInFirstOutOrder()
        {
            modalHost = new GameObject("UI_Test_ModalCoordinator");
            dimmer = new GameObject("UI_Test_Dimmer");
            firstModal = new GameObject("UI_Test_FirstModal");
            secondModal = new GameObject("UI_Test_SecondModal");
            dimmer.SetActive(false);
            firstModal.SetActive(false);
            secondModal.SetActive(false);

            ModalCoordinator coordinator = modalHost.AddComponent<ModalCoordinator>();
            SerializedObject serialized = new SerializedObject(coordinator);
            serialized.FindProperty("dimmer").objectReferenceValue = dimmer;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            coordinator.Open(firstModal);
            coordinator.Open(secondModal);
            Assert.That(coordinator.HasOpenModal, Is.True);
            Assert.That(dimmer.activeSelf, Is.True);
            Assert.That(firstModal.activeSelf, Is.True);
            Assert.That(secondModal.activeSelf, Is.True);

            Assert.That(coordinator.CloseTop(), Is.True);
            Assert.That(secondModal.activeSelf, Is.False);
            Assert.That(firstModal.activeSelf, Is.True);
            Assert.That(dimmer.activeSelf, Is.True);

            Assert.That(coordinator.CloseTop(), Is.True);
            Assert.That(firstModal.activeSelf, Is.False);
            Assert.That(dimmer.activeSelf, Is.False);
            Assert.That(coordinator.HasOpenModal, Is.False);
        }

        private GameButton CreateGameButton()
        {
            buttonHost = new GameObject("UI_Test_Button",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            buttonHost.SetActive(false);
            GameButton gameButton = buttonHost.AddComponent<GameButton>();

            GameObject labelObject = new GameObject("Label",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonHost.transform, false);

            SerializedObject serialized = new SerializedObject(gameButton);
            serialized.FindProperty("button").objectReferenceValue = buttonHost.GetComponent<Button>();
            serialized.FindProperty("background").objectReferenceValue = buttonHost.GetComponent<Image>();
            serialized.FindProperty("label").objectReferenceValue = labelObject.GetComponent<TMP_Text>();
            serialized.ApplyModifiedPropertiesWithoutUndo();

            InvokeLifecycle(gameButton, "Awake");
            buttonHost.SetActive(true);
            return gameButton;
        }

        private static void InvokeLifecycle(MonoBehaviour component, string methodName)
        {
            MethodInfo method = component.GetType().GetMethod(
                methodName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(method, Is.Not.Null, component.GetType().Name + "." + methodName + " must exist.");
            method.Invoke(component, null);
        }

        private static void ConfigureScreen(SerializedProperty entry, string id, ScreenView view)
        {
            entry.FindPropertyRelative("id").stringValue = id;
            entry.FindPropertyRelative("view").objectReferenceValue = view;
        }

        private static void Destroy(GameObject value)
        {
            if (value != null)
                Object.DestroyImmediate(value);
        }
    }
}
