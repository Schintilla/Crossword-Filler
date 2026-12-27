# GitHub Copilot instructions

## Repository

- Crossword Manager is a C#/.NET 8 Windows Forms application.
- The main project is `Crossword Manager/Crossword Manager.csproj` in `Crossword Filler.sln`.
- Follow the detailed repository conventions in `AGENTS.md`.
- Follow contributor workflow and validation guidance in `CONTRIBUTING.md`.

## Make focused changes

- Prefer precise edits over unrelated cleanup or broad refactoring.
- Read the relevant WinForms file and nearby code before changing it.
- Preserve existing naming, namespaces, DPI-scaling, and UI patterns.
- Keep menu labels synchronized with their handlers in `Form1.Designer.cs` and `Form1.cs`.
- Update directly related documentation when user-visible behavior changes.

## Build and validate

- Build `Crossword Manager/Crossword Manager.csproj` for ordinary code changes.
- Use the smallest relevant test or build command.
- For a full Release CI-style build:

  ```powershell
  msbuild "Crossword Filler.sln" -restore -p:Configuration=Release
  ```

- Do not report success unless the build or relevant validation succeeds.

## UI and shortcut conventions

- Preserve WinForms and high-DPI behavior.
- Use `CTRL+` for keyboard shortcuts and `SHIFT+` or `SHIFT-Click` for mouse/modifier actions.
- Do not invent shortcut behavior; verify it in `Form1.cs` and `Form1.Designer.cs`.
- Use existing tooltips and Help text patterns for command-specific guidance.

## User data and updates

- Never treat the application installation directory as reliable writable user storage.
- Store the editable clue database in Local AppData under `Crossword Manager/CluesReference/`.
- Use `ClueReferenceStorage.EnsureUserFile()` for clue-reference paths.
- Preserve existing user values in `Properties.Settings.Default` across app updates.
- Use settings upgrade/migration logic rather than replacing or overwriting user settings.
- Keep packaged clue data and settings defaults separate from user-editable copies.

## Documentation

- Update `USAGE.md` for menus and workflows.
- Update `README.md` for overview, prerequisites, installation, or major features.
- Do not add placeholder menu names or document behavior that is not implemented.

## Git and output

- Do not use destructive Git commands unless explicitly requested.
- Do not revert unrelated or pre-existing changes.
- Do not include build output, temporary files, personal settings, credentials, or user crossword data in changes.
