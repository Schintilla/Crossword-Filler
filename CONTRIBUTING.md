# Contributing to Crossword Manager

Thank you for contributing to Crossword Manager. Contributions are welcome in the form of bug reports, feature suggestions, documentation improvements, tests, and code changes.

## Development environment

### Requirements

- Windows 10 or Windows 11
- Visual Studio 2022 or later
- **.NET desktop development** workload
- .NET 8 SDK
- Windows 10/11 SDK matching `Crossword Manager/Crossword Manager.csproj`
- Git

### Build from source

1. Clone the repository:

   ```powershell
   git clone https://github.com/Schintilla/Crossword-Filler.git
   cd Crossword-Filler
   ```

2. Open `Crossword Filler.sln` in Visual Studio.
3. Restore NuGet packages.
4. Select the `Crossword Manager` project and build or run it.

The main project is `Crossword Manager/Crossword Manager.csproj`.

You can also build the Release configuration from the repository root:

```powershell
msbuild "Crossword Filler.sln" -restore -p:Configuration=Release
```

## Build distribution packages

Distribution packages are built for 64-bit Windows as a self-contained publish:

- A portable ZIP containing the application and its runtime files.
- A per-user EXE installer built with Inno Setup 6.

Install Visual Studio Build Tools and Inno Setup 6, then run from the repository root:

```powershell
.\scripts\package-release.ps1
```

Pass `-Version 1.2.3` to override the project version, or `-PortableOnly` to build the ZIP without Inno Setup. Output is written to the ignored `artifacts\release` directory. Pushing a `v*` version tag runs `.github/workflows/release.yml`, builds both packages, and attaches them to a GitHub Release.

## Before submitting changes

- Create a focused branch for each change.
- Read the relevant source and existing UI patterns before editing.
- Keep changes precise and avoid unrelated cleanup or refactoring.
- Preserve WinForms and DPI-scaling behavior.
- Update directly related documentation and menu labels.
- Build the project after code changes.
- Run the smallest relevant test set when automated tests exist.
- Do not include generated build output, temporary files, personal settings, credentials, or user crossword data.

For repository-specific implementation conventions, read `AGENTS.md`.

## Coding conventions

- Use C# and the existing namespaces and class structure.
- Follow the formatting and naming used by nearby code.
- Prefer existing helpers and project patterns over duplicate logic.
- Keep UI handlers synchronized with `Form1.Designer.cs` menu items and controls.
- Use clear names for methods, variables, and controls.
- Add comments only for non-obvious behavior or Windows-specific constraints.
- Avoid hard-coded application versions; use assembly or application version metadata.
- Handle invalid input and file errors explicitly. Do not silently replace failures with success-shaped behavior.

## WinForms and UI changes

- Preserve the existing DPI-aware layout and scaling patterns.
- Test UI changes at normal and high-DPI display settings where practical.
- Ensure new controls have accurate labels and tooltips.
- Keep keyboard and mouse shortcuts consistent with the Help and Keyboard popups.
- Test menu, dialog, clipboard, file-picker, and close-cancel behavior when affected.

## User data and settings

Application-installed directories are not reliable writable locations.

- Keep packaged defaults in the application output directory.
- Store editable clue-reference data under Local AppData:
  `%LOCALAPPDATA%\Crossword Manager\CluesReference\clue reference.csv`
- On first use, copy the packaged default only when no per-user copy exists.
- Never overwrite an existing per-user clue-reference file during an application update.
- Preserve `Properties.Settings.Default` values across application updates through settings migration.
- Do not store personal crossword files or Local AppData settings in the repository.

## Documentation

Update documentation when behavior or workflows change:

- `README.md` for project overview, prerequisites, and installation.
- `USAGE.md` for current menus, workflows, and user-facing features.
- Inline tooltips and Help text for command-specific behavior.
- `AGENTS.md` for repository automation and implementation conventions.

Do not document placeholders or menu names that do not exist in the application.

## Testing

Before submitting, verify:

- The solution or project builds in the intended configuration.
- The changed workflow works in the actual WinForms application.
- Existing behavior is not unintentionally changed.
- File import, export, save, or settings operations preserve user data.
- OCR changes are tested with a representative image when possible.
- Debug and Release behavior is considered for version and build-specific changes.

Report the exact build configuration and validation commands in the pull request.

## Bug reports

Use the Bug Report issue template and include:

- Application or build version
- Windows version
- Exact reproduction steps
- Expected behavior
- Actual behavior
- Relevant screenshots or log information
- Whether the issue occurs with a sample puzzle or the user's data

Do not include personal crossword data or credentials unless they are specifically relevant and safe to share.

## Feature requests

Use the Feature Request issue template and include:

- The problem to solve
- The intended workflow
- Expected behavior
- Alternatives considered
- Any UI or compatibility constraints

## Pull requests

A pull request should:

1. Describe the problem and summarize the implementation.
2. Link the relevant issue when one exists.
3. List the files or workflows changed.
4. State build and test results.
5. Note any migration, settings, packaged-data, or documentation effects.
6. Include screenshots or short descriptions for visible UI changes.

Keep pull requests focused. Separate unrelated fixes into separate requests.

## Code of conduct

All participants are expected to follow the repository's Code of Conduct and communicate respectfully.
