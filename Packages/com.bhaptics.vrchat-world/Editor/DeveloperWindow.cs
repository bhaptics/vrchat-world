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

            appIdField.RegisterValueChangedCallback(_ => OnAppChanged());
            apiKeyField.RegisterValueChangedCallback(_ => OnAppChanged());
            linkButton.clicked += Link;
            refreshButton.clicked += FetchEvents;
            content.Q<Button>("selectButton").clicked += SelectHapticApp;
            content.Q<Button>("portalButton").clicked += () => Application.OpenURL(DeveloperPortalUrl);
            eventList.makeItem = () => new Label();
            eventList.bindItem = (item, index) => ((Label)item).text = (string)eventList.itemsSource[index];

            ShowEvents();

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

        // The values change by typing, by Undo, or when the fields are bound to another component.
        private void OnAppChanged()
        {
            UpdateLinkButton();

            // The error and the pending request belong to the previous values.
            eventStatus.AddToClassList("hidden");
            refreshButton.SetEnabled(true);
            ShowEvents();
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
            eventCount.text = "Getting the events...";
            HapticAppEvents.Fetch(appId, apiKey, result =>
            {
                if (result.status == HapticAppEventsStatus.Ok)
                {
                    HapticAppEventsCache.instance.Store(appId, result.eventNames);
                }

                // The window may show another app by the time the server answers.
                if (appIdField.value.Trim() == appId && apiKeyField.value.Trim() == apiKey)
                {
                    ShowResult(result);
                }
            });
        }

        private void ShowResult(HapticAppEventsResult result)
        {
            refreshButton.SetEnabled(true);
            ShowEvents();
            switch (result.status)
            {
                case HapticAppEventsStatus.Ok:
                    eventStatus.AddToClassList("hidden");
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

        private void ShowEvents()
        {
            List<string> names = HapticAppEventsCache.instance.Find(appIdField.value.Trim());
            eventList.EnableInClassList("hidden", names == null);
            eventList.itemsSource = names;
            eventList.Rebuild();

            if (names == null)
            {
                eventCount.text = "Press Refresh to list the events";
            }
            else
            {
                eventCount.text = names.Count == 0 ? "No events" : names.Count == 1 ? "1 event" : names.Count + " events";
            }
        }

        private void SelectHapticApp()
        {
            Selection.activeGameObject = hapticApp.gameObject;
            EditorGUIUtility.PingObject(hapticApp);
        }
    }
}
