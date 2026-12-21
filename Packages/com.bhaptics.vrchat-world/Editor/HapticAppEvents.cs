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

        /// <summary>What went wrong, when the status is Failed.</summary>
        public string detail = "";
    }

    /// <summary>
    /// Asks the bHaptics server for the events of a haptic app.
    /// </summary>
    public static class HapticAppEvents
    {
        private const string Url = "https://sdk-apis.bhaptics.com/api/v1/haptic-definitions/workspace/latest-mapping-meta";
        private const int TimeoutSeconds = 10;

        /// <summary>
        /// One request to the server. Call it when the user asks for it, never on a timer or when a
        /// window opens: every creator's editor would repeat it.
        /// </summary>
        public static void Fetch(string appId, string apiKey, Action<HapticAppEventsResult> done)
        {
            Send(Url + "?workspace-id=" + Uri.EscapeDataString(appId) + "&api-key=" + Uri.EscapeDataString(apiKey) + "&last-version=-1", done);
        }

        // The URL holds the API key: it must not reach a log or a message.
        private static void Send(string url, Action<HapticAppEventsResult> done)
        {
            UnityWebRequest request = UnityWebRequest.Get(url);
            request.timeout = TimeoutSeconds;
            request.SendWebRequest().completed += _ =>
            {
                // No status code: the server was never reached.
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
                // Not JSON: an error page from something in front of the server.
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

            // Told apart by the message: the server also answers 404 to a wrong path and 400 to a
            // missing parameter.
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

        // The fields of the server's answer that are read; it holds more.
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
