using AmazonAuroraDsql.Models;

namespace AmazonAuroraDsql.Requests.Clusters;

/// <summary>
/// The inputs of the UpdateCluster operation.
/// </summary>
public sealed record UpdateClusterRequest
{
    /// <summary>
    /// The ID of the cluster you want to update.
    /// </summary>
    public required string Identifier { get; init; }

    public ClusterRequestUpdateCluster? Body { get; init; }
}
