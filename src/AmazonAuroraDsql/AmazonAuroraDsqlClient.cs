using System.Net.Http;
using AmazonAuroraDsql.Api;
using AmazonAuroraDsql.Core;
using AmazonAuroraDsql.Core.Configuration;
using AmazonAuroraDsql.Core.Logging;
using AmazonAuroraDsql.Core.Models;

namespace AmazonAuroraDsql;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Aurora DSQL. 8 operation(s).
/// </summary>
public sealed class AmazonAuroraDsqlClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonAuroraDsqlClient(HttpClient httpClient, AmazonAuroraDsqlClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonAuroraDsqlClient/2018-05-10 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-05-10"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_AURORA_DSQL_LOG"),
            "AmazonAuroraDsqlClient",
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

    public Clusters Clusters => field ??= new Clusters(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Policy Policy => field ??= new Policy(_rawClient, _server, _auth);

    public Stream Stream => field ??= new Stream(_rawClient, _server, _auth);
}
