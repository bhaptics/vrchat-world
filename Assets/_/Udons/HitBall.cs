using bHaptics.VRChatWorld;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

/// <summary>
/// Plays a hit on the side of the body this object touched. Needs a collider with Is Trigger on.
/// </summary>
public class HitBall : UdonSharpBehaviour
{
    public override void OnPlayerTriggerEnter(VRCPlayerApi player)
    {
        // This runs for every player who touches the object, but haptics play on the local one.
        if (!player.isLocal)
        {
            return;
        }

        // GetPosition is at the feet, and GetParams keeps the height within 0.5 m of the position
        // it is given: raise it to the chest, about three quarters of the way up to the eyes.
        Vector3 chest = player.GetPosition();
        Vector3 eyes = player.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).position;
        chest.y = Mathf.Lerp(chest.y, eyes.y, 0.75f);

        Bhaptics.GetParams(chest, player.GetRotation(), transform.position, out float angle, out float offset);
        Bhaptics.PlayParam("bullet_hit", 1, 1, angle, offset);
    }
}
