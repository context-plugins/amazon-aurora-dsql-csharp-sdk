using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Extensions;
using AmazonAuroraDsql.Core.Models;

namespace AmazonAuroraDsql.Models;

public record MultiRegionProperties
{
    /// <summary>
    /// The Region that serves as the witness region for a multi-Region cluster. The witness Region helps maintain cluster consistency and quorum.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("witnessRegion")]
    public string? WitnessRegion { get; init; }

    /// <summary>
    /// The set of peered clusters that form the multi-Region cluster configuration. Each peered cluster represents a database instance in a different Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusters")]
    public IReadOnlyList<string>? Clusters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MultiRegionProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WitnessRegion.ValueEquals(other.WitnessRegion)
            && Clusters.ValueEquals(other.Clusters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WitnessRegion);
        hash.AddValue(Clusters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
