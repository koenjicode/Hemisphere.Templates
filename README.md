# Hemisphere Plugin Template

A `dotnet new` template for [Hemisphere](https://github.com/koenjicode/Hemisphere) plugins. Hemisphere is a plugin
framework for TEKKEN 8, and its plugins are written in C#.

You need the .NET 10 SDK, and the game with Hemisphere installed to run a plugin.

## Install

```powershell
dotnet new install Hemisphere.Templates
```

## Make a plugin from an IDE (Recommended)

In Rider or Visual Studio, restart the IDE, make a new solution and pick **Hemisphere Plugin Template**.

## Make a plugin from CLI

Alternatively, you can build a plugin from command line using the following command:

```powershell
dotnet new hemisphere-plugin -n MyPlugin --game-dir "C:\Program Files (x86)\Steam\steamapps\common\TEKKEN 8"
cd MyPlugin
dotnet build
```

## Options

| Option | What it is |
|---|---|
| `--game-dir` | The main TEKKEN 8 folder, the one Steam opens with Browse local files. |
| `--plugin-author` | Who made the plugin. |
| `--punchline` | One short line about the plugin. |
| `--description` | What the plugin does, in a few sentences. |
| `--plugin-version` | The plugin's version, such as `1.0.0` or `1.0.0-beta`. |

All of them can be changed later in the plugin's project file.

## Building

Building can be done directly in your IDE, or with dotnet build. Building copies the plugin into your game directory.
It can also be done whilst the game is running, reloading your plugin automatically.

Hemisphere is not affiliated with Bandai Namco.
