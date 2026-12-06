using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Models;

namespace AmazonAuroraDsql.Models;

public record ThrottlingExceptionError
{
    /// <summary>
    /// The message that the request was denied due to request throttling.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The request exceeds a service quota.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceCode")]
    public string? ServiceCode { get; init; }

    /// <summary>
    /// The request exceeds a request rate quota.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quotaCode")]
    public string? QuotaCode { get; init; }

    /// <summary>
    /// The request exceeds a request rate quota. Retry after seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retryAfterSeconds")]
    public int? RetryAfterSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
