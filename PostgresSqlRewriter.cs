using System;
using System.Data;
using System.Text.RegularExpressions;

namespace PostgresRuntimePatcher;

internal static class PostgresSqlRewriter
{
    private static readonly Regex BacktickIdentifierRegex = new("`([^`]+)`", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex BanLegacyTableProbeRegex = new(@"FROM\s+information_schema\.tables\s+WHERE\s+table_name\s*=\s*'Bans'", RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    private static readonly Regex BadBanReturningRegex = new(@"RETURNING\s+""Identifier""\s*;?", RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    public static bool IsPostgresConnection(IDbConnection? connection)
    {
        if (connection is null)
        {
            return false;
        }

        Type connectionType = connection.GetType();
        string fullName = connectionType.FullName ?? string.Empty;
        string assemblyName = connectionType.Assembly.GetName().Name ?? string.Empty;

        return fullName.StartsWith("Npgsql.", StringComparison.Ordinal) || assemblyName.Equals("Npgsql", StringComparison.OrdinalIgnoreCase);
    }

    public static string Rewrite(string sql)
    {
        string rewritten = BacktickIdentifierRegex.Replace(sql, match => QuotePostgresIdentifier(match.Groups[1].Value));
        rewritten = BadBanReturningRegex.Replace(rewritten, "RETURNING TicketNumber;");
        rewritten = BanLegacyTableProbeRegex.Replace(rewritten, "FROM information_schema.tables WHERE table_schema=current_schema() AND table_name ILIKE 'Bans'");
        return rewritten;
    }

    private static string QuotePostgresIdentifier(string identifier)
    {
        string escaped = identifier.Trim().ToLowerInvariant().Replace("\"", "\"\"");
        return $"\"{escaped}\"";
    }
}
