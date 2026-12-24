using System.Globalization;
using UnityEngine;

namespace bHaptics.VRChatWorld
{
    /// <summary>
    /// Utility class for playing haptic events on the local player's bHaptics devices.
    /// </summary>
    public static class Bhaptics
    {
        // Reserved prefix for bHaptics Player commands.
        private const string Prefix = "[bLog] ";

        /// <summary>
        /// Link this world to a haptic app before playing haptic events.
        /// </summary>
        /// <param name="appId">App ID from the bHaptics Developer Portal.</param>
        /// <param name="apiKey">API key for the same haptic app.</param>
        public static void Link(string appId, string apiKey)
        {
            Log("Link " + appId + " " + apiKey);
        }

        /// <summary>
        /// Ask the bHaptics Player to ping all connected devices.
        /// </summary>
        public static void Ping()
        {
            Log("Ping");
        }

        /// <summary>
        /// Play a haptic event.
        /// </summary>
        /// <param name="eventName">Name of the haptic event to play.</param>
        public static void Play(string eventName)
        {
            Log("Play " + eventName);
        }

        /// <summary>
        /// Play a haptic event with custom intensity, duration, and position.
        /// <para>Use <see cref="GetParams(Vector3, Quaternion, Vector3, out float, out float)"/> to get
        /// <paramref name="angleX"/> and <paramref name="offsetY"/> from a hit position.</para>
        /// </summary>
        /// <param name="eventName">Name of the haptic event to play.</param>
        /// <param name="intensity">Haptic intensity multiplier.</param>
        /// <param name="duration">Haptic duration multiplier.</param>
        /// <param name="angleX">Rotate the haptic effect counterclockwise (viewed from above). The valid range is [0, 360] degrees.</param>
        /// <param name="offsetY">Move the haptic effect up (+) or down (-). The valid range is [-0.5, 0.5].</param>
        public static void PlayParam(string eventName, float intensity, float duration, float angleX, float offsetY)
        {
            Log("PlayParam " + eventName + " " + Format(intensity) + " " + Format(duration) + " " + Format(angleX) +
                 " " + Format(offsetY));
        }

        /// <summary>
        /// Play a haptic event repeatedly at the specified interval.
        /// <para>Call <see cref="Stop"/> with the same event name to end the loop early.</para>
        /// </summary>
        /// <param name="eventName">Name of the haptic event to play.</param>
        /// <param name="intensity">Haptic intensity multiplier.</param>
        /// <param name="duration">Haptic duration multiplier.</param>
        /// <param name="angleX">Rotate the haptic effect counterclockwise (viewed from above). The valid range is [0, 360] degrees.</param>
        /// <param name="offsetY">Move the haptic effect up (+) or down (-). The valid range is [-0.5, 0.5].</param>
        /// <param name="interval">Time between loops in milliseconds.</param>
        /// <param name="maxCount">Maximum number of loops.</param>
        public static void PlayLoop(string eventName, float intensity, float duration, float angleX, float offsetY,
            int interval, int maxCount)
        {
            Log("PlayLoop " + eventName + " " + Format(intensity) + " " + Format(duration) + " " + Format(angleX) +
                 " " + Format(offsetY) + " " + interval + " " + maxCount);
        }

        /// <summary>
        /// Stop a haptic event by name.
        /// </summary>
        /// <param name="eventName">Name of the haptic event to stop.</param>
        public static void Stop(string eventName)
        {
            Log("Stop " + eventName);
        }

        /// <summary>
        /// Stop all active haptic events.
        /// </summary>
        public static void StopAll()
        {
            Log("StopAll");
        }

        /// <summary>
        /// Notify the bHaptics Player when the local player leaves the world.
        /// </summary>
        public static void Exit()
        {
            Log("Exit");
        }

        /// <summary>
        /// Get the rotation and vertical offset for <see cref="PlayParam"/> from a hit position.
        /// </summary>
        /// <param name="targetPosition">World position of the target. For players, the chest position is recommended.</param>
        /// <param name="targetRotation">World rotation of the target.</param>
        /// <param name="globalHitPosition">World position of the hit.</param>
        /// <param name="angle">Rotation in degrees for <c>angleX</c>. Range will be [0, 360].</param>
        /// <param name="offset">Vertical offset in meters for <c>offsetY</c>. Range will be [-0.5, 0.5].</param>
        public static void GetParams(Vector3 targetPosition, Quaternion targetRotation, Vector3 globalHitPosition,
            out float angle, out float offset)
        {
            Vector3 hitPosition = globalHitPosition - targetPosition;
            Vector3 up = targetRotation * Vector3.up;

            Vector3 from = targetRotation * Vector3.forward;
            Vector3 to = Vector3.ProjectOnPlane(hitPosition, up);
            angle = Vector3.SignedAngle(from, to, -up);
            if (angle < 0f)
            {
                angle += 360f;
            }

            offset = Mathf.Clamp(Vector3.Dot(hitPosition, up), -0.5f, 0.5f);
        }

        // Player commands use a decimal point and no scientific notation regardless of locale.
        private static string Format(float value)
        {
            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }

        private static void Log(string command)
        {
            Debug.Log(Prefix + command);
        }
    }
}
