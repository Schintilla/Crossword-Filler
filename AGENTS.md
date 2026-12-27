# AGENTS.md

## Repository purpose

Crossword Manager is a Windows desktop application built with C#, WinForms, and .NET 8. The main project is `Crossword Manager/Crossword Manager.csproj` in solution `Crossword Filler.sln`.

## Working conventions

- Make precise, complete changes; do not modify unrelated code or files.
- Preserve existing WinForms, DPI-scaling, naming, and namespace patterns.
- Prefer existing helpers and project patterns over adding new abstractions.
- Keep UI labels and documentation synchronized with actual menu names and behavior.
- Do not hard-code application or package versions. Use assembly/application version metadata.
- User-editable data must not be overwritten by application updates. Store per-user data under `Environment.SpecialFolder.LocalApplicationData`.
- Preserve the repository's Windows line endings and existing formatting style.

## Project structure

- `Crossword Manager/Form1.cs` and `Form1.Designer.cs`: main window, top menu, grid, puzzle navigation, and application coordination.
- `Crossword Manager/ImageDisplayForm.cs`: image loading, grid extraction, screen capture, and clue capture.
- `Crossword Manager/OCRClues.cs`: OCR, preprocessing, clue review, and extraction.
- `Crossword Manager/ClueExplorer.cs`: clue solving and lookup tools.
- `Crossword Manager/CluesReference.cs`: local clue database UI and data operations.
- `Crossword Manager/Properties/Settings.settings` and `Settings.Designer.cs`: user-scoped settings schema and generated properties.
- `Crossword Manager/CluesReference/clue reference.csv`: packaged default clue-reference data.
- `USAGE.md`: end-user workflow guide.
- `README.md`: project overview and setup overview.

## Build and validation

- Primary build target: `Crossword Manager/Crossword Manager.csproj`.
- Visual Studio build project before finalizing code changes.
- Use the smallest relevant build or test command.
- The CI build is:

  ```powershell
  msbuild "Crossword Filler.sln" -restore -p:Configuration=Release
  ```

- There may be no runnable automated tests in the workspace. If tests exist, run only the relevant project or filter before broader validation.
- Never report success unless compilation or the relevant validation has completed successfully.

## Code editing

- Use existing file-editing tools rather than bulk shell rewrites.
- Read enough surrounding code before editing and keep each change internally consistent.
- When updating settings, remember generated `Settings.Designer.cs` reflects `Properties/Settings.settings`; update the source settings file and regenerate as needed.
- When changing a menu, update its `ToolStripMenuItem` label and handler together.
- For shortcut text, distinguish:
  - `CTRL+` for keyboard shortcuts.
  - `SHIFT+` or `SHIFT-Click` for mouse or modifier actions.
- Do not claim automatic save behavior unless `Properties.Settings.Default.Save()` or an explicit save method is called.

## Runtime files

- Application-installed files are not reliable writable locations.
- Keep packaged defaults in the application output directory.
- Copy packaged defaults to Local AppData only when a per-user copy does not exist.
- Preserve user upgrades and migrations for both clue data and user settings.
- Access clue data through `ClueReferenceStorage.EnsureUserFile()` rather than constructing ad-hoc application-folder paths.

## Documentation

- Update directly related documentation for user-visible features.
- Keep menu names, file formats, OCR engines, and workflows factual.
- Link to source files only when references need navigation; documentation itself should remain plain Markdown.
- Avoid documenting placeholder names or hypothetical behavior.

## Git and changes

- Do not use destructive Git commands unless explicitly requested.
- Do not revert unrelated or pre-existing changes.
- Before committing, verify the build and ensure temporary output or diagnostic files are not included unless intentionally part of the change.
