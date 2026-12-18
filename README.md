# Rough Cut Notes

A tiny Windows notes app: one writing space, one Save button, and one note kept on this PC.

## Run on Windows

Open `RoughCutNotes.csproj` in Visual Studio, or run it from a Windows terminal with the .NET 11 SDK:

```powershell
dotnet run --project .\RoughCutNotes.csproj
```

The app reads and writes the note at `%LOCALAPPDATA%\Rough Cut Notes\note.txt`. Press **Save** to keep your changes; the note is loaded the next time the app opens.

## Project

The app uses WPF and the .NET desktop runtime. There are no third-party packages.
