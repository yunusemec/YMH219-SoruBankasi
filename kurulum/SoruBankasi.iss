; Soru Bankası kurulum programı (Inno Setup 6)
; Önce setup-hazirla.ps1 çalışır: uygulamayı yayin klasörüne hazırlar, sonra bu dosyayı derler.

#define Ad "Soru Bankası"
#define Surum "1.0.0"
#define Program "SoruBankasi.exe"

[Setup]
AppId={{58FB8147-C410-4EB8-9008-DD23DDF668BD}
AppName={#Ad}
AppVersion={#Surum}
AppVerName={#Ad} {#Surum}
AppPublisher=Yunus Emeç
VersionInfoVersion={#Surum}
DefaultDirName={autopf}\SoruBankasi
DefaultGroupName={#Ad}
DisableProgramGroupPage=yes
; Yönetici parolası istemeden, yalnızca bu kullanıcı için kurulur
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=cikti
OutputBaseFilename=SoruBankasiKurulum
SetupIconFile=..\src\SoruBankasi.Arayuz\Kaynaklar\uygulama.ico
UninstallDisplayIcon={app}\{#Program}
UninstallDisplayName={#Ad}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
WizardImageFile=gorsel-buyuk.png
WizardSmallImageFile=gorsel-kucuk.png

[Languages]
Name: "turkce"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\yayin\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{autoprograms}\{#Ad}"; Filename: "{app}\{#Program}"
Name: "{autodesktop}\{#Ad}"; Filename: "{app}\{#Program}"; Tasks: masaustu

[Run]
Filename: "{app}\{#Program}"; Description: "{cm:LaunchProgram,{#Ad}}"; Flags: nowait postinstall skipifsilent
