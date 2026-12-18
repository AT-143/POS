; Build with Inno Setup 6+ (https://jrsoftware.org/isinfo.php)
; From repo: .\scripts\build-windows-installer.ps1

#define AppName "Chittibabu POS"
#define AppVersion "1.0.0"
#define AppPublisher "Chittibabu Kodi Pulav"
#define AppSupportURL "https://chittibabu.in"
#define BundleDir "..\\publish\\desktop-bundle"
#define AppExe "RestaurantPOS.Desktop.exe"

[Setup]
AppId={{A7B4E2F1-9C3D-4E5F-8A1B-2D6E9F0C4B8A}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
; Start menu folder + optional desktop shortcut (see [Icons])
DisableProgramGroupPage=yes
UninstallDisplayName={#AppName}
OutputDir=..\publish
OutputBaseFilename=ChittibabuPOS-Setup-{#AppVersion}-win-x64
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
UninstallDisplayIcon={app}\{#AppExe}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Shortcuts:"

[Files]
Source: "{#BundleDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"; Comment: "Chittibabu counter billing"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon; Comment: "Chittibabu counter billing"

[Run]
Filename: "{app}\{#AppExe}"; Description: "Launch {#AppName}"; Flags: nowait postinstall skipifsilent