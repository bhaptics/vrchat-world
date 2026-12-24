# bHaptics World for VRChat

Source of `com.bhaptics.vrchat-world`, the VPM package that lets VRChat world creators link
their bHaptics haptic app to a world and play its haptic events from Udon.

## Layout

- `Packages/com.bhaptics.vrchat-world/` — the package, and the only thing that ships
- `.github/workflows/release.yml` — builds the release; the VPM listing is built in
  [bhaptics/vpm](https://github.com/bhaptics/vpm) from this repository's releases

[AGENTS.md](AGENTS.md) holds the conventions and the command contract, for people and coding
agents alike.

## Working on it

Open the project with Unity 2022.3.22f1 through VCC or ALCOM.

Work on a branch and merge by pull request with a merge commit; split commits by intent.

## Releasing

The **Build Release** workflow packs the package at the version in its `package.json` into a zip
and a `.unitypackage`, and publishes them as a GitHub release, marked as a pre-release when the
version has a suffix such as `-preview.1`. It reads the package name from the `PACKAGE_NAME`
repository variable. The bHaptics VPM listing (`https://vpm.bhaptics.com/index.json`), built in
[bhaptics/vpm](https://github.com/bhaptics/vpm), picks the release up from there.
