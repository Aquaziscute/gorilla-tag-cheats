# Neon Platforms

A Gorilla Tag mod for **PC (Steam)** that gives you:

- **Platforms:** glowing blocks that appear under your hands in mid-air
- **Speed boost:** faster movement you can switch on and off

It only works in **modded** rooms, public or private. In normal rooms it does nothing.

> **Heads up:** this is a first version and hasn't been tested in the game yet. Modding can also carry some ban risk, so use it at your own risk.

## Controls

| What | How |
|---|---|
| Platform | Hold **grip** on either hand. Let go to remove it. |
| Speed boost on/off | Press the **upper button on your left controller** (Y on Quest controllers, B on Index) |

A long buzz means the boost is on. A short buzz means it's off.

Only you can see or stand on your platforms, even if your friends have the mod too.

## Install

You need Gorilla Tag on Steam. This won't work on a Quest without a PC.

1. **Open your game folder.** In Steam, right-click Gorilla Tag, then **Manage > Browse local files**.
2. **Add BepInEx (the mod loader).** Download [BepInEx 5.4.23.5](https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.5/BepInEx_win_x64_5.4.23.5.zip) and extract everything in it straight into the game folder.
3. **Run the game once,** then close it.
4. **Add the mods.** Put these two files in `BepInEx/plugins`:
   - [GorillaLibrary.dll](https://github.com/GorillaTagModdingHub/GorillaLibrary/releases/download/1.1.1/GorillaLibrary.dll)
   - `NeonPlatforms.dll` (there's no download here yet, so ask the friend who sent you this page)
5. **Play.** Start the game, pick a gamemode with **Modded** in its name, and join a room.

To play together, both pick the same modded gamemode and join the same room code.

## Settings

Run the game once with the mod installed, then close it and open `BepInEx/config/neonplatforms.gorillatag.cfg` in Notepad.

| Setting | Default | Range |
|---|---|---|
| Platform size (metres) | 0.35 | 0.15 to 1 |
| Speed multiplier | 1.4 | 1 to 2 |

## If it doesn't work

- **Nothing happens:** check that the gamemode says **Modded**, and that both DLL files are in `BepInEx/plugins`.
- **There's no `plugins` folder:** BepInEx is probably in the wrong place. The `BepInEx` folder should sit next to `Gorilla Tag.exe`.
- **It stopped after a game update:** the mod probably needs updating.
- **Still stuck:** send `BepInEx/LogOutput.log` to the friend who gave you the mod.

To uninstall it, delete `NeonPlatforms.dll` from `BepInEx/plugins`.
