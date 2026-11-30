# BLOKBUSTRDevTools

Extra commands for the debug console, and other tools for mod developers.

---

### 🖥️ Commands:
- `additem` - Spawns an Item that persists between levels, as if you had purchased it.
- `/battery` - Toggles infinite battery for Items.
- `/investigate <radius>` - Emits an enemy investigate trigger with the specified radius.
- `/keycard` - Various commands for the Shop Keycard:
  - `summon` - Teleports the keycard to the closest LevelPoint.
  - `reset` - Resets the keycard by teleporting it to an initial ShopKeycardVolume,
    and/or instantiates a new keycard if it has previously been destroyed.
  - `unlock` - Unlocks the keycard door.
  - `lock` - Re-locks the keycard door.
  - `destroy` - Destroys the keycard.
- `/kill <enemy>` - Destroys all enemies of a specific kind.
- `/navmesh` - Shows/hides the NavMesh. When a number between 0-1 is specified, it will adjust the height offset of the visualization accordingly.
- `/removevaluables` - Destroys all valuables in the current level.
- `/respawnenemies` - Respawns all despawned enemies.
- `/teleport` - Teleports you to a specified location, such as the nearest LevelPoint, the Truck, or any Extraction Point. Teleporting to other players is not implemented yet, but planned.

There is also a config setting `EnableDangerousCommands`, which disables dangerous commands.
This currently includes `/resetmetaprogress`.

### 📄 Logging:
- Cosmetic Boxes - Prints a very excited "warning" when a Cosmetic Box spawns.
  Cosmetic Boxes are not altered in any other way.

These tools are host-only and will *not* help you cheat in public lobbies, so don't try.

---

## 🔧 Configuration

Config options can be updated in-game with [RepoConfig](https://thunderstore.io/c/repo/p/nickklmao/REPOConfig).

<details><summary>Click to expand config list:</summary>

| Category | ConfigEntry | Default Value | Description |
|-|-|:-:|-|
| **Commands** |
| &#124; | EnabledCommands | All | The custom debug commands to enable. |
| ↳ | Enable Dangerous Commands | false | Whether to enable dangerous commands. This currently includes `/resetmetaprogress`. |
| **Startup** |
| ↳ | StartupOptions | None | Debug settings to automatically enable on startup. |
| **Visual** |
| ↳ | NavMeshVisualizerHue | 0.542 | The hue of the NavMesh visualization. |
| **Logging** |
| &#124; | Enable Debug | true | Whether to enable debug logging. |
| ↳ | Loud Cosmetic Box Logging | false | Whether to print a very excited warning when a Cosmetic Box spawns. Note that Cosmetic Boxes are not altered in any other way. |

*Note: It is best to configure `EnabledCommands` and `StartupOptions` outside of R.E.P.O., such as within your mod manager or directly
editing the config file, since REPOConfig currently doesn't properly support enum flags yet.*

</details>

## ⚠️ Compatibility

No known incompatibilities.

<details><summary>Click to expand the list of methods patched by this mod:</summary>

- `CosmeticWorldObject.Awake`
- `DebugCommandHandler.Start` (Transpiler)
- `LevelGenerator.Awake`
- `RoundDirector.Awake`
- `ShopKeycard.Start`
- `ShopKeycardDoor.StateUnlocked` (Transpiler)
- `ShopKeycard.Start`
- `ShopKeycard.RelocateToRandomVolume` (Prefix skip)
- `ShopKeycard.DestroyAllVolumes` (Prefix skip)

</details>

## ❤️ Acknowledgements
- terresquall blog - ["Showing Unity's NavMesh in-game"](https://blog.terresquall.com/2020/07/showing-unitys-navmesh-in-game)
- CrossPlatformWireframe shader adapted from Mina Pêcheux's [Unity Tutorials](https://github.com/MinaPecheux/unity-tutorials)

Thank you for using this mod!\
Please report any issues or share suggestions to this mod's [Discord Thread]() or the [GitHub repository](https://github.com/BLOKBUSTR/BLOKBUSTRDevTools).
