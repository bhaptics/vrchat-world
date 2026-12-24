# bHaptics World

Plays the haptic events of your bHaptics haptic app from a VRChat world. Your Udon scripts send
commands, and the bHaptics Player of each visitor plays them on that visitor's devices.

## Requirements

- Unity 2022.3 and VRChat SDK - Worlds 3.10.0 or later
- A haptic app with its events, made in the bHaptics Developer Portal: you need its App ID and
  API key
- For visitors: the bHaptics Player, running while they play

## Install

Add the bHaptics listing to VCC or ALCOM (`https://vpm.bhaptics.com/index.json`), then add
**bHaptics World** to your world project.

This version is a preview. If you don't see it, turn on **Show Pre-Release Packages** in VCC
(Settings > Packages) or **Show Prerelease Packages** in ALCOM's settings.

## Quick start

1. Open **bHaptics > World > Developer Window**, enter your haptic app's **App ID** and
   **API Key**, and press **Link**. This adds the **[bHaptics]** object to your scene: its
   **Haptic App** component links when the world loads and tells the Player when the visitor
   leaves.
2. The window lists the events of your haptic app. Press **Refresh** after you change them in
   the Developer Portal: the window asks the bHaptics server only when you press Link or
   Refresh.
3. Play your events by name from any UdonSharp script:

```csharp
using bHaptics.VRChatWorld;
using UdonSharp;

public class Target : UdonSharpBehaviour
{
    public void OnHit()
    {
        Bhaptics.Play("hit");
    }
}
```

A name that isn't in the list plays nothing and reports nothing, so check it against the window.

Every call plays on the local player only: Udon runs on each visitor's own client, so call it
where the event happens to that visitor.

Don't play events from `Start`: the Player may not be linked yet. Play them when something
happens to the visitor, such as a hit or a button press.

The Player may start reading the log after the world loaded. To let visitors link again, call
the component's `Link` from a UI button or with `SendCustomEvent`; turn **Link On Start** off to
link only then. `Ping` and `StopAll` can be called the same way.

Instead of the window, you can add **Haptic App** yourself (Add Component > bHaptics > Haptic
App) and enter the App ID and API key on it. Without the component, call
`Bhaptics.Link(appId, apiKey)` yourself before playing, and `Bhaptics.Exit()` when the local
player leaves.

## AI usage

We used generative AI to help write parts of the UdonSharp runtime code (the `Bhaptics` API
and the **Haptic App** component) and the Unity editor code for the **Developer Window**.

Before uploading your world, see VRChat's [AI Usage Disclosure guide](https://creators.vrchat.com/worlds/ai-usage-disclosure/)
to decide which options apply to your world in the SDK Control Panel.

## API

| Call | What it does |
|---|---|
| `Link(appId, apiKey)` | Connects the world to your haptic app. |
| `Play(eventName)` | Plays an event. |
| `PlayParam(eventName, intensity, duration, angleX, offsetY)` | Plays an event scaled, and turned around or moved along the body. |
| `PlayLoop(eventName, intensity, duration, angleX, offsetY, interval, maxCount)` | Plays an event repeatedly. |
| `Stop(eventName)`, `StopAll()` | Stops one event, or all of them. |
| `Exit()` | Tells the Player the local player left the world. |
| `Ping()` | Asks the Player to ping all connected devices. |
| `GetParams(…)` | Turns a hit position into `angleX` and `offsetY` for `PlayParam`. |

## Known limitations

- Commands reach the Player through VRChat's log, so the Player must be able to read it, and
  the API key you link with is written there.
- Don't write your own log lines that start with `[bLog]`: the Player takes them as commands.
