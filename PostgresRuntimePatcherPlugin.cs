using System;
using System.Diagnostics;
using Terraria;
using TerrariaApi.Server;

namespace PostgresRuntimePatcher;

[ApiVersion(2, 1)]
public sealed class PostgresRuntimePatcherPlugin : TerrariaPlugin
{
    private NpgsqlCommandRuntimePatcher? patcher;

    public override string Name => "Postgres Runtime Patcher";

    public override Version Version => new(1, 0, 1);

    public override string Author => "@isawicca";

    public override string Description => "Runtime SQL compatibility patcher for TShock PostgreSQL servers.";

    public PostgresRuntimePatcherPlugin(Main game)
        : base(game)
    {
    }

    public override void Initialize()
    {
        try
        {
            this.patcher = new NpgsqlCommandRuntimePatcher();
            int patched = this.patcher.Apply();
            ServerApi.LogWriter.PluginWriteLine(this, $"PostgreSQL runtime patcher enabled. Patched {patched} Npgsql command method(s).", TraceLevel.Info);
        }
        catch (Exception ex)
        {
            ServerApi.LogWriter.PluginWriteLine(this, "PostgreSQL runtime patcher failed to initialize.", TraceLevel.Error);
            ServerApi.LogWriter.PluginWriteLine(this, ex.ToString(), TraceLevel.Error);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            try
            {
                this.patcher?.Dispose();
                ServerApi.LogWriter.PluginWriteLine(this, "PostgreSQL runtime patcher disabled.", TraceLevel.Info);
            }
            catch (Exception ex)
            {
                ServerApi.LogWriter.PluginWriteLine(this, ex.ToString(), TraceLevel.Error);
            }
        }

        base.Dispose(disposing);
    }
}
