; Inno Setup script. Build with build-installer.cmd (needs Inno Setup 6: https://jrsoftware.org/isinfo.php)

#define AppName "Williams Graphics Sprite Editor"
#define AppPublisher "Scott Tunstall"
#define AppExe "WmsGfxSpriteEditor.exe"

; The .NET version the app needs. Must match TargetFramework in WmsGfxSpriteEditor.csproj.
#define DotNetMajorVersion "10"

; The version comes from the published app, so it only needs changing in WmsGfxSpriteEditor.csproj.
#define PublishedExe AddBackslash(SourcePath) + "obj\publish\" + AppExe
#if !FileExists(PublishedExe)
  #error The app has not been published. Run build-installer.cmd instead of compiling this script directly.
#endif
#define VersionMajor
#define VersionMinor
#define VersionRevision
#define VersionBuild
#expr GetVersionComponents(PublishedExe, VersionMajor, VersionMinor, VersionRevision, VersionBuild)
#define AppVersion Str(VersionMajor) + "." + Str(VersionMinor) + "." + Str(VersionRevision)

[Setup]
AppId={{51608157-0C9C-4DA8-8AC3-759483B0726E}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableDirPage=no
UninstallDisplayIcon={app}\{#AppExe}
SetupIconFile=..\WmsGfxSpriteEditor\hulk-fancy.ico
OutputDir=bin
OutputBaseFilename=WmsGfxSpriteEditor.Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; Flags: unchecked

; Only shown if .NET is missing
Name: "dotnet"; Description: "Download and install the .&NET {#DotNetMajorVersion} Desktop Runtime (x86) from Microsoft"; GroupDescription: "{#AppName} needs .NET, which was not found on this PC:"; Check: not IsDotNetInstalled

[InstallDelete]
; Version 1.0 came with its own copy of .NET. If those files are left behind, the app tries to use them and won't start.
#define OldFile
#define OldFiles
#sub EmitOldFile
  #expr OldFile = Trim(FileRead(OldFiles))
  #if OldFile != ""
Type: files; Name: "{app}\{#OldFile}"; Check: IsReplacingBundledDotNet
  #endif
#endsub
#for {OldFiles = FileOpen(AddBackslash(SourcePath) + "bundled-dotnet-files.txt"); !FileEof(OldFiles); 0} EmitOldFile
#expr FileClose(OldFiles)
Type: dirifempty; Name: "{app}\cs"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\de"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\es"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\fr"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\it"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\ja"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\ko"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\pl"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\pt-BR"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\ru"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\tr"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\zh-Hans"; Check: IsReplacingBundledDotNet
Type: dirifempty; Name: "{app}\zh-Hant"; Check: IsReplacingBundledDotNet

[Files]
Source: "obj\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "Launch {#AppName}"; Flags: nowait postinstall skipifsilent; Check: IsDotNetInstalled

[Code]
var
  DotNetDownloadPage: TDownloadWizardPage;
  DotNetNeedsRestart: Boolean;
  ReplacingBundledDotNet: Boolean;

// The app is 32-bit, so it needs the x86 runtime even on 64-bit Windows.
function IsDotNetInstalled: Boolean;
var
  DotNetDir: String;
  FindRec: TFindRec;
begin
  Result := False;

  if not RegQueryStringValue(HKLM32, 'SOFTWARE\dotnet\Setup\InstalledVersions\x86', 'InstallLocation', DotNetDir) then
    DotNetDir := ExpandConstant('{commonpf32}\dotnet');

  if FindFirst(AddBackslash(DotNetDir) + 'shared\Microsoft.WindowsDesktop.App\{#DotNetMajorVersion}.*', FindRec) then
  try
    repeat
      // A hyphen means a preview version, which the app won't run on.
      if (FindRec.Attributes and FILE_ATTRIBUTE_DIRECTORY <> 0) and (Pos('-', FindRec.Name) = 0) then
        Result := True;
    until Result or not FindNext(FindRec);
  finally
    FindClose(FindRec);
  end;
end;

function IsReplacingBundledDotNet: Boolean;
begin
  Result := ReplacingBundledDotNet;
end;

procedure InitializeWizard;
begin
  DotNetDownloadPage := CreateDownloadPage('Downloading .NET', 'Please wait while Setup downloads the .NET {#DotNetMajorVersion} Desktop Runtime from Microsoft.', nil);
end;

function DownloadDotNet: Boolean;
begin
  Result := False;

  DotNetDownloadPage.Clear;
  // This link always gives the latest update of this .NET version, so there is no fixed checksum to compare with.
  DotNetDownloadPage.Add('https://aka.ms/dotnet/{#DotNetMajorVersion}.0/windowsdesktop-runtime-win-x86.exe', 'dotnet-runtime.exe', '');
  DotNetDownloadPage.Show;
  try
    try
      DotNetDownloadPage.Download;
      Result := True;
    except
      Log('.NET download failed: ' + GetExceptionMessage);
      if not DotNetDownloadPage.AbortedByUser then
        SuppressibleMsgBox('.NET could not be downloaded.' + #13#10#13#10 + AddPeriod(GetExceptionMessage) + #13#10#13#10 +
          'Click Install to try again, or go back and untick .NET to install without it.', mbError, MB_OK, IDOK);
    end;
  finally
    DotNetDownloadPage.Hide;
  end;
end;

function InstallDotNet: Boolean;
var
  Parameters: String;
  ResultCode: Integer;
begin
  Parameters := '/install /passive /norestart';
  if WizardSilent then
    Parameters := '/install /quiet /norestart';

  if not ShellExec('', ExpandConstant('{tmp}\dotnet-runtime.exe'), Parameters, '', SW_SHOWNORMAL, ewWaitUntilTerminated, ResultCode) then
    Log('.NET installer could not be started: ' + SysErrorMessage(ResultCode))
  else begin
    Log(Format('.NET installer exit code: %d', [ResultCode]));
    // 3010 means it worked, but Windows needs to restart
    DotNetNeedsRestart := ResultCode = 3010;
  end;

  Result := IsDotNetInstalled;
  if not Result then
    SuppressibleMsgBox('.NET was not installed.' + #13#10#13#10 +
      'Click Install to try again, or go back and untick .NET to install without it.', mbError, MB_OK, IDOK);
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;

  if (CurPageID = wpReady) and WizardIsTaskSelected('dotnet') and not IsDotNetInstalled then
    Result := DownloadDotNet and InstallDotNet;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  // Checked once, before anything is deleted. Looks for the app too, in case another program's folder was picked.
  if CurStep = ssInstall then
    ReplacingBundledDotNet := FileExists(ExpandConstant('{app}\{#AppExe}')) and FileExists(ExpandConstant('{app}\hostfxr.dll'));
end;

function NeedRestart: Boolean;
begin
  Result := DotNetNeedsRestart;
end;
