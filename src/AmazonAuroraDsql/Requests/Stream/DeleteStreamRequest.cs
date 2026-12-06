namespace AmazonAuroraDsql.Requests.Stream;

/// <summary>
/// The inputs of the DeleteStream operation.
/// </summary>
public sealed record DeleteStreamRequest
{
    /// <summary>
    /// The ID of the cluster containing the stream to delete.
    /// </summary>
    public required string ClusterIdentifier { get; init; }

    /// <summary>
    /// The ID of the stream to delete.
    /// </summary>
    public required string StreamIdentifier { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. Idempotency ensures that an API request completes only once. With an idempotent request, if the original request completes successfully, the subsequent retries with the same client token return the result from the original successful request and they have no additional effect. If you don't specify a client token, the Amazon Web Services SDK automatically generates one.
    /// </summary>
    public string? ClientToken { get; init; }
}
