
using bHaptics.VRChatWorld;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class TestCube : UdonSharpBehaviour
{
    public override void Interact()
    {
        // Bhaptics.Play("game_start");
        Bhaptics.PlayParam("bullet_hit", 1, 1, 10, 0.1f);
    }
}
