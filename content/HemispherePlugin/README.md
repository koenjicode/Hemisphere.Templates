# MyHemispherePlugin

A [Hemisphere](https://github.com/koenjicode/Hemisphere) plugin for TEKKEN 8.

## Build

```powershell
dotnet build
```

When `HemisphereGameDir` is set (in `MyHemispherePlugin.csproj` or as an environment variable), the build copies the
plugin to `<TEKKEN 8>\Polaris\Binaries\Win64\Hemisphere\plugins\MyHemispherePlugin`. Start the game to load it.
While the game runs, building again reloads the plugin (`HotReload=1` in `Hemisphere\Hemisphere.ini`, the default). The log is
`Hemisphere\Hemisphere.log`.

Without `HemisphereGameDir`, copy everything in `bin\Debug\net10.0` to that folder yourself. The folder name must
match the dll name.
