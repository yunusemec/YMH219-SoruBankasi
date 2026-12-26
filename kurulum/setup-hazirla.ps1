# Kurulum dosyasını hazırlar: kurulum\cikti\SoruBankasiKurulum.exe
# Gerekenler: .NET 10 SDK, DevExpress NuGet erişimi, Inno Setup 6
$ErrorActionPreference = 'Stop'
$kok = Split-Path $PSScriptRoot -Parent
$yayin = Join-Path $kok 'yayin'

if (Test-Path $yayin) { Remove-Item $yayin -Recurse -Force }

# .NET de pakete girer, kurulan bilgisayarda ayrıca .NET gerekmez
dotnet publish (Join-Path $kok 'src\SoruBankasi.Arayuz') -c Release -r win-x64 --self-contained true `
    -p:DebugType=none -o $yayin
if ($LASTEXITCODE -ne 0) { throw 'Yayınlama başarısız oldu.' }

$derleyici = @(
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $derleyici) { throw 'Inno Setup 6 bulunamadı: https://jrsoftware.org/isdl.php' }

& $derleyici (Join-Path $PSScriptRoot 'SoruBankasi.iss')
if ($LASTEXITCODE -ne 0) { throw 'Kurulum dosyası derlenemedi.' }
