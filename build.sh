#!/usr/bin/env bash
set -euo pipefail

dotnet restore ./PostgresRuntimePatcher.csproj
dotnet publish ./PostgresRuntimePatcher.csproj -c Release -f net9.0 -o ./publish

echo "Copy these files to ServerPlugins:"
echo "  ./publish/PostgresRuntimePatcher.dll"
echo "  ./publish/0Harmony.dll"
