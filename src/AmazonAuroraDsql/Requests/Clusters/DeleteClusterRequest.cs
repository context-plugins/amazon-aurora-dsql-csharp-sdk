namespace AmazonAuroraDsql.Requests.Clusters;

/// <summary>
/// The inputs of the DeleteCluster operation.
/// </summary>
public sealed record DeleteClusterRequest
{
    /// <summary>
    /// The ID of the cluster to delete.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. Idempotency ensures that an API request completes only once. With an idempotent request, if the original request completes successfully. The subsequent retries with the same client token return the result from the original successful request and they have no additional effect. If you don't specify a client token, the Amazon Web Services SDK automatically generates one.
    /// </summary>
    public string? ClientToken { get; init; }
}
