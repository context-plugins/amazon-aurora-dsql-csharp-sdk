using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Enum;

namespace AmazonAuroraDsql.Models.Enums;

/// <summary>
/// The status of the created stream.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonAuroraDsqlStreamApi>))]
public sealed class StatusAmazonAuroraDsqlStreamApi : OpenStringEnum<StatusAmazonAuroraDsqlStreamApi>
{
    private StatusAmazonAuroraDsqlStreamApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonAuroraDsqlStreamApi Creating = new("CREATING");

    public static readonly StatusAmazonAuroraDsqlStreamApi Active = new("ACTIVE");

    public static readonly StatusAmazonAuroraDsqlStreamApi Deleting = new("DELETING");

    public static readonly StatusAmazonAuroraDsqlStreamApi Deleted = new("DELETED");

    public static readonly StatusAmazonAuroraDsqlStreamApi Failed = new("FAILED");

    public static readonly StatusAmazonAuroraDsqlStreamApi Impaired = new("IMPAIRED");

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
