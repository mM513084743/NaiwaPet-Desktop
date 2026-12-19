param([switch]$Test)

$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
$fx = Join-Path $env:windir 'Microsoft.NET\Framework64\v4.0.30319'
$csc = Join-Path $fx 'csc.exe'
if (!(Test-Path -LiteralPath $csc)) { throw 'Windows .NET Framework 4.x (x64) is required.' }
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
New-Item -ItemType Directory -Path build,dist -Force | Out-Null
$frames = @(Get-ChildItem -LiteralPath assets\laugh -File -Filter '*.png' |
    Where-Object Name -match '^[0-9]{4}\.png$' | Sort-Object Name)
if (!$frames.Count) { throw 'No animation frames in assets/laugh' }
$pack = Join-Path $PSScriptRoot 'build\laugh.zip'
$stream = [IO.File]::Open($pack, [IO.FileMode]::Create)
try {
    $zip = [IO.Compression.ZipArchive]::new($stream, [IO.Compression.ZipArchiveMode]::Create)
    try {
        $idle = Get-Item -LiteralPath assets\laugh\idle.png
        for ($i=-1; $i -lt $frames.Count; $i++) {
            $file = if ($i -lt 0) { $idle } else { $frames[$i] }
            if ($i -ge 0 -and $file.Name -ne ('{0:0000}.png' -f $i)) { throw "Missing animation frame $i" }
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$file.FullName,$file.Name,[IO.Compression.CompressionLevel]::NoCompression) | Out-Null
        }
    } finally { $zip.Dispose() }
} finally { $stream.Dispose() }

$options = @('/nologo','/codepage:65001','/optimize+','/platform:x64',"/lib:$fx\WPF",
    '/r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll',
    '/r:System.Windows.Forms.dll,System.Drawing.dll,System.Web.Extensions.dll,System.IO.Compression.dll',
    '/resource:src\Theme.xaml,Theme.xaml','/resource:build\laugh.zip,MilkFrog.Laugh','/win32icon:src\naiwa.ico')
foreach ($key in @('angel','baby','chicken','dog','egg','mouse')) {
    $options += "/resource:assets\forms\$key.png,MilkFrog.Forms.$key"
}
foreach ($group in @('common','chicken','mouse','summon')) {
    foreach ($file in Get-ChildItem -LiteralPath "assets\audio\$group" -Filter '*.wav' -File) {
        $options += "/resource:$($file.FullName),MilkFrog.Library.$group.$($file.Name)"
    }
}
if (!(Test-Path -LiteralPath 'assets\audio\common\捧腹大笑.wav')) { throw 'Missing laugh audio' }
$sources = (Get-ChildItem -LiteralPath src -Filter '*.cs' -File).FullName
if ($Test) {
    & $csc @options /target:exe /out:build\Check.exe /main:Check @sources tests\Check.cs
    if ($LASTEXITCODE) { throw 'Test compilation failed' }
    & .\build\Check.exe
    if ($LASTEXITCODE) { throw 'Pet checks failed' }
}
& $csc @options /target:winexe /out:dist\奶蛙互动版.exe @sources
if ($LASTEXITCODE) { throw 'Build failed' }
Get-Item -LiteralPath dist\奶蛙互动版.exe | Select-Object FullName,Length
