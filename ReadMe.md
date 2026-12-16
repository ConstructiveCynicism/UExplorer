# Unity Explorer

Forked and ported for HKAPI compatability.

A wrapper around UnityExplorer, by sinai-dev:
https://github.com/sinai-dev/UnityExplorer

First created by 56:
https://github.com/fifty-six

This fork builds the wrapper for the Hollow Knight versions whose Modding API predates the one
the upstream wrapper targets: **1.2.2.1** and **1.3.1.5**. For 1.4.3.2 and 1.5.78 use the upstream
release from modlinks. Press **F7** in game to open Unity Explorer, as upstream.

## Installing

Download the zip for your game version from the releases page and extract it:

- 1.2.2.1: every `.dll` goes directly into `hollow_knight_Data/Managed/Mods/` (that Modding API loads
  mods flat, not from subfolders).
- 1.3.1.5: extract into `hollow_knight_Data/Managed/Mods/Unity Explorer/`.

Both zips carry the same four assemblies: the wrapper (`UExplorer.dll`), sinai-dev's
`UnityExplorer.STANDALONE.Mono.dll` 4.9.0 and `UniverseLib.Mono.dll` 1.5.1 (the last releases built
for .NET 3.5), and the net35 `0Harmony.dll` they bind to. MonoMod and Mono.Cecil come from the Modding
API's own Managed folder and are not shipped.

## Building

The game's assemblies aren't redistributable, so point the build at an install:

```
dotnet build -c Release -p:ManagedFolder="<game>\hollow_knight_Data\Managed" -p:DeployFolder="<game>\hollow_knight_Data\Managed\Mods"
```

`DeployFolder` is optional and copies the four assemblies there after the build. The two
`lib/*.dll` files are the contents of `UnityExplorer.Standalone.Mono.zip` from UnityExplorer's 4.9.0
release.

## What changed from upstream

- Targets `net35` and the older `Modding.Mod` base class (no settings or preload surface is used).
- The 2D mouse-inspector fix is a Harmony prefix on `WorldInspector.UpdateMouseInspect` rather than
  a HookGen `On.UnityExplorer` hook, since the older Modding APIs generate no hooks for third-party
  assemblies.
- No Fody/HKBuildUtils: the project is a plain SDK-style csproj with explicit references.
