namespace AmazonAuroraDsql.Requests.Clusters;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The ARN of the resource for which you want to list the tags.
    /// </summary>
    public required string ResourceArn { get; init; }
}
