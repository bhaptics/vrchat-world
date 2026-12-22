using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace bHaptics.VRChatWorld
{
    /// <summary>
    /// Links the world to a haptic app. Put one in the scene: the Player throws away the events
    /// of a world that hasn't linked.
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
        /// Safe to call again: the Player may not have been reading the log yet when the world
        /// loaded.
        /// </summary>
        public void Link()
        {
            // A space pasted along with a value would split the command the Player reads.
            string id = appId.Trim();
            string key = apiKey.Trim();
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(key))
            {
                Debug.LogWarning("[bHaptics] Link skipped: set the App ID and API key on " + gameObject.name + ".");
                return;
            }

            Bhaptics.Link(id, key);
        }

        public void Ping()
        {
            Bhaptics.Ping();
        }

        public void StopAll()
        {
            Bhaptics.StopAll();
        }

        public override void OnPlayerLeft(VRCPlayerApi player)
        {
            // A player who has already gone can arrive here invalid, and isLocal throws on it.
            if (Utilities.IsValid(player) && player.isLocal)
            {
                Bhaptics.Exit();
            }
        }
    }
}
