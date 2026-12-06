using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Models;
using AmazonAuroraDsql.Models.Enums;

namespace AmazonAuroraDsql.Models;

public record CreateStreamOutput
{
    /// <summary>
    /// The ID of the cluster for the created stream.
    /// </summary>
    [JsonPropertyName("clusterIdentifier")]
    public required string ClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the created stream.
    /// </summary>
    [JsonPropertyName("streamIdentifier")]
    public required string StreamIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the created stream.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the created stream.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonAuroraDsqlStreamApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when created the stream.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The ordering mode of the created stream.
    /// </summary>
    [JsonPropertyName("ordering")]
    public string Ordering { get; } = "UNORDERED";

    /// <summary>
    /// The format of the created stream records.
    /// </summary>
    [JsonPropertyName("format")]
    public string Format { get; } = "JSON";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
