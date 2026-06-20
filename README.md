# BLOKBUSTRDevTools

A few patches and commands I use during mod development and playtesting.

These commands are host-only and will *not* help you cheat in public lobbies, so don't try.

## 🔧 Configuration

Config options can be updated in-game with [RepoConfig](https://thunderstore.io/c/repo/p/nickklmao/REPOConfig/).

<details><summary>Click to expand config list:</summary>

| Category     | ConfigEntry                | Default Value | Description |
|--------------|----------------------------|:-------------:|-------------|
| **Commands** |
| &#124;       | Enable Battery Command     |     true      | Whether to enable the `battery` command. |
| ↳            | Enable Investigate Command |     true      | Whether to enable the `investigate` command. |
| **Logging**  |
| ↳            | Loud Cosmetic Box Logging  |     true      | Whether to print a very excited warning when a Cosmetic Box spawns. Cosmetic Boxes are not altered in any other way. |

</details>

## ⚠️ Compatibility

No known incompatibilities.

<details><summary>Click to expand the list of methods patched by this mod:</summary>

- `CosmeticWorldObject.Awake`

</details>
