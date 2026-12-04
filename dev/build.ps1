param([switch]$Test)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$output = Join-Path $root 'build'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    throw 'The .NET Framework 4.x C# compiler was not found.'
}

New-Item -ItemType Directory -Force -Path $output | Out-Null
$state = Join-Path $root 'src/ModifierState.cs'
if ($Test) {
    $testExe = Join-Path $output 'ModifierStateTests.exe'
    & $compiler /nologo /warnaserror /codepage:65001 "/out:$testExe" /r:System.Drawing.dll $state (Join-Path $root 'src/OverlayLayout.cs') (Join-Path $root 'tests/ModifierStateTests.cs')
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    & $testExe
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
else {
    $app = Join-Path $output 'Dota2Utils.exe'
    $sources = Get-ChildItem -LiteralPath (Join-Path $root 'src') -Filter '*.cs' -File
    & $compiler /nologo /warnaserror /codepage:65001 /target:winexe "/out:$app" /r:System.Windows.Forms.dll /r:System.Drawing.dll $sources.FullName
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    Write-Output $app
}
