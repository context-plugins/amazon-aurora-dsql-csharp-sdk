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
using AmazonAuroraDsql.Requests.Stream;

namespace AmazonAuroraDsql.Api;

public sealed class Stream
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Stream(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateStreamOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new change data capture (CDC) stream for a cluster. The stream captures database changes and delivers them to the specified target destination. Required permissions dsql:CreateStream Permission to create a new stream. Resources: arn:aws:dsql:region:account-id:cluster/cluster-id iam:PassRole Permission to pass the IAM role specified in the target definition to the service. Resources: ARN of the IAM role specified in targetDefinition.kinesis.roleArn kms:Decrypt Required when the cluster uses a customer managed KMS key (CMK). Permission to decrypt data using the cluster's CMK. Resources: ARN of the KMS key used by the cluster
    /// </remarks>
    public Task<CreateStreamOutput> CreateStream(CreateStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/stream/{clusterIdentifier}"),
            [new TemplateParam("clusterIdentifier", request.ClusterIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateStreamOutput>(),
            CreateStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteStreamOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a stream from a cluster.
    /// </remarks>
    public Task<DeleteStreamOutput> DeleteStream(DeleteStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/stream/{clusterIdentifier}/{streamIdentifier}"),
            [
                new TemplateParam("clusterIdentifier", request.ClusterIdentifier),
                new TemplateParam("streamIdentifier", request.StreamIdentifier),
            ],
            [new Param("client-token", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteStreamOutput>(),
            DeleteStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStreamOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a stream.
    /// </remarks>
    public Task<GetStreamOutput> GetStream(GetStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/stream/{clusterIdentifier}/{streamIdentifier}"),
            [
                new TemplateParam("clusterIdentifier", request.ClusterIdentifier),
                new TemplateParam("streamIdentifier", request.StreamIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStreamOutput>(),
            GetStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Streams
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListStreamsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListStreamsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a list of streams for a cluster.
    /// </remarks>
    public Task<ListStreamsOutput> ListStreams(ListStreamsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/stream/{clusterIdentifier}"),
            [new TemplateParam("clusterIdentifier", request.ClusterIdentifier)],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStreamsOutput>(),
            ListStreamsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
