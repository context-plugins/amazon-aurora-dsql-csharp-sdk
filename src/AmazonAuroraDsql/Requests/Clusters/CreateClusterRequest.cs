using AmazonAuroraDsql.Models;

namespace AmazonAuroraDsql.Requests.Clusters;

/// <summary>
/// The inputs of the CreateCluster operation.
/// </summary>
public sealed record CreateClusterRequest
{
    public ClusterRequest? Body { get; init; }
}
