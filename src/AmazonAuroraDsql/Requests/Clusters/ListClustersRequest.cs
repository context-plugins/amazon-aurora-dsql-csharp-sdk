namespace AmazonAuroraDsql.Requests.Clusters;

/// <summary>
/// The inputs of the ListClusters operation.
/// </summary>
public sealed record ListClustersRequest
{
    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to display the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial ListClusters operation returns a nextToken, you can include the returned nextToken in following ListClusters operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
