# BLOKBUSTRDevTools

A few patches and commands I use during mod development and playtesting.

<details>
<summary>Click to expand the list of this mod's features:</summary>

---

🖥 **Commands**:
- `battery` - Toggles infinite battery for Items.
- `investigate <radius>` - Emits an enemy investigate trigger with the specified radius.
- `respawnenemies` - Respawns all despawned enemies.

📄 **Logging**:
- Cosmetic Boxes - Prints a very excited "warning" when a Cosmetic Box spawns. Cosmetic Boxes are not altered in any other way.

---

</details>

These commands are host-only and will *not* help you cheat in public lobbies, so don't try.

## 🔧 Configuration

Config options can be updated in-game with [RepoConfig](https://thunderstore.io/c/repo/p/nickklmao/REPOConfig/).

<details><summary>Click to expand config list:</summary>

| Category     | ConfigEntry                    | Default Value | Description                                                                                                          |
|--------------|--------------------------------|:-------------:|----------------------------------------------------------------------------------------------------------------------|
| **Commands** |
| &#124;       | Enable Battery Command         |     true      | Whether to enable the `battery` command.                                                                             |
| &#124;       | Enable Investigate Command     |     true      | Whether to enable the `investigate` command.                                                                         |
| ↳            | Enable Respawn Enemies Command |     true      | Whether to enable the `respawnenemies` command.                                                                      |
| **Logging**  |
| &#124;       | Enable Debug                   |     true      | Whether to enable debug logging.                                                                                     |
| ↳            | Loud Cosmetic Box Logging      |     true      | Whether to print a very excited warning when a Cosmetic Box spawns. Cosmetic Boxes are not altered in any other way. |

</details>

## ⚠️ Compatibility

No known incompatibilities.

<details><summary>Click to expand the list of methods patched by this mod:</summary>

- `CosmeticWorldObject.Awake`

</details>
