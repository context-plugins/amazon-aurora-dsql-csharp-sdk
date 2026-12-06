using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Extensions;
using AmazonAuroraDsql.Core.Models;
using AmazonAuroraDsql.Models.Enums;

namespace AmazonAuroraDsql.Models;

public record GetStreamOutput
{
    /// <summary>
    /// The ID of the cluster for the retrieved stream.
    /// </summary>
    [JsonPropertyName("clusterIdentifier")]
    public required string ClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the retrieved stream.
    /// </summary>
    [JsonPropertyName("streamIdentifier")]
    public required string StreamIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the retrieved stream.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the retrieved stream.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusGetStreamOutput Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the stream was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The ordering mode of the stream.
    /// </summary>
    [JsonPropertyName("ordering")]
    public string Ordering { get; } = "UNORDERED";

    /// <summary>
    /// The format of the stream records.
    /// </summary>
    [JsonPropertyName("format")]
    public string Format { get; } = "JSON";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetDefinition")]
    public TargetDefinition? TargetDefinition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public StatusReason? StatusReason { get; init; }

    /// <summary>
    /// A map of tags associated with the stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetStreamOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterIdentifier.ValueEquals(other.ClusterIdentifier)
            && StreamIdentifier.ValueEquals(other.StreamIdentifier)
            && Arn.ValueEquals(other.Arn)
            && Status.ValueEquals(other.Status)
            && CreationTime.ValueEquals(other.CreationTime)
            && Ordering.ValueEquals(other.Ordering)
            && Format.ValueEquals(other.Format)
            && TargetDefinition.ValueEquals(other.TargetDefinition)
            && StatusReason.ValueEquals(other.StatusReason)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterIdentifier);
        hash.AddValue(StreamIdentifier);
        hash.AddValue(Arn);
        hash.AddValue(Status);
        hash.AddValue(CreationTime);
        hash.AddValue(Ordering);
        hash.AddValue(Format);
        hash.AddValue(TargetDefinition);
        hash.AddValue(StatusReason);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
