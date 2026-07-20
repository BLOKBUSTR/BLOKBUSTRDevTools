# BLOKBUSTRDevTools

An assortment of patches and custom debug commands I frequently use during mod development and playtesting.

---

🖥 **Commands**:
- `/battery` - Toggles infinite battery for Shop Items.
- `/investigate <radius>` - Emits an enemy investigate trigger with the specified radius.
- `/kill <enemy>` - Destroys the specified kind of enemy.
- `/removevaluables` - Destroys all valuables in the current level.
- `/respawnenemies` - Respawns all despawned enemies.
- Config setting `EnableDangerousCommands` to disable dangerous commands. This includes `/resetmetaprogress` so far.

📄 **Logging**:
- Cosmetic Boxes - Prints a very excited "warning" when a Cosmetic Box spawns. Cosmetic Boxes are not altered in any other way.

---

These features are host-only and will *not* help you cheat in public lobbies, so don't try.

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

</details>

## ⚠️ Compatibility

No known incompatibilities.

<details><summary>Click to expand the list of methods patched by this mod:</summary>

- `CosmeticWorldObject.Awake`
- `DebugCommandHandler.Start` (Transpiler)

</details>
