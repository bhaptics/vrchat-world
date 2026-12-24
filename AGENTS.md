# bHaptics VRChat World Package

Guidance for AI coding agents (and humans) working in this repository.

## Overview
bHaptics World (`com.bhaptics.vrchat-world`) is a VPM package for VRChat world creators: they
link their bHaptics haptic app (App ID and API key from the Developer Portal) to a world and
play its haptic events from Udon. It is the world-side sibling of bHaptics Avatar
(`com.bhaptics.vrchat-avatar`) and follows its conventions. It is in early development.

## Repository layout
- `Packages/com.bhaptics.vrchat-world/` — the package, and the only thing that ships. Edit here.
- `Assets/` — local scratch. Dev-only content (test scenes, dev tools) goes in `Assets/_/`.
- `.github/workflows/release.yml` — builds the release zip and .unitypackage, from
  `vrchat-community/template-package`; reads the package name from the `PACKAGE_NAME`
  repository variable. The VPM listing is built in `bhaptics/vpm` from this repository's releases.

## Development setup
- Unity 2022.3.22f1; manage packages with VCC or ALCOM.
- Depends on VRChat SDK - Worlds (`com.vrchat.worlds` `>=3.10.0`), which carries UdonSharp.
- Call out any change to `package.json`, `Packages/vpm-manifest.json` or `Packages/manifest.json`;
  it changes what gets installed.

## Conventions
- Package ID `com.bhaptics.vrchat-world`, display name "bHaptics World", version
  `1.0.0-preview.N` during development.
- Assemblies follow Package Maker's naming: `com.bhaptics.vrchat-world` (Runtime) and
  `com.bhaptics.vrchat-world.Editor` (Editor).
- Namespace `bHaptics.VRChatWorld` for every package assembly. Never end a namespace in
  `.Editor` — it shadows `UnityEditor.Editor` inside it.
- Runtime code is UdonSharp: only what Udon exposes. UdonSharp compiles scripts of an asmdef
  only when a U# Assembly Definition asset points at it
  (`Runtime/com.bhaptics.vrchat-world.USharp.asset`); every new runtime assembly needs one.
- Keep `.meta` GUIDs stable across versions: worlds reference our scripts and assets by GUID.
- Code, comments, docs and commit messages are in English. Comments are one or two lines: the
  constraint or the gotcha. UI text and docs use bHaptics' official product names.
- Public API comments may be longer: XML comments that let a world creator use the API from the
  code editor alone, in the style of the bHaptics Unity SDK2 (`summary`, `para`, `param` with the
  valid range).

## The command contract
The bHaptics Player is the consumer. Udon can't send OSC or open a connection, so the world
writes commands to VRChat's log with `Debug.Log`, and the Player reads the log. Each command is
one line, `[bLog] <command> <arguments separated by spaces>`:

| Line | Meaning |
|---|---|
| `[bLog] Link <appId> <apiKey>` | Connect to a haptic app |
| `[bLog] Ping` | Test command |
| `[bLog] Play <event>` | Play an event |
| `[bLog] PlayParam <event> <intensity> <duration> <angleX> <offsetY>` | Play with parameters |
| `[bLog] PlayLoop <event> <intensity> <duration> <angleX> <offsetY> <interval> <maxCount>` | Play repeatedly |
| `[bLog] Stop <event>` | Stop an event |
| `[bLog] StopAll` | Stop every event |
| `[bLog] Mode AtH enter\|keep\|exit` | Audio-to-haptic mode. Left out of the package's API in `1.0.0-preview.1` |
| `[bLog] Exit` | The local player left the world |

Do not change these lines from this repository; any change is agreed with the Player side
first. `[bLog]` is a command channel: never use the prefix for diagnostics. All of it goes
through `Bhaptics.Log`.

Never commit a real App ID or API key, in code, samples, tests or docs.

## Contributing
- Do not commit straight to `main`. Work on a branch and merge by PR with a merge commit, so the
  per-intent commits survive.
- Split commits by intent, each revertible on its own.
