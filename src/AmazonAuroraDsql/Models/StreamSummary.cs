using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Models;
using AmazonAuroraDsql.Models.Enums;

namespace AmazonAuroraDsql.Models;

public record StreamSummary
{
    /// <summary>
    /// The ID of the cluster.
    /// </summary>
    [JsonPropertyName("clusterIdentifier")]
    public required string ClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the stream.
    /// </summary>
    [JsonPropertyName("streamIdentifier")]
    public required string StreamIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the stream.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the stream was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The current status of the stream.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusStreamSummary Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
