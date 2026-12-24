using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace bHaptics.VRChatWorld
{
    /// <summary>
    /// Links the active scene to a haptic app and lists its events.
    /// The window edits the App ID and API key on the scene's <see cref="HapticApp"/> component.
    /// </summary>
    public class DeveloperWindow : EditorWindow
    {
        private const string LayoutPath = "Packages/com.bhaptics.vrchat-world/Editor/DeveloperWindow.uxml";
        private const string PrefabPath = "Packages/com.bhaptics.vrchat-world/Prefabs/[bHaptics].prefab";
        private const string DeveloperPortalUrl = "https://developer.bhaptics.com";

        private HapticApp hapticApp;
        private VisualElement content;
        private TextField appIdField;
        private TextField apiKeyField;
        private Button linkButton;
        private Button refreshButton;
        private Label eventCount;
        private HelpBox eventStatus;
        private ListView eventList;

        // Keep the list across script recompilations to avoid another server request.
        [SerializeField] private List<string> eventNames = new List<string>();

        [MenuItem("bHaptics/World/Developer Window")]
        private static void Open()
        {
            GetWindow<DeveloperWindow>("bHaptics World");
        }

        private void CreateGUI()
        {
            AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(LayoutPath).CloneTree(rootVisualElement);

            content = rootVisualElement.Q("developerWindow");
            appIdField = content.Q<TextField>("appIdField");
            apiKeyField = content.Q<TextField>("apiKeyField");
            linkButton = content.Q<Button>("linkButton");
            refreshButton = content.Q<Button>("refreshButton");
            eventCount = content.Q<Label>("eventCount");
            eventStatus = content.Q<HelpBox>("eventStatus");
            eventList = content.Q<ListView>("eventList");

            appIdField.RegisterValueChangedCallback(_ => UpdateLinkButton());
            apiKeyField.RegisterValueChangedCallback(_ => UpdateLinkButton());
            linkButton.clicked += Link;
            refreshButton.clicked += FetchEvents;
            content.Q<Button>("selectButton").clicked += SelectHapticApp;
            content.Q<Button>("portalButton").clicked += () => Application.OpenURL(DeveloperPortalUrl);
            eventList.makeItem = () => new Label();
            eventList.bindItem = (item, index) => ((Label)item).text = eventNames[index];

            ShowEvents(eventNames);

            // Clear the restored reference so Refresh binds the new fields after recompilation.
            hapticApp = null;
            EditorApplication.hierarchyChanged += Refresh;
            EditorSceneManager.activeSceneChangedInEditMode += OnActiveSceneChanged;
            Refresh();
        }

        private void OnDisable()
        {
            EditorApplication.hierarchyChanged -= Refresh;
            EditorSceneManager.activeSceneChangedInEditMode -= OnActiveSceneChanged;
        }

        // Values entered for one scene must not be linked to another.
        private void OnActiveSceneChanged(Scene previous, Scene next)
        {
            // Unbind first: the previous scene may still be open, and clearing a bound field clears its component.
            content.Unbind();
            hapticApp = null;
            appIdField.value = "";
            apiKeyField.value = "";
            Refresh();
        }

        // Hierarchy edits and Undo can replace or remove the component while the window is open.
        private void Refresh()
        {
            HapticApp found = FindHapticApp();
            if (found == null)
            {
                // Unbinding preserves the entered values for the next Link.
                content.Unbind();
            }
            else if (found != hapticApp)
            {
                content.Bind(new SerializedObject(found));
            }

            hapticApp = found;
            content.EnableInClassList("linked", found != null);
            UpdateLinkButton();
        }

        // Other open scenes may be linked to their own haptic app.
        private static HapticApp FindHapticApp()
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                var found = root.GetComponentInChildren<HapticApp>(true);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private void UpdateLinkButton()
        {
            linkButton.SetEnabled(appIdField.value.Trim() != "" && apiKeyField.value.Trim() != "");
        }

        private void Link()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            Undo.RegisterCreatedObjectUndo(instance, "Link Haptic App");

            // Pasted whitespace can split the Link command into extra arguments.
            var app = new SerializedObject(instance.GetComponent<HapticApp>());
            app.FindProperty("appId").stringValue = appIdField.value.Trim();
            app.FindProperty("apiKey").stringValue = apiKeyField.value.Trim();
            app.ApplyModifiedProperties();

            // Bind immediately because Unity defers hierarchyChanged until the next editor update.
            Refresh();
            FetchEvents();
        }

        private void FetchEvents()
        {
            string appId = appIdField.value.Trim();
            string apiKey = apiKeyField.value.Trim();
            if (appId == "" || apiKey == "")
            {
                ShowStatus(HelpBoxMessageType.Error, "Enter the App ID and API key of your haptic app.");
                return;
            }

            refreshButton.SetEnabled(false);
            HapticAppEvents.Fetch(appId, apiKey, ShowResult);
        }

        private void ShowResult(HapticAppEventsResult result)
        {
            refreshButton.SetEnabled(true);
            switch (result.status)
            {
                case HapticAppEventsStatus.Ok:
                    eventStatus.AddToClassList("hidden");
                    ShowEvents(new List<string>(result.eventNames));
                    break;
                case HapticAppEventsStatus.AppNotFound:
                    ShowStatus(HelpBoxMessageType.Error, "No haptic app has this App ID. Check it in the Developer Portal.");
                    break;
                case HapticAppEventsStatus.InvalidApiKey:
                    ShowStatus(HelpBoxMessageType.Error, "The API key isn't the one of this haptic app. Check it in the Developer Portal.");
                    break;
                default:
                    ShowStatus(HelpBoxMessageType.Warning, "Couldn't get the events from the bHaptics server (" + result.detail + "). The scene stays linked: refresh again later.");
                    break;
            }
        }

        private void ShowStatus(HelpBoxMessageType type, string text)
        {
            eventStatus.messageType = type;
            eventStatus.text = text;
            eventStatus.RemoveFromClassList("hidden");
        }

        private void ShowEvents(List<string> names)
        {
            names.Sort(string.CompareOrdinal);
            eventNames = names;
            eventList.itemsSource = eventNames;
            eventList.Rebuild();
            eventCount.text = names.Count == 0 ? "No events" : names.Count == 1 ? "1 event" : names.Count + " events";
        }

        private void SelectHapticApp()
        {
            Selection.activeGameObject = hapticApp.gameObject;
            EditorGUIUtility.PingObject(hapticApp);
        }
    }
}
