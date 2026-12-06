using System;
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
using AmazonAuroraDsql.Requests.Policy;

namespace AmazonAuroraDsql.Api;

public sealed class Policy
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Policy(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Cluster Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteClusterPolicyOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteClusterPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the resource-based policy attached to a cluster. This removes all access permissions defined by the policy, reverting to default access controls.
    /// </remarks>
    public Task<DeleteClusterPolicyOutput> DeleteClusterPolicy(DeleteClusterPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cluster/{identifier}/policy"),
            [new TemplateParam("identifier", request.Identifier)],
            [
                new Param("expected-policy-version", request.ExpectedPolicyVersion),
                new Param("client-token", request.ClientToken),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteClusterPolicyOutput>(),
            DeleteClusterPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cluster Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClusterPolicyOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetClusterPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the resource-based policy document attached to a cluster. This policy defines the access permissions and conditions for the cluster.
    /// </remarks>
    public Task<GetClusterPolicyOutput> GetClusterPolicy(GetClusterPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cluster/{identifier}/policy"),
            [new TemplateParam("identifier", request.Identifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClusterPolicyOutput>(),
            GetClusterPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Cluster Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutClusterPolicyOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutClusterPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Attaches a resource-based policy to a cluster. This policy defines access permissions and conditions for the cluster, allowing you to control which principals can perform actions on the cluster.
    /// </remarks>
    public Task<PutClusterPolicyOutput> PutClusterPolicy(PutClusterPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cluster/{identifier}/policy"),
            [new TemplateParam("identifier", request.Identifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutClusterPolicyOutput>(),
            PutClusterPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
