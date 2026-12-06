#define AppName "SMARTBOOK HUB"
#define AppVersion "1.0.0.0"

[Setup]
AppId={{B26C9B06-7087-45C1-A5D8-3BFBA7D358F1}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=SMARTBOOK HUB Project Team
DefaultDirName={localappdata}\Programs\SMARTBOOK HUB
DefaultGroupName=SMARTBOOK HUB
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
UsePreviousAppDir=yes
OutputDir=bin\InstallerOutput
OutputBaseFilename=SmartBookHubSetup-1.0.0.0
SetupIconFile=assets\smartbookhub.ico
UninstallDisplayIcon={app}\SmartBookHub.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
Uninstallable=yes
CloseApplications=yes
CloseApplicationsFilter=SmartBookHub.exe

[Tasks]
Name: "desktopicon"; Description: "Buat pintasan Desktop"; GroupDescription: "Pintasan tambahan:"; Flags: unchecked

[Files]
Source: "bin\InstallerPayload\SmartBookHub.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\InstallerPayload\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\InstallerPayload\assets\fonts\Lora-Regular.ttf"; DestDir: "{app}\assets\fonts"; Flags: ignoreversion
Source: "bin\InstallerPayload\assets\fonts\Lora-Bold.ttf"; DestDir: "{app}\assets\fonts"; Flags: ignoreversion
Source: "bin\InstallerPayload\assets\fonts\Lora-Italic.ttf"; DestDir: "{app}\assets\fonts"; Flags: ignoreversion
Source: "bin\InstallerPayload\assets\fonts\Lora-BoldItalic.ttf"; DestDir: "{app}\assets\fonts"; Flags: ignoreversion
Source: "bin\InstallerPayload\assets\fonts\OFL.txt"; DestDir: "{app}\assets\fonts"; Flags: ignoreversion

[Icons]
Name: "{group}\SMARTBOOK HUB"; Filename: "{app}\SmartBookHub.exe"
Name: "{autodesktop}\SMARTBOOK HUB"; Filename: "{app}\SmartBookHub.exe"; Tasks: desktopicon
Name: "{group}\Uninstall SMARTBOOK HUB"; Filename: "{uninstallexe}"

[Run]
Filename: "{app}\SmartBookHub.exe"; Description: "Jalankan SMARTBOOK HUB"; Flags: postinstall nowait skipifsilent

[Code]
const
  NetFramework48Release = 528040;

function IsDotNet48Installed: Boolean;
var
  ReleaseValue: Cardinal;
begin
  Result := False;
  ReleaseValue := 0;
  if RegQueryDWordValue(HKLM32,
      'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full',
      'Release', ReleaseValue) and (ReleaseValue >= NetFramework48Release) then
    Result := True;

  if (not Result) and IsWin64 then
  begin
    ReleaseValue := 0;
    if RegQueryDWordValue(HKLM64,
        'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full',
        'Release', ReleaseValue) and (ReleaseValue >= NetFramework48Release) then
      Result := True;
  end;
end;

function IsLocalDbVersionInstalled(const VersionNumber: String): Boolean;
var
  KeyPath: String;
begin
  KeyPath := 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions\' +
    VersionNumber;
  Result := RegKeyExists(HKLM32, KeyPath);
  if (not Result) and IsWin64 then
    Result := RegKeyExists(HKLM64, KeyPath);
end;

function IsLocalDbInstalled: Boolean;
begin
  Result :=
    IsLocalDbVersionInstalled('11.0') or
    IsLocalDbVersionInstalled('12.0') or
    IsLocalDbVersionInstalled('13.0') or
    IsLocalDbVersionInstalled('14.0') or
    IsLocalDbVersionInstalled('15.0') or
    IsLocalDbVersionInstalled('16.0') or
    IsLocalDbVersionInstalled('17.0');
end;

function InitializeSetup: Boolean;
var
  MissingRequirements: String;
begin
  MissingRequirements := '';
  if not IsDotNet48Installed then
    MissingRequirements := MissingRequirements +
      '- .NET Framework 4.8 atau yang lebih baru' + #13#10;
  if not IsLocalDbInstalled then
    MissingRequirements := MissingRequirements +
      '- SQL Server Express LocalDB' + #13#10;

  Result := MissingRequirements = '';
  if not Result then
  begin
    MsgBox(
      'SMARTBOOK HUB belum dapat dipasang karena prasyarat berikut belum tersedia:' + #13#10 + #13#10 +
      MissingRequirements + #13#10 +
      'Pasang prasyarat secara manual dari sumber resmi, lalu jalankan installer kembali.' + #13#10 + #13#10 +
      '.NET Framework: https://dotnet.microsoft.com/download/dotnet-framework/net48' + #13#10 +
      'SQL Server LocalDB: https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb',
      mbError, MB_OK);
  end;
end;
