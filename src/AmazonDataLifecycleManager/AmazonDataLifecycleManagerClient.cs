using System.Net.Http;
using AmazonDataLifecycleManager.Api;
using AmazonDataLifecycleManager.Core;
using AmazonDataLifecycleManager.Core.Configuration;
using AmazonDataLifecycleManager.Core.Logging;
using AmazonDataLifecycleManager.Core.Models;

namespace AmazonDataLifecycleManager;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Data Lifecycle Manager. 5 operation(s).
/// </summary>
public sealed class AmazonDataLifecycleManagerClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDataLifecycleManagerClient(HttpClient httpClient, AmazonDataLifecycleManagerClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDataLifecycleManagerClient/2018-01-12 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-01-12"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DATA_LIFECYCLE_MANAGER_LOG"),
            "AmazonDataLifecycleManagerClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public LifecyclePolicies LifecyclePolicies => field ??= new LifecyclePolicies(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
