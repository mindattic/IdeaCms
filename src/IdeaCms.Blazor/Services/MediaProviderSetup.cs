using Microsoft.EntityFrameworkCore;
using MindAttic.Storage;

namespace IdeaCms.Blazor.Services;

/// <summary>
/// Chooses the media backing store from configuration (M.IDEA-§4.11): local disk through MindAttic.Storage. The page-facing contract is
/// <c>/_media/{uid}</c> whichever provider wins, so switching stores never touches page markup.
/// </summary>
public static class MediaProviderSetup
{
    public const string DefaultProvider = "local";

    /// <summary>
    /// Points the local store registered by <c>AddIdeaCms</c> at the media root. Fails closed on any
    /// provider but <c>local</c> (Azure Blob is gone, IDEA-T213) rather than silently falling back to disk.
    /// </summary>
    public static IServiceCollection AddConfiguredMediaStore<TContext>(
        this IServiceCollection services,
        IConfiguration configuration,
        string mediaRoot)
        where TContext : DbContext
    {
        var provider = configuration["Media:Provider"] ?? DefaultProvider;

        if (string.Equals(provider, DefaultProvider, StringComparison.OrdinalIgnoreCase))
        {
            services.Configure<MediaStoreOptions>(o => o.MediaRoot = mediaRoot);
            return services;
        }

        throw new InvalidOperationException(
            $"Media:Provider must be 'local', not '{provider}'.");
    }
}
