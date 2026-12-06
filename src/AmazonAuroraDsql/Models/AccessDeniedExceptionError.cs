using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Models;

namespace AmazonAuroraDsql.Models;

public record AccessDeniedExceptionError
{
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
