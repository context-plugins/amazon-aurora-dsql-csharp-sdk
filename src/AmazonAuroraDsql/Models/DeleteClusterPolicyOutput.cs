using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Models;

namespace AmazonAuroraDsql.Models;

public record DeleteClusterPolicyOutput
{
    /// <summary>
    /// The version of the policy that was deleted.
    /// </summary>
    [JsonPropertyName("policyVersion")]
    public required string PolicyVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
