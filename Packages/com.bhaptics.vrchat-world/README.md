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

## Quick start

1. Add **Haptic App** (Add Component > bHaptics > Haptic App) to an object in your scene and
   enter your haptic app's **App ID** and **API Key**. It links when the world loads and tells
   the Player when the visitor leaves.
2. Play your events by name from any UdonSharp script:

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

Every call plays on the local player only: Udon runs on each visitor's own client, so call it
where the event happens to that visitor.

The Player may start reading the log after the world loaded. To let visitors link again, call
the component's `Link` from a UI button or with `SendCustomEvent`; turn **Link On Start** off to
link only then. `Ping` and `StopAll` can be called the same way.

Without the component, call `Bhaptics.Link(appId, apiKey)` yourself before playing, and
`Bhaptics.Exit()` when the local player leaves.

## API

| Call | What it does |
|---|---|
| `Link(appId, apiKey)` | Connects the world to your haptic app. |
| `Play(eventName)` | Plays an event. |
| `PlayParam(eventName, intensity, duration, angleX, offsetY)` | Plays an event scaled, and turned around or moved along the body. |
| `PlayLoop(eventName, intensity, duration, angleX, offsetY, interval, maxCount)` | Plays an event repeatedly. |
| `Stop(eventName)`, `StopAll()` | Stops one event, or all of them. |
| `SetAudioToHaptic(mode)` | Enters, keeps or exits the Player's audio-to-haptic mode. |
| `Exit()` | Tells the Player the local player left the world. |
| `Ping()` | Sends a test command. |
| `GetParams(…)` | Turns a hit position into `angleX` and `offsetY` for `PlayParam`. |

## Known limitations

- Commands reach the Player through VRChat's log, so the Player must be able to read it, and
  the API key you link with is written there.
- Don't write your own log lines that start with `[bLog]`: the Player takes them as commands.
