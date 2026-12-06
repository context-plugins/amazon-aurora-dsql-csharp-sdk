using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Models;
using AmazonAuroraDsql.Models.Enums;

namespace AmazonAuroraDsql.Models;

public record DeleteClusterOutput
{
    /// <summary>
    /// The ID of the deleted cluster.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the deleted cluster.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the cluster.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeleteClusterOutput Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time of when the cluster was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
