using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace bHaptics.VRChatWorld
{
    /// <summary>
    /// Component for linking a VRChat world to a haptic app.
    /// <para>Call <see cref="Link"/> before playing haptic events if Link On Start is disabled.</para>
    /// </summary>
    [AddComponentMenu("bHaptics/Haptic App")]
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class HapticApp : UdonSharpBehaviour
    {
        [Tooltip("The App ID of your haptic app, from the bHaptics Developer Portal.")]
        [SerializeField] private string appId = "";
        [Tooltip("The API key of your haptic app. It is uploaded with the world and written to each visitor's VRChat log.")]
        [SerializeField] private string apiKey = "";
        [Tooltip("Links when the world loads. Turn it off to link later, from a button for example, by calling Link.")]
        [SerializeField] private bool linkOnStart = true;

        private void Start()
        {
            if (linkOnStart)
            {
                Link();
            }
        }

        /// <summary>
        /// Link this world to the haptic app using the App ID and API key set on this component.
        /// </summary>
        public void Link()
        {
            // Pasted whitespace can split the Link command into extra arguments.
            string id = appId.Trim();
            string key = apiKey.Trim();
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(key))
            {
                Debug.LogWarning("[bHaptics] Link skipped: set the App ID and API key on " + gameObject.name + ".");
                return;
            }

            Bhaptics.Link(id, key);
        }

        /// <summary>
        /// Call <see cref="Bhaptics.Ping"/> from a UI button or via SendCustomEvent.
        /// </summary>
        public void Ping()
        {
            Bhaptics.Ping();
        }

        /// <summary>
        /// Call <see cref="Bhaptics.StopAll"/> from a UI button or via SendCustomEvent.
        /// </summary>
        public void StopAll()
        {
            Bhaptics.StopAll();
        }

        public override void OnPlayerLeft(VRCPlayerApi player)
        {
            // The player reference may already be invalid when this callback runs.
            if (Utilities.IsValid(player) && player.isLocal)
            {
                Bhaptics.Exit();
            }
        }
    }
}
