using AmazonAuroraDsql.Models;

namespace AmazonAuroraDsql.Requests.Policy;

/// <summary>
/// The inputs of the PutClusterPolicy operation.
/// </summary>
public sealed record PutClusterPolicyRequest
{
    public required string Identifier { get; init; }

    public ClusterPolicyRequest? Body { get; init; }
}
