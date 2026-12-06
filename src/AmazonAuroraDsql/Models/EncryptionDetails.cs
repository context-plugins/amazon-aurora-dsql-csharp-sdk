using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Models;
using AmazonAuroraDsql.Models.Enums;

namespace AmazonAuroraDsql.Models;

public record EncryptionDetails
{
    /// <summary>
    /// The type of encryption that protects the data on your cluster.
    /// </summary>
    [JsonPropertyName("encryptionType")]
    public required EncryptionType EncryptionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the KMS key that encrypts data in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// The status of encryption for the cluster.
    /// </summary>
    [JsonPropertyName("encryptionStatus")]
    public required EncryptionStatus EncryptionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
