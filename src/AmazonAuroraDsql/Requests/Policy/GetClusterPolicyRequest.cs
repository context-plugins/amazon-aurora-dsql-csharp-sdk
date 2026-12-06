namespace AmazonAuroraDsql.Requests.Policy;

/// <summary>
/// The inputs of the GetClusterPolicy operation.
/// </summary>
public sealed record GetClusterPolicyRequest
{
    /// <summary>
    /// The ID of the cluster to retrieve the policy from.
    /// </summary>
    public required string Identifier { get; init; }
}
