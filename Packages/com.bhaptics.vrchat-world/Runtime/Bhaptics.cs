using System.Globalization;
using UnityEngine;

namespace bHaptics.VRChatWorld
{
    /// <summary>
    /// Sends commands to the bHaptics Player. Udon can't reach the Player directly, so each command
    /// is a line in VRChat's log, which the Player reads.
    /// </summary>
    public static class Bhaptics
    {
        // The Player takes every line with this prefix as a command: never use it for other logs.
        private const string Prefix = "[bLog] ";

        /// <summary>Connects the world to a haptic app. Call it before playing events.</summary>
        public static void Link(string appId, string apiKey)
        {
            Send("Link " + appId + " " + apiKey);
        }

        public static void Ping()
        {
            Send("Ping");
        }

        public static void Play(string eventName)
        {
            Send("Play " + eventName);
        }

        public static void PlayParam(string eventName, float intensity, float duration, float angleX, float offsetY)
        {
            Send("PlayParam " + eventName + " " + Format(intensity) + " " + Format(duration) + " " + Format(angleX) + " " + Format(offsetY));
        }

        public static void PlayLoop(string eventName, float intensity, float duration, float angleX, float offsetY, int interval, int maxCount)
        {
            Send("PlayLoop " + eventName + " " + Format(intensity) + " " + Format(duration) + " " + Format(angleX) + " " + Format(offsetY) + " " + interval + " " + maxCount);
        }

        public static void Stop(string eventName)
        {
            Send("Stop " + eventName);
        }

        public static void StopAll()
        {
            Send("StopAll");
        }

        public static void SetAudioToHaptic(AudioToHapticMode mode)
        {
            switch (mode)
            {
                case AudioToHapticMode.Enter:
                    Send("Mode AtH enter");
                    break;
                case AudioToHapticMode.Keep:
                    Send("Mode AtH keep");
                    break;
                case AudioToHapticMode.Exit:
                    Send("Mode AtH exit");
                    break;
            }
        }

        /// <summary>Tells the Player the local player left the world.</summary>
        public static void Exit()
        {
            Send("Exit");
        }

        /// <summary>
        /// Turns a hit position into PlayParam's angleX (0..360 degrees around the player, 0 in
        /// front) and offsetY (-0.5..0.5 metres along the player's up).
        /// </summary>
        public static void GetParams(Vector3 playerPosition, Quaternion playerRotation, Vector3 globalHitPosition, out float angle, out float offset)
        {
            Vector3 hitPosition = globalHitPosition - playerPosition;
            Vector3 up = playerRotation * Vector3.up;

            Vector3 from = playerRotation * Vector3.forward;
            Vector3 to = Vector3.ProjectOnPlane(hitPosition, up);
            angle = Vector3.SignedAngle(from, to, -up);
            if (angle < 0f)
            {
                angle += 360f;
            }

            offset = Mathf.Clamp(Vector3.Dot(hitPosition, up), -0.5f, 0.5f);
        }

        public static void GetParams(Transform playerTransform, Vector3 globalHitPosition, out float angle, out float offset)
        {
            GetParams(playerTransform.position, playerTransform.rotation, globalHitPosition, out angle, out offset);
        }

        // Always a decimal point: left to the player's culture, a German or French PC writes 0,5.
        // Never an exponent: without a format, 0.0000012 is written 1.2E-06. Here it becomes 0.
        private static string Format(float value)
        {
            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }

        private static void Send(string command)
        {
            Debug.Log(Prefix + command);
        }
    }
}
