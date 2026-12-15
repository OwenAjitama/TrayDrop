[Setup]
AppId=Owenbigmilk.TrayDrop
AppName={code:ProductDisplayName}
AppVersion={#AppVersion}
VersionInfoProductName=TrayDrop
VersionInfoDescription=TrayDrop Setup
AppPublisher=Owen Junwei Wen
AppPublisherURL=https://github.com/Owenbigmilk/TrayDrop
AppUpdatesURL=https://github.com/Owenbigmilk/TrayDrop/releases/latest
DefaultDirName={localappdata}\Programs\TrayDrop
DefaultGroupName=TrayDrop
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
MinVersion=10.0.17763
#if AppArch == "x64"
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#elif AppArch == "arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#else
ArchitecturesAllowed=x86compatible
#endif
OutputDir={#OutputPath}
OutputBaseFilename=TrayDrop-{#AppVersion}-windows-{#AppArch}-setup
SetupIconFile=..\Assets\FileTray.ico
UninstallDisplayIcon={app}\TrayDrop.exe
WizardStyle=modern
Compression=lzma2/fast
SolidCompression=yes
CloseApplicationsFilter=TrayDrop.exe
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "simplifiedchinese"; MessagesFile: "languages\ChineseSimplified.isl"
Name: "traditionalchinese"; MessagesFile: "languages\ChineseTraditional.isl"
Name: "german"; MessagesFile: "compiler:Languages\German.isl"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "ukrainian"; MessagesFile: "compiler:Languages\Ukrainian.isl"
Name: "korean"; MessagesFile: "compiler:Languages\Korean.isl"
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"
Name: "dutch"; MessagesFile: "compiler:Languages\Dutch.isl"
Name: "polish"; MessagesFile: "compiler:Languages\Polish.isl"
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "indonesian"; MessagesFile: "languages\Indonesian.isl"
Name: "vietnamese"; MessagesFile: "languages\Vietnamese.isl"
Name: "thai"; MessagesFile: "languages\Thai.isl"
Name: "arabic"; MessagesFile: "compiler:Languages\Arabic.isl"
Name: "hindi"; MessagesFile: "languages\Hindi.islu"
Name: "bengali"; MessagesFile: "languages\Bengali.islu"

[Files]
Source: "{#PayloadPath}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\TrayDrop"; Filename: "{app}\TrayDrop.exe"

[Run]
Filename: "{app}\TrayDrop.exe"; Description: "{cm:LaunchProgram,{code:ProductDisplayName}}"; Flags: nowait postinstall skipifsilent

[Code]
function GetUserDefaultGeoName(GeoName: String; Count: Integer): Integer;
  external 'GetUserDefaultGeoName@kernel32.dll stdcall';

function ProductDisplayName(Param: String): String;
var
  Region: String;
  Count: Integer;
begin
  Result := 'TrayDrop';
  SetLength(Region, 8);
  Count := GetUserDefaultGeoName(Region, Length(Region));
  if (Count = 3) and (CompareText(Copy(Region, 1, 2), 'CN') = 0) then
    Result := Result + ' ' + #$6682 + #$5BC4;
end;
