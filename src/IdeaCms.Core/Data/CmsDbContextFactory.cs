using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MindAttic.Vault.Databases;

namespace IdeaCms.Core.Data;

/// <summary>
/// Design-time factory for <c>dotnet ef</c> (migrations), and the home of IdeaCms' default connection strings
/// (IDEA-T223). Both databases live on the SQL Server on mindattic-01 and come from the MindAttic Vault Databases
/// entries <see cref="ProductionEntry"/> and <see cref="DevelopmentEntry"/>
/// (<c>%APPDATA%\MindAttic\Databases\providers.json</c>, the password sealed in the entry's <c>passwordFile</c>).
/// There is no LocalDB fallback any more: a missing entry throws, naming it. <c>ConnectionStrings__IdeaCms</c>
/// still wins over both when set.
/// </summary>
public sealed class CmsDbContextFactory : IDesignTimeDbContextFactory<CmsDbContext>
{
    /// <summary>The Vault Databases entry of the production database (a non-Development run).</summary>
    public const string ProductionEntry = "IdeaCms";

    /// <summary>The Vault Databases entry of the development database (Development runs, <c>dotnet ef</c>).</summary>
    public const string DevelopmentEntry = "IdeaCmsDev";

    private const string ApplicationName = "IdeaCms";

    /// <summary>The development database, <c>IdeaCmsDev</c> on mindattic-01, from its Vault Databases entry.</summary>
    public static string DevelopmentConnectionString => FromVault(DevelopmentEntry);

    /// <summary>
    /// The connection string of the Vault Databases entry <paramref name="entry"/>, with MARS on.
    /// </summary>
    /// <exception cref="InvalidOperationException">The Vault has no such entry.</exception>
    public static string FromVault(string entry)
    {
        var resolved = DatabaseRegistry.Default.Resolve(entry, ApplicationName);
        if (string.IsNullOrWhiteSpace(resolved))
            throw new InvalidOperationException(
                $"No connection string for IdeaCms' '{entry}' database: add the Databases entry '{entry}' to the MindAttic Vault " +
                "(%APPDATA%\\MindAttic\\Databases\\providers.json, server mindattic-01) or set ConnectionStrings__IdeaCms.");
        return resolved.TrimEnd(';') + ";MultipleActiveResultSets=True;";
    }

    public CmsDbContext CreateDbContext(string[] args)
    {
        var conn = Environment.GetEnvironmentVariable("ConnectionStrings__IdeaCms")
                   ?? DevelopmentConnectionString;
        var options = new DbContextOptionsBuilder<CmsDbContext>()
            .UseSqlServer(conn)
            .Options;
        return new CmsDbContext(options);
    }
}
