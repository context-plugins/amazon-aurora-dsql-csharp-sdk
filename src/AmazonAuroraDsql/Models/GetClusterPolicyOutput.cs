using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Models;

namespace AmazonAuroraDsql.Models;

public record GetClusterPolicyOutput
{
    /// <summary>
    /// The resource-based policy document attached to the cluster, returned as a JSON string.
    /// </summary>
    [JsonPropertyName("policy")]
    public required string Policy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the policy document. This version number is incremented each time the policy is updated.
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
