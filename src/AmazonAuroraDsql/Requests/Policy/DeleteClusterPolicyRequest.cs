namespace AmazonAuroraDsql.Requests.Policy;

/// <summary>
/// The inputs of the DeleteClusterPolicy operation.
/// </summary>
public sealed record DeleteClusterPolicyRequest
{
    public required string Identifier { get; init; }

    /// <summary>
    /// The expected version of the policy to delete. This parameter ensures that you're deleting the correct version of the policy and helps prevent accidental deletions.
    /// </summary>
    public string? ExpectedPolicyVersion { get; init; }

    public string? ClientToken { get; init; }
}
