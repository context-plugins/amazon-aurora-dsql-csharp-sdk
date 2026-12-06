using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Extensions;
using AmazonAuroraDsql.Core.Models;

namespace AmazonAuroraDsql.Models;

public record StreamRequest
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("targetDefinition")]
    public required TargetDefinition TargetDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ordering mode for the stream. Determines how change events are ordered when delivered to the target.
    /// </summary>
    [JsonPropertyName("ordering")]
    public string Ordering { get; } = "UNORDERED";

    /// <summary>
    /// The format of the stream records.
    /// </summary>
    [JsonPropertyName("format")]
    public string Format { get; } = "JSON";

    /// <summary>
    /// A map of key and value pairs to use to tag your stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. Idempotency ensures that an API request completes only once. With an idempotent request, if the original request completes successfully, the subsequent retries with the same client token return the result from the original successful request and they have no additional effect. If you don't specify a client token, the Amazon Web Services SDK automatically generates one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StreamRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetDefinition.ValueEquals(other.TargetDefinition)
            && Ordering.ValueEquals(other.Ordering)
            && Format.ValueEquals(other.Format)
            && Tags.ValueEquals(other.Tags)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetDefinition);
        hash.AddValue(Ordering);
        hash.AddValue(Format);
        hash.AddValue(Tags);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
