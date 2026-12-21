; =====================================================================
;  OtoSis — Oto Servis Sistemi kurulum betiği (Inno Setup 6)
;
;  1) Visual Studio'da OtoServis.UI → Yayımla → "Kurulum" profili
;     (çıktı: kurulum\yayin\)
;  2) Bu dosyayı Inno Setup ile açıp Derle (Build → Compile)
;     (çıktı: kurulum\cikti\OtoSis-Kurulum-1.0.exe)
;
;  Güvenlik: geliştiricinin appsettings.Local.json dosyası (API anahtarı)
;  pakete KONMAZ. Kurulum sırasında isteğe bağlı olarak kullanıcının kendi
;  Gemini anahtarı sorulur ve %AppData%\OtoServisOtomasyonu klasörüne yazılır.
; =====================================================================

#define UygAdi       "OtoSis"
#define UygTamAdi    "OtoSis - Oto Servis Sistemi"
#define UygSurum     "1.0"
#define UygYayinci   "Mustafa Murat Hilaloğlu"
#define UygExe       "OtoServis.exe"

[Setup]
AppId={{6B2E1F7A-3C4D-4E8B-9A11-0F5C2D7E8B21}
AppName={#UygTamAdi}
AppVersion={#UygSurum}
AppVerName={#UygTamAdi} {#UygSurum}
AppPublisher={#UygYayinci}
AppPublisherURL=https://github.com/murathilaloglu/otoservisotomasyonu
DefaultDirName={autopf}\OtoSis
DefaultGroupName={#UygAdi}
DisableProgramGroupPage=yes
OutputDir=cikti
OutputBaseFilename=OtoSis-Kurulum-{#UygSurum}
SetupIconFile=..\src\OtoServis.UI\Kaynaklar\otosis.ico
UninstallDisplayIcon={app}\{#UygExe}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstüne kısayol oluştur"; GroupDescription: "Ek kısayollar:"
Name: "ornekveri"; Description: "Örnek verileri yükle (müşteri, araç, parça ve iş emirleri — sunum için önerilir)"; GroupDescription: "Veri:"

[Files]
Source: "yayin\*"; DestDir: "{app}"; Excludes: "appsettings.Local.json,*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\src\OtoServis.UI\appsettings.example.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "ornek-veri.yukle"; DestDir: "{app}"; Tasks: ornekveri; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#UygAdi}"; Filename: "{app}\{#UygExe}"
Name: "{autodesktop}\{#UygAdi}"; Filename: "{app}\{#UygExe}"; Tasks: masaustu

[Run]
Filename: "{app}\{#UygExe}"; Description: "OtoSis'i şimdi başlat"; Flags: nowait postinstall skipifsilent

[Code]
var
  AnahtarSayfasi: TInputQueryWizardPage;

{ SQL Server Express LocalDB kurulu mu? (OtoSis veritabanı için gerekli) }
function LocalDbKurulu(): Boolean;
var
  Surumler: TArrayOfString;
begin
  Result := RegGetSubkeyNames(HKLM64, 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions', Surumler)
            and (GetArrayLength(Surumler) > 0);
end;

procedure InitializeWizard();
begin
  AnahtarSayfasi := CreateInputQueryPage(wpSelectTasks,
    'Yapay Zekâ Ayarı',
    'Google Gemini API anahtarı (isteğe bağlı)',
    'Arıza ön teşhisi ve maliyet planı için Google AI Studio''dan (aistudio.google.com/apikey) ' +
    'ücretsiz alınan anahtarı yazın. Boş bırakırsanız uygulama yapay zekâ özelliği dışında normal çalışır; ' +
    'anahtarı daha sonra %AppData%\OtoServisOtomasyonu\appsettings.Local.json dosyasına ekleyebilirsiniz.');
  AnahtarSayfasi.Add('Gemini API anahtarı:', True);
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  if not LocalDbKurulu() then
    if MsgBox('Bu bilgisayarda SQL Server Express LocalDB bulunamadı.' + #13#10 +
              'OtoSis verilerini LocalDB üzerinde tutar; kurulumdan sonra Microsoft''un sitesinden ' +
              '"SQL Server Express LocalDB" kurmanız gerekir.' + #13#10#13#10 +
              'Kuruluma yine de devam edilsin mi?', mbConfirmation, MB_YESNO) = IDNO then
      Result := False;
end;

{ Anahtar girildiyse kullanıcının kendi ayar dosyasına yazılır (Program Files'a değil). }
procedure CurStepChanged(CurStep: TSetupStep);
var
  Klasor, Anahtar, Json: String;
begin
  if CurStep <> ssPostInstall then Exit;
  Anahtar := Trim(AnahtarSayfasi.Values[0]);
  if Anahtar = '' then Exit;

  Klasor := ExpandConstant('{userappdata}\OtoServisOtomasyonu');
  ForceDirectories(Klasor);
  if FileExists(Klasor + '\appsettings.Local.json') then Exit;   { mevcut ayarların üzerine yazılmaz }

  Json := '{' + #13#10 +
          '  "Gemini": {' + #13#10 +
          '    "ApiKey": "' + Anahtar + '",' + #13#10 +
          '    "Model": "gemini-flash-lite-latest"' + #13#10 +
          '  }' + #13#10 +
          '}';
  SaveStringToFile(Klasor + '\appsettings.Local.json', Json, False);
end;
