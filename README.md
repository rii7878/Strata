# Strata

A VB.NET command-line tool that reads a folder like a geologist reads rock. It sorts every file into age layers by last-modified date, draws the layers as a stacked bar chart in your terminal, and digs up the **fossils**: the biggest, oldest files that are the safest to clean up.

```
  Excavating C:\Users\me\Downloads
  4,213 files, 38.2 GB in total

  Last 7 days     ██░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░    2.1 GB      132 files  .zip .pdf .png
  Last 30 days    ████░░░░░░░░░░░░░░░░░░░░░░░░░░░░    4.8 GB      301 files  .exe .iso .mp4
  Last year       ██████████░░░░░░░░░░░░░░░░░░░░░░   11.9 GB    1,204 files  .mkv .zip .msi
  Bedrock (older) ████████████░░░░░░░░░░░░░░░░░░░░   14.6 GB    2,010 files  .iso .rar .bak
```

## Run

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run -- ~/Downloads
dotnet run -- ~/Downloads --top 20 --md report.md
```

Build a single executable:

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

## Options

| Option | Meaning |
|---|---|
| `folder` | Directory to scan (default: current directory) |
| `--top N` | How many fossils to list (default 10) |
| `--md FILE` | Also write a Markdown report |

## Layers

Last 7 days, 30 days, 90 days, 1 year, 3 years, and bedrock (anything older). Fossils are ranked by file size x age.

## Project layout

- `Scanner.vb`: walks the tree and assigns files to layers
- `Layer.vb`: a layer and its top file types
- `Renderer.vb`: terminal chart and Markdown export
- `Format.vb`: size and age formatting
- `Program.vb`: argument parsing

Strata only reads file metadata. It never deletes, moves or opens your files.

## Ideas to extend

- `--older-than 2y` filter and an interactive delete prompt
- Group by top-level folder instead of by age
- A WinForms or Avalonia front end with a clickable treemap
- JSON output for scripting

## License

MIT
