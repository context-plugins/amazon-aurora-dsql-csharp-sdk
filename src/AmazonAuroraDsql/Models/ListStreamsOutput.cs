using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Extensions;
using AmazonAuroraDsql.Core.Models;

namespace AmazonAuroraDsql.Models;

public record ListStreamsOutput
{
    /// <summary>
    /// If nextToken is returned, there are more results available. The value of nextToken is a unique pagination token for each page. To retrieve the next page, make the call again using the returned token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// An array of the returned streams.
    /// </summary>
    [JsonPropertyName("streams")]
    public required IReadOnlyList<StreamSummary> Streams
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListStreamsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && Streams.ValueEquals(other.Streams)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(Streams);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
