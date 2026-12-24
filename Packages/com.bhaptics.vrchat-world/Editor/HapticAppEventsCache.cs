using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace bHaptics.VRChatWorld
{
    /// <summary>
    /// Keeps the last event names fetched for each haptic app, so they can be listed without another server request.
    /// </summary>
    // Library stays out of version control and worlds. If it is deleted, Refresh fetches the names again.
    [FilePath("Library/com.bhaptics.vrchat-world/HapticAppEvents.asset", FilePathAttribute.Location.ProjectFolder)]
    internal class HapticAppEventsCache : ScriptableSingleton<HapticAppEventsCache>
    {
        // Never store the API key here: the App ID is enough to find the events.
        [SerializeField] private List<App> apps = new List<App>();

        /// <summary>Returns the event names in alphabetical order, or null if they were never fetched.</summary>
        public List<string> Find(string appId)
        {
            return apps.Find(app => app.appId == appId)?.eventNames;
        }

        public void Store(string appId, string[] eventNames)
        {
            var names = new List<string>(eventNames);
            names.Sort(string.CompareOrdinal);

            apps.RemoveAll(app => app.appId == appId);
            apps.Add(new App { appId = appId, eventNames = names });
            Save(true);
        }

        [Serializable]
        private class App
        {
            public string appId;
            public List<string> eventNames;
        }
    }
}
