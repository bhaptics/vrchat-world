
using bHaptics.VRChatWorld;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class TestCube : UdonSharpBehaviour
{
    public override void Interact()
    {
        Bhaptics.Play("game_start");
    }
}
