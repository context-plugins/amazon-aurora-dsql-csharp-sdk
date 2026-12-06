using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Extensions;
using AmazonAuroraDsql.Core.Models;

namespace AmazonAuroraDsql.Models;

public record ClusterRequest
{
    /// <summary>
    /// If enabled, you can't delete your cluster. You must first disable this property before you can delete your cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletionProtectionEnabled")]
    public bool? DeletionProtectionEnabled { get; init; }

    /// <summary>
    /// The KMS key that encrypts and protects the data on your cluster. You can specify the ARN, ID, or alias of an existing key or have Amazon Web Services create a default key for you.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsEncryptionKey")]
    public string? KmsEncryptionKey { get; init; }

    /// <summary>
    /// A map of key and value pairs to use to tag your cluster.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multiRegionProperties")]
    public MultiRegionProperties? MultiRegionProperties { get; init; }

    /// <summary>
    /// An optional resource-based policy document in JSON format that defines access permissions for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policy")]
    public string? Policy { get; init; }

    /// <summary>
    /// An optional field that controls whether to bypass the lockout prevention check. When set to true, this parameter allows you to apply a policy that might lock you out of the cluster. Use with caution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bypassPolicyLockoutSafetyCheck")]
    public bool? BypassPolicyLockoutSafetyCheck { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClusterRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeletionProtectionEnabled.ValueEquals(other.DeletionProtectionEnabled)
            && KmsEncryptionKey.ValueEquals(other.KmsEncryptionKey)
            && Tags.ValueEquals(other.Tags)
            && ClientToken.ValueEquals(other.ClientToken)
            && MultiRegionProperties.ValueEquals(other.MultiRegionProperties)
            && Policy.ValueEquals(other.Policy)
            && BypassPolicyLockoutSafetyCheck.ValueEquals(other.BypassPolicyLockoutSafetyCheck)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeletionProtectionEnabled);
        hash.AddValue(KmsEncryptionKey);
        hash.AddValue(Tags);
        hash.AddValue(ClientToken);
        hash.AddValue(MultiRegionProperties);
        hash.AddValue(Policy);
        hash.AddValue(BypassPolicyLockoutSafetyCheck);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
