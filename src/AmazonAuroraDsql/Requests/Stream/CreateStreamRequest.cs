using AmazonAuroraDsql.Models;

namespace AmazonAuroraDsql.Requests.Stream;

/// <summary>
/// The inputs of the CreateStream operation.
/// </summary>
public sealed record CreateStreamRequest
{
    /// <summary>
    /// The ID of the cluster for which to create the stream.
    /// </summary>
    public required string ClusterIdentifier { get; init; }

    public StreamRequest? Body { get; init; }
}
