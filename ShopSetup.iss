[Setup]
AppId=ShopDesktop-StudentLab12
AppName=Shop Desktop
AppVersion=1.0.0
DefaultDirName={localappdata}\Programs\Shop Desktop
DefaultGroupName=Shop Desktop
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
OutputDir=dist
OutputBaseFilename=ShopDesktop-1.0.0-Setup
Compression=lzma2
SolidCompression=yes
UninstallDisplayIcon={app}\Shop.Desktop.exe

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Files]
Source: "publish\desktop\*"; DestDir: "{app}"; Flags: recursesubdirs

[Icons]
Name: "{group}\Shop Desktop"; Filename: "{app}\Shop.Desktop.exe"
Name: "{autodesktop}\Shop Desktop"; Filename: "{app}\Shop.Desktop.exe"