using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Enum;

namespace AmazonAuroraDsql.Models.Enums;

/// <summary>
/// The current status of the stream.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStreamSummary>))]
public sealed class StatusStreamSummary : OpenStringEnum<StatusStreamSummary>
{
    private StatusStreamSummary(string value) : base(value)
    {
    }

    public static readonly StatusStreamSummary Creating = new("CREATING");

    public static readonly StatusStreamSummary Active = new("ACTIVE");

    public static readonly StatusStreamSummary Deleting = new("DELETING");

    public static readonly StatusStreamSummary Deleted = new("DELETED");

    public static readonly StatusStreamSummary Failed = new("FAILED");

    public static readonly StatusStreamSummary Impaired = new("IMPAIRED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<TResult> onImpaired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ when this == Impaired => onImpaired(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onDeleting,
        Action onDeleted,
        Action onFailed,
        Action onImpaired,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else if (this == Impaired) onImpaired();
        else otherwise(Value);
    }
}
