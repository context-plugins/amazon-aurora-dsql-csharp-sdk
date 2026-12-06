namespace AmazonAuroraDsql.Requests.Operations;

/// <summary>
/// The inputs of the GetVpcEndpointServiceName operation.
/// </summary>
public sealed record GetVpcEndpointServiceNameRequest
{
    /// <summary>
    /// The ID of the cluster to retrieve.
    /// </summary>
    public required string Identifier { get; init; }
}
