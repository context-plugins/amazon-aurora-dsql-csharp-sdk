using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Extensions;
using AmazonAuroraDsql.Core.Models;
using AmazonAuroraDsql.Models.Enums;

namespace AmazonAuroraDsql.Models;

public record GetClusterOutput
{
    /// <summary>
    /// The ID of the retrieved cluster.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the retrieved cluster.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the retrieved cluster.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusGetClusterOutput Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time of when the cluster was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// Whether deletion protection is enabled in this cluster.
    /// </summary>
    [JsonPropertyName("deletionProtectionEnabled")]
    public required bool DeletionProtectionEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multiRegionProperties")]
    public MultiRegionProperties? MultiRegionProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionDetails")]
    public EncryptionDetails? EncryptionDetails { get; init; }

    /// <summary>
    /// The connection endpoint for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpoint")]
    public string? Endpoint { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetClusterOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Identifier.ValueEquals(other.Identifier)
            && Arn.ValueEquals(other.Arn)
            && Status.ValueEquals(other.Status)
            && CreationTime.ValueEquals(other.CreationTime)
            && DeletionProtectionEnabled.ValueEquals(other.DeletionProtectionEnabled)
            && MultiRegionProperties.ValueEquals(other.MultiRegionProperties)
            && Tags.ValueEquals(other.Tags)
            && EncryptionDetails.ValueEquals(other.EncryptionDetails)
            && Endpoint.ValueEquals(other.Endpoint)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Identifier);
        hash.AddValue(Arn);
        hash.AddValue(Status);
        hash.AddValue(CreationTime);
        hash.AddValue(DeletionProtectionEnabled);
        hash.AddValue(MultiRegionProperties);
        hash.AddValue(Tags);
        hash.AddValue(EncryptionDetails);
        hash.AddValue(Endpoint);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
