# GNOME

GNOME is a desktop mod manager for Nuclear Option. The name is an acronym for **Goo Nuclear Option Mod Engine**.

GNOME is written in C# and targets .NET 10. Its user interface is built with [Goo](https://github.com/obselate/Goo), a retained UI framework for .NET desktop apps.

## Features

| Feature               | Description                                                      |
| --------------------- | ---------------------------------------------------------------- |
| Low memory usage      | Uses less memory than [NOMM](https://github.com/Combat787/NOMM). |
| Fast startup          | Starts faster than NOMM.                                         |
| Cross-platform        | Runs on multiple platforms.                                      |
| Small binary          | The application binary uses little disk space.                   |
| Game profiles         | Planned support for game profiles in a future release.           |
| Safe BepInEx handling | Does not touch the original BepInEx directory.                   |

## Technology

- **Language:** C# (.NET 10)
- **UI framework:** [Goo](https://github.com/obselate/Goo)
- **Platforms:** Cross-platform

## Build

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Build the app

```sh
dotnet build src/Gnome/Gnome.csproj -c Release
```

### Run the app

```sh
dotnet run --project src/Gnome/Gnome.csproj -c Release
```

### Optional: Goo DevTools

Install Goo DevTools to use hot reload and diagnostics:

```sh
dotnet tool install --global Goo.DevTools
goo dev --project src/Gnome/Gnome.csproj
```

## Comparison

[NOMM](https://github.com/Combat787/NOMM) is another mod manager for Nuclear Option. GNOME aims to use less memory and start faster than NOMM while keeping the binary small.

## Credits

- Icons: [Lucide](https://lucide.dev), licensed under the [ISC License](https://github.com/lucide-icons/lucide/blob/main/LICENSE).

## License

GNOME is licensed under the European Union Public Licence v1.2 (EUPL-1.2). See [LICENSE](LICENSE) for the full license text.
