using AmazonAuroraDsql.Core;
using AmazonAuroraDsql.Core.Authentication;
using AmazonAuroraDsql.Core.Authentication.ApiKey;

namespace AmazonAuroraDsql;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonAuroraDsqlClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_AURORA_DSQL_SIGV4"));
    }
}
