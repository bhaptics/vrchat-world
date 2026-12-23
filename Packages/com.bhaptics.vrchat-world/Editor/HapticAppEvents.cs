using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace bHaptics.VRChatWorld
{
    public enum HapticAppEventsStatus
    {
        Ok,
        AppNotFound,
        InvalidApiKey,
        Failed
    }

    public class HapticAppEventsResult
    {
        public HapticAppEventsStatus status;

        /// <summary>Empty unless the status is Ok.</summary>
        public string[] eventNames = new string[0];

        /// <summary>Error details when the status is Failed.</summary>
        public string detail = "";
    }

    /// <summary>
    /// Retrieves event names for a haptic app from the bHaptics server.
    /// </summary>
    public static class HapticAppEvents
    {
        private const string Url = "https://sdk-apis.bhaptics.com/api/v1/haptic-definitions/workspace/latest-mapping-meta";
        private const int TimeoutSeconds = 10;

        /// <summary>
        /// Fetch the haptic event names and pass the result to <paramref name="done"/>.
        /// <para>To limit server traffic, fetch the list only when the user requests it.</para>
        /// </summary>
        public static void Fetch(string appId, string apiKey, Action<HapticAppEventsResult> done)
        {
            Send(Url + "?workspace-id=" + Uri.EscapeDataString(appId) + "&api-key=" + Uri.EscapeDataString(apiKey) + "&last-version=-1", done);
        }

        // Never log or display the URL because it contains the API key.
        private static void Send(string url, Action<HapticAppEventsResult> done)
        {
            UnityWebRequest request = UnityWebRequest.Get(url);
            request.timeout = TimeoutSeconds;
            request.SendWebRequest().completed += _ =>
            {
                // Use the request error when no HTTP status code is available.
                HapticAppEventsResult result = request.responseCode == 0
                    ? Failed(request.error)
                    : Parse(request.responseCode, request.downloadHandler.text);
                request.Dispose();
                done(result);
            };
        }

        public static HapticAppEventsResult Parse(long httpStatus, string body)
        {
            Response response = null;
            try
            {
                response = JsonUtility.FromJson<Response>(body);
            }
            catch (ArgumentException)
            {
                // Fall back to the HTTP status if the response cannot be parsed.
            }

            if (response == null)
            {
                return Failed("HTTP " + httpStatus);
            }

            if (httpStatus == 200 && response.status)
            {
                var names = new List<string>();
                if (response.message != null)
                {
                    foreach (Event one in response.message)
                    {
                        if (!string.IsNullOrEmpty(one.key))
                        {
                            names.Add(one.key);
                        }
                    }
                }

                return new HapticAppEventsResult { status = HapticAppEventsStatus.Ok, eventNames = names.ToArray() };
            }

            // Check the message because a wrong path also returns 404 and a missing parameter returns 400.
            if (response.errorMessage == "No workspace")
            {
                return new HapticAppEventsResult { status = HapticAppEventsStatus.AppNotFound };
            }

            if (response.errorMessage == "Invalid API key")
            {
                return new HapticAppEventsResult { status = HapticAppEventsStatus.InvalidApiKey };
            }

            return Failed(string.IsNullOrEmpty(response.errorMessage) ? "HTTP " + httpStatus : "HTTP " + httpStatus + ", " + response.errorMessage);
        }

        private static HapticAppEventsResult Failed(string detail)
        {
            return new HapticAppEventsResult { status = HapticAppEventsStatus.Failed, detail = detail };
        }

        [Serializable]
        private class Response
        {
            public bool status;
            public Event[] message;
            public string errorMessage;
        }

        [Serializable]
        private class Event
        {
            public string key;
        }
    }
}
