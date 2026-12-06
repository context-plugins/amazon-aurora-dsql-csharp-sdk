namespace AmazonAuroraDsql.Requests.Clusters;

/// <summary>
/// The inputs of the GetCluster operation.
/// </summary>
public sealed record GetClusterRequest
{
    /// <summary>
    /// The ID of the cluster to retrieve.
    /// </summary>
    public required string Identifier { get; init; }
}
