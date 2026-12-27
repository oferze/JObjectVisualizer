# JObject Visualizer

A Visual Studio debugger visualizer that shows the `.ToString()` text of a `Newtonsoft.Json.Linq.JObject`.
It works when debugging .NET Framework 4.6.1+ and .NET (Core) processes.

While stopped in the debugger, click the magnifying glass next to a `JObject` in a DataTip, Watch or QuickWatch.

## Install

There are two ways. Use one of them; with both, Visual Studio shows a single entry and uses the script version.

### Script

```powershell
.\install.ps1
```

Needs the .NET SDK. Builds the visualizer and copies it to `Documents\Visual Studio <version>\Visualizers` for every
Visual Studio version from 2026 onwards that you have started at least once. Run it again after installing a newer version.

To uninstall, delete the `JObjectVisualizer*.dll` files from those folders and their `netstandard2.0` subfolders.

### Extension (VSIX)

```powershell
dotnet build src\JObjectVisualizer.Extension -c Release
```

Building it needs the .NET 10 SDK or later. Then double-click `src\JObjectVisualizer.Extension\bin\Release\net10.0-windows8.0\JObjectVisualizer.Extension.vsix`.

Needs Visual Studio 2026 version 18.11 or later, with no upper limit. The package is not signed, so Visual Studio
Installer warns about it, and a silent install is refused unless unsigned extensions are allowed.
Uninstall it from **Extensions > Manage Extensions**.

## Projects

| Project | Runs in | Purpose |
|---|---|---|
| `src/JObjectVisualizer.DebuggeeSide` | The debugged process | Sends the text; shared by both versions |
| `src/JObjectVisualizer` | Visual Studio | Window for the script version |
| `src/JObjectVisualizer.Extension` | Visual Studio's extension host | Window for the VSIX version |
| `test/Demo` | - | Small app for trying the visualizer |

## License

[MIT](LICENSE). The VSIX also contains third-party components under their own licenses; see
[THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).
