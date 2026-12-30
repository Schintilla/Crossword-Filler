# Crossword Manager

A Windows desktop application built with C#, WinForms, and .NET 8 that lets you digitize, solve, and organize crosswords—especially those only available as hardcopies, printouts, or static images.

![Crossword Manager screenshot](screenshot.png)

## Key Features

### Digitize & Capture Crosswords
* **Image & Clue Loading:** Import a crossword grid image along with its clues. Clues remain stored as `.png` images unless converted to text via OCR.
* **Dual OCR Engines:** Choose between local **Tesseract OCR** or built-in **Windows 11 OCR** to capture clues directly from your screen, paste from the clipboard, or scan from a loaded image file.
* **On-the-Fly Image Pre-Processing:** Improve scan and OCR accuracy on low-quality images with built-in tools to scale, sharpen, threshold, and denoise before processing.

### Organize & Share
* **Crossword Library:** Store all your in-progress and unstarted crosswords in one place so you can browse and resume solving at any time.
* **Import & Export Support:** Share puzzles or load digital files using standard `.puz` and `.ipuz` formats—preserving grids, solutions, and hints without needing OCR.

### Cryptic & Solving Toolkit
* **Clues Explorer:** Break down stubborn or cryptic clues with tools for anagramming, clue dissecting, letter pattern matching, and process of elimination.
* **Solver's Scratchpad:** A dedicated space for notes, wordplay ruminations, and working through clues out loud.
* **Personal Hints Database:** Build and maintain your own reference database of common cryptic indicators, techniques, and reminders.
* **Online Dictionary & AI Lookup:** Search words and phrases via integrated online dictionaries or use built-in AI lookup (powered by a free usage allocation) for extra help on obscure clues.

## Sample Files

The [`Samples`](./Crossword%20Manager/Samples/) folder contains example crossword images and `.puz`/`.ipuz` puzzle files you can use to try the application.

## Getting Started

### Prerequisites
* **OS:** Windows 11 *(Windows 10 is supported using local Tesseract OCR; Windows OCR requires Windows 11)*
* **Runtime:** [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
* **IDE (for building from source):** Visual Studio 2022 (v17.8 or later) with the **.NET desktop development** workload

### OCR & AI Setup
* **Tesseract OCR:** Runs locally using the bundled or locally installed Tesseract data files; no internet connection is required for local OCR.
* **Windows OCR:** Uses the native OCR engine built into Windows 11. Ensure your desired Windows display/OCR language pack is installed in **Windows Settings > Time & language > Language & region**.
* **AI Lookup:** Uses a free allocation tier. No paid subscription is required for standard usage *(subject to free-tier rate limits)*.

### Installation & Running

#### Option 1: Install the Application
1. Go to the [Releases](../../releases) page and download `CrosswordManager-Setup-...-win-x64.exe`.
2. Run the installer. It installs per-user under Local AppData and does not require administrator privileges.
3. Use the Start menu shortcut to launch Crossword Manager. The installer can also create a desktop shortcut.

#### Option 2: Use the Portable Edition
1. Download `CrosswordManager-Portable-...-win-x64.zip` from the [Releases](../../releases) page.
2. Extract the entire archive to a writable folder; keep the included files together.
3. Run `Crossword Manager.exe` from that folder.

Both packages are self-contained for 64-bit Windows and include the runtime, OCR language data, dictionaries, and native dependencies. Settings and the editable clue-reference database remain in the current Windows user's Local AppData, separate from the install or extracted files.

#### Option 3: Build from Source
1. Clone the repository:
   ```bash
   git clone https://github.com/Schintilla/Crossword-Filler.git
   ```
2. Open `Crossword Filler.sln` in Visual Studio.
3. Restore NuGet packages and press **F5** (or click **Start**) to build and run the app.

## MCP Server

The solution includes `Crossword Manager.McpServer`, a stdio Model Context Protocol server for inspecting `.puz` and `.ipuz` puzzle files from GitHub Copilot or other MCP clients.

It provides tools to inspect puzzle metadata, read across/down clues, and search clues by number or text. The server is registered in solution-level `.mcp.json` and can be run from the repository root with:

```powershell
dotnet run --project "Crossword Manager.McpServer/Crossword Manager.McpServer.csproj"
```

## Contributing

Contributions, bug reports, and feature suggestions are welcome. Feel free to open an issue or submit a pull request.

## License

This project is licensed under the [GNU General Public License v3.0](LICENSE.txt).
