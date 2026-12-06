using System.Collections.Generic;

namespace AmazonAuroraDsql.Requests.Clusters;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of the resource from which to remove tags.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The array of keys of the tags that you want to remove.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
