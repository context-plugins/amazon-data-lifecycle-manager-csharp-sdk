using AmazonDataLifecycleManager.Core;
using AmazonDataLifecycleManager.Core.Authentication;
using AmazonDataLifecycleManager.Core.Authentication.ApiKey;

namespace AmazonDataLifecycleManager;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDataLifecycleManagerClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DATA_LIFECYCLE_MANAGER_SIGV4"));
    }
}
