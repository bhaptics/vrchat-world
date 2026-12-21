using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace bHaptics.VRChatWorld
{
    /// <summary>
    /// Links the open scene to a haptic app. The App ID and API key are kept on the scene's Haptic
    /// App component, the only place Udon reads them from, so the window edits that component.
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

            appIdField.RegisterValueChangedCallback(_ => UpdateLinkButton());
            apiKeyField.RegisterValueChangedCallback(_ => UpdateLinkButton());
            linkButton.clicked += Link;
            content.Q<Button>("selectButton").clicked += SelectHapticApp;
            content.Q<Button>("portalButton").clicked += () => Application.OpenURL(DeveloperPortalUrl);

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
        }

        private void SelectHapticApp()
        {
            Selection.activeGameObject = hapticApp.gameObject;
            EditorGUIUtility.PingObject(hapticApp);
        }
    }
}
