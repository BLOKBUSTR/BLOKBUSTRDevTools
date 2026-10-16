# BLOKBUSTRDevTools

An assortment of patches and custom debug commands I frequently use during mod development and playtesting.

---

🖥 **Commands**:
- `/additem`: Spawns an Item that persists between levels, as if you had purchased it.
- `/battery`: Toggles infinite battery for Items.
- `/enemyspawning`: Toggles enemy spawning. This differs from `/noenemies`, in that it persists between levels.
- `/investigate <radius>`: Emits an enemy investigate trigger at your location with the specified radius.
- `/keycard`: Various commands for the Shop Keycard:
  - `summon`: Teleports the keycard to the closest LevelPoint.
  - `reset`: Resets the keycard by teleporting it to an initial ShopKeycardVolume,
    and/or instantiates a new keycard if it has previously been destroyed.
  - `unlock`: Unlocks the keycard door.
  - `lock`: Re-locks the keycard door.
  - `destroy`: Destroys the keycard.
- `/kill <enemy>`: Destroys the specified kind of enemy.
- `/removevaluables`: Destroys all valuables in the current level.
- `/respawnenemies`: Respawns all despawned enemies.
- `/teleport <player> <location>`: Teleports a player to a specified location:
  - `nearest`: The nearest LevelPoint.
  - `truck`: The Truck.
  - `extraction <num>`: Just in front of any available Extraction Point in a level, except in the Shop.


- Config setting `EnableDangerousCommands`, which disables dangerous commands by default.
  This currently includes `/resetmetaprogress`.

📄 **Logging**:
- Cosmetic Boxes - Prints a very excited "warning" when a Cosmetic Box spawns.
  Cosmetic Boxes are not altered in any other way.

---

These tools are host-only and will *not* help you cheat in public lobbies, so don't try.

## 🔧 Configuration

Config options can be updated in-game with [RepoConfig](https://thunderstore.io/c/repo/p/nickklmao/REPOConfig/).

<details><summary>Click to expand config list:</summary>

| Category | ConfigEntry | Default Value | Description |
|-|-|:-:|-|
| **Commands** |
| &#124; | Enabled Commands | All | The custom debug commands to enable. |
| &#124; | Enable Dangerous Commands | false | Whether to enable dangerous commands, such as \"resetmetaprogress\". |
| **Logging** |
| &#124; | Enable Debug | true | Whether to enable debug logging. |
| ↳ | Loud Cosmetic Box Logging | true | Whether to print a very excited warning when a Cosmetic Box spawns. Cosmetic Boxes are not altered in any other way. |

*Note: It is best to configure `EnabledCommands` outside of R.E.P.O., such as within your mod manager or directly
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
- `ShopKeycard.RelocateToRandomVolume` (Prefix skip)
- `ShopKeycard.DestroyAllVolumes` (Prefix skip)
- `ShopKeycardDoor.StateUnlocked` (Transpiler)

</details>

## ❤️ Acknowledgements
- e

Thank you for using this mod!\
Please report any issues to the [GitHub](https://github.com/BLOKBUSTR/BLOKBUSTRDevTools) repository.
