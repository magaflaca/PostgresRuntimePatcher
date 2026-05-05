$ErrorActionPreference = 'Stop'

if (-not (Test-Path '.\PostgresRuntimePatcher.csproj')) {
  throw 'Run this script from the PostgresRuntimePatcher project directory.'
}

dotnet restore .\PostgresRuntimePatcher.csproj
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet publish .\PostgresRuntimePatcher.csproj -c Release -f net9.0 -o .\publish
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host ''
Write-Host 'Copy these files to ServerPlugins:'
Write-Host '  .\publish\PostgresRuntimePatcher.dll'
Write-Host '  .\publish\0Harmony.dll'