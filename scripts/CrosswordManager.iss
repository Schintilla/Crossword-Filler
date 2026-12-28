#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#ifndef PublishDir
  #define PublishDir "publish"
#endif

[Setup]
AppId={{7EF47C59-15DB-4C8D-8F2C-6F751539AB6C}
AppName=Crossword Manager
AppVersion={#AppVersion}
AppPublisher=Schintilla
DefaultDirName={localappdata}\Programs\Crossword Manager
DefaultGroupName=Crossword Manager
PrivilegesRequired=lowest
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
UninstallDisplayName=Crossword Manager
UninstallDisplayIcon={app}\Crossword Manager.exe
OutputBaseFilename=CrosswordManager-Setup-{#AppVersion}-win-x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\Crossword Manager"; Filename: "{app}\Crossword Manager.exe"
Name: "{autodesktop}\Crossword Manager"; Filename: "{app}\Crossword Manager.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Crossword Manager.exe"; Description: "Launch Crossword Manager"; Flags: postinstall nowait skipifsilent
