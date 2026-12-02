using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace IdeaCms.Core.Data;

/// <summary>
/// Design-time factory for <c>dotnet ef</c> (migrations). Uses <c>ConnectionStrings__IdeaCms</c> when set,
/// else the shared development database; the runtime connection is supplied via DI/Vault.
/// </summary>
public sealed class CmsDbContextFactory : IDesignTimeDbContextFactory<CmsDbContext>
{
    /// <summary>
    /// The development database: <c>IdeaCmsDev</c> on the developer's own local SQL Server. Used only when
    /// no <c>ConnectionStrings:IdeaCms</c> is configured; the deployed sites always set their own.
    /// </summary>
    public const string DevelopmentConnectionString =
        "Server=(localdb)\\MSSQLLocalDB;Database=IdeaCmsDev;Integrated Security=True;TrustServerCertificate=True;" +
        "Encrypt=False;MultipleActiveResultSets=True;Connect Timeout=60;";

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
