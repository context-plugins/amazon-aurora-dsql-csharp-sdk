using System.Net.Http;

namespace AmazonAuroraDsql.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
