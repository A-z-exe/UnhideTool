#Requires -Version 5.1
<#
    Builds UnhideTool.exe with the .NET Framework compiler that ships with
    every Windows installation (no SDK, NuGet or internet access required).

    Usage:
        powershell -ExecutionPolicy Bypass -File .\build.ps1
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$srcDir = Join-Path $root 'src'
$assets = Join-Path $root 'assets'
$dist = Join-Path $root 'dist'

function Find-Csc {
    $candidates = @(
        (Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'),
        (Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe')
    )
    foreach ($c in $candidates) { if (Test-Path $c) { return $c } }
    throw 'Could not find csc.exe (.NET Framework 4.x). Is .NET Framework installed?'
}

$csc = Find-Csc
Write-Host "Compiler : $csc"

$sources = @(Get-ChildItem -Path $srcDir -Filter '*.cs' | Sort-Object Name | ForEach-Object { $_.FullName })
if ($sources.Count -eq 0) { throw "No C# sources found in $srcDir" }

New-Item -ItemType Directory -Path $dist -Force | Out-Null
$out = Join-Path $dist 'UnhideTool.exe'
if (Test-Path $out) { Remove-Item $out -Force }

$cscArgs = @(
    '/nologo',
    '/target:winexe',
    '/optimize+',
    '/codepage:65001',
    '/warn:4',
    "/out:$out",
    "/win32icon:$(Join-Path $assets 'UnhideTool.ico')",
    "/win32manifest:$(Join-Path $srcDir 'app.manifest')",
    "/resource:$(Join-Path $assets 'UnhideTool.ico'),UnhideTool.ico",
    '/reference:System.dll',
    '/reference:System.Core.dll',
    '/reference:System.Drawing.dll',
    '/reference:System.Windows.Forms.dll'
) + $sources

Write-Host "Building : $($sources.Count) source files"
& $csc $cscArgs
if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }

$file = Get-Item $out
$hash = (Get-FileHash $out -Algorithm SHA256).Hash
Write-Host ''
Write-Host "Output   : $($file.FullName)"
Write-Host ("Size     : {0:N0} bytes" -f $file.Length)
Write-Host "SHA256   : $hash"
