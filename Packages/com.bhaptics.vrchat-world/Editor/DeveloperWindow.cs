using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace bHaptics.VRChatWorld
{
    /// <summary>
    /// Links the open scene to a haptic app and lists its events. The App ID and API key are kept
    /// on the scene's Haptic App component, the only place Udon reads them from, so the window
    /// edits that component.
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

        // Serialized with the window: the list outlives a script compilation without asking the server again.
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

            // What the last refresh found, not the server: this runs again after every script compilation.
            ShowEvents(eventNames);

            // Unity keeps the field across a script compilation, but these new fields are bound to nothing.
            hapticApp = null;
            EditorApplication.hierarchyChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            EditorApplication.hierarchyChanged -= Refresh;
        }

        // Looked up again on every hierarchy change: the component can be added, deleted or undone
        // behind the window's back.
        private void Refresh()
        {
            HapticApp found = FindObjectOfType<HapticApp>(true);
            if (found == null)
            {
                // The fields keep their text, and hold what Link will write.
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

        private void UpdateLinkButton()
        {
            linkButton.SetEnabled(appIdField.value.Trim() != "" && apiKeyField.value.Trim() != "");
        }

        private void Link()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            Undo.RegisterCreatedObjectUndo(instance, "Link Haptic App");

            // Trimmed: a space pasted along with a value would split the command the Player reads.
            var app = new SerializedObject(instance.GetComponent<HapticApp>());
            app.FindProperty("appId").stringValue = appIdField.value.Trim();
            app.FindProperty("apiKey").stringValue = apiKeyField.value.Trim();
            app.ApplyModifiedProperties();

            // Not left to hierarchyChanged, which Unity holds back while the editor is in the background.
            Refresh();
            FetchEvents();
        }

        // Asked for by Link and Refresh only, to spare the server.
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
