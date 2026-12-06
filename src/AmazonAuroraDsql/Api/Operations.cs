using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonAuroraDsql.Core;
using AmazonAuroraDsql.Core.Exceptions;
using AmazonAuroraDsql.Core.Models;
using AmazonAuroraDsql.Core.Request;
using AmazonAuroraDsql.Core.Response;
using AmazonAuroraDsql.Errors;
using AmazonAuroraDsql.Models;
using AmazonAuroraDsql.Requests.Operations;

namespace AmazonAuroraDsql.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Vpc Endpoint Service Name
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetVpcEndpointServiceNameOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVpcEndpointServiceNameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the VPC endpoint service name.
    /// </remarks>
    public Task<GetVpcEndpointServiceNameOutput> GetVpcEndpointServiceName(GetVpcEndpointServiceNameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{identifier}/vpc-endpoint-service-name"),
            [new TemplateParam("identifier", request.Identifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetVpcEndpointServiceNameOutput>(),
            GetVpcEndpointServiceNameError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
