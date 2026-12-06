namespace AmazonAuroraDsql.Requests.Stream;

/// <summary>
/// The inputs of the ListStreams operation.
/// </summary>
public sealed record ListStreamsRequest
{
    /// <summary>
    /// The ID of the cluster for which to list streams.
    /// </summary>
    public required string ClusterIdentifier { get; init; }

    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to display the next page of results. Default: 10.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial ListStreams operation returns a nextToken, you can include the returned nextToken in following ListStreams operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
