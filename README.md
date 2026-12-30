# New Game Settings

A SMAPI mod for Stardew Valley that applies my keybinds and settings to every new game. Existing saves are left alone.

## Why

New games start from the `default_options` file, but the game overwrites that file every time a save is loaded, so a new game inherits the keybinds of the last save opened. Zoom, UI scale and multiplayer options are never carried over.

## Install

With [SMAPI](https://smapi.io) 4, download the zip from the [latest release](https://github.com/chambior/NewGameSettings/releases/latest) and extract it into `Mods`. It ships with my own keybinds, so edit `settings.json` to use yours.

## Settings

They live in `settings.json`, next to the mod, which is read again for each new game. Names match the `<options>` block in save files.

- Keybinds: MonoGame [`Keys`](https://docs.monogame.net/api/Microsoft.Xna.Framework.Input.Keys.html) names (`D1` = 1, `Left` = left arrow), plus `MouseLeft` and `MouseRight`, separated by commas.
- Remove a line to leave that setting to the game. Invalid values are skipped and reported in the SMAPI console.
- Fullscreen, resolution and gamepad mode are not included: the game already stores them separately, for all saves.

## Build

`dotnet build -c Release` (add `-p:GamePath="..."` if the game is installed elsewhere). The output goes to `dist/NewGameSettings`.
