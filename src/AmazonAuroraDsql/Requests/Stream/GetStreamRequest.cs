namespace AmazonAuroraDsql.Requests.Stream;

/// <summary>
/// The inputs of the GetStream operation.
/// </summary>
public sealed record GetStreamRequest
{
    /// <summary>
    /// The ID of the cluster containing the stream to retrieve.
    /// </summary>
    public required string ClusterIdentifier { get; init; }

    /// <summary>
    /// The ID of the stream to retrieve.
    /// </summary>
    public required string StreamIdentifier { get; init; }
}
