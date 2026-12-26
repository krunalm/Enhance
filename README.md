## Enhance - a WPF Metro-styled Scan Application

A small application that replaces the base Windows scanning dialogs with metro/WPF styled ones, some basic image manipulation and document management.

### Requirements

 * Windows 7 SP1 or later, with .NET Framework 4.8
 * To build: Visual Studio 2022 or later (or its Build Tools) with the .NET desktop workload, which includes the .NET SDK

`dotnet build` does not work, because the scanner support uses a COM library (WIA) that only the MSBuild in Visual Studio can import.

### Getting started

Clone the repository and run `.\build.cmd` to compile the code and run all the tests. Use `.\build.cmd Release` for a release build.

The tests in `Enhance.UI.Tests` open the application and click through it, so leave the mouse and keyboard alone while they run. No scanner is needed.

### Projects

| Project | Contents |
|---------|----------|
| `Enhance` | The WPF application |
| `Enhance.Logic` | Talking to scanners through WIA |
| `Enhance.Imaging` | Image adjustments, cropping and straightening |
| `Enhance.Storage` | Loading, saving and listing files |
| `Enhance.Tests`, `Enhance.UI.Tests` | Tests |

Known issues and planned work are in [docs/ROADMAP.md](docs/ROADMAP.md).
