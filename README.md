# Postgres Runtime Patcher

Runtime SQL compatibility patcher for TShock PostgreSQL servers.

It patches `NpgsqlCommand` execution and rewrites known SQL fragments that break on PostgreSQL without replacing the server build.

Drop this DLLs in ServerPlugin folder:

[PostgresRuntimePatcher.dll](https://github.com/magaflaca/PostgresRuntimePatcher/releases/download/1.0.1/PostgresRuntimePatcher.dll)

[0Harmony.dll](https://github.com/magaflaca/PostgresRuntimePatcher/releases/download/1.0.1/0Harmony.dll)

## Build

Copy these files into `libs/` from the target TShock server build:

```text
libs/OTAPI.dll
libs/TerrariaServer.dll
libs/TShockAPI.dll
```

Then build:

```powershell
./build.ps1
```

or:

```bash
./build.sh
```

## Install

Copy these files to `ServerPlugins/`:

```text
publish/PostgresRuntimePatcher.dll
publish/0Harmony.dll
```

## Developer

[@isawicca](mailto:isa@cenizalunar.com)
