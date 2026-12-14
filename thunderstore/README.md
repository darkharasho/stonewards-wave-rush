# WaveRush

Waves in Stonewards come in groups, and the next group waits on a timer, even when you've already killed everything on the field. WaveRush sends the next group early instead, so the fight keeps going.

## What it does

- **Next group when the field is clear.** Once every enemy from the wave is dead, the next group arrives after a short breather (2 seconds by default) instead of waiting out the timer.
- **Shorter long gaps.** No wait between groups lasts longer than 15 seconds by default, even if enemies are still alive.
- **Hard mode (off by default).** Every enemy in the wave spawns at once when the wave starts.

What spawns doesn't change: the wave's enemies, their numbers, spawn zones, the countdown before each wave and the anti-stall reinforcements all stay as the game made them. Only the waits between spawn groups get shorter. It works alongside mods that change wave contents, such as MorePlayers.

## Multiplayer

Only the host needs the mod. The host spawns the enemies, so the timing changes for every player.

## Configuration

Edit in your mod manager's config editor (`com.darkharasho.stonewards.waverush.cfg`), in `BepInEx/config`, or in game with ModSettings. Changes apply from the next spawn group.

| Setting | Default | Description |
| --- | --- | --- |
| Enabled | `true` | Turns the mod on or off. Takes effect from the next wave. |
| RushWhenClear | `true` | Send the next group early once the field is clear. |
| RushThreshold | `0` | The field counts as clear when this many wave enemies or fewer are alive. Raise it to bring the next group in while you finish off stragglers. |
| ClearDelaySeconds | `2` | How long the field has to stay clear before the next group comes. |
| MaxGapSeconds | `15` | Longest wait between groups, even if the field isn't clear. `0` keeps the game's timing. |
| HardMode | `false` | Spawn every enemy in the wave at once. |

Enemies that aren't part of the wave (summons and other independent enemies) don't count when checking whether the field is clear.
