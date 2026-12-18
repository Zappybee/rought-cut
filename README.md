# Rough Cut Notes

A tiny Windows notes app: one writing space, one Save button, and one note kept on this PC.

## Run on Windows

Open `RoughCutNotes.csproj` in Visual Studio, or run it from a Windows terminal with the .NET 11 SDK:

```powershell
dotnet run --project .\RoughCutNotes.csproj
```

The app reads and writes the note at `%LOCALAPPDATA%\Rough Cut Notes\note.txt`. Press **Save** to keep your changes; the note is loaded the next time the app opens.

## Windows download

The **Build Windows app** GitHub Actions workflow creates a self-contained `RoughCutNotes-win-x64.zip` artifact when app code, project files, or the workflow change on `main` or a `codex/**` branch. Open the [Windows build runs](https://github.com/Zappybee/rought-cut/actions/workflows/build-windows.yml) and download the `RoughCutNotes-win-x64` artifact from a successful run.

## Project

The app uses WPF and the .NET desktop runtime. There are no third-party packages.
