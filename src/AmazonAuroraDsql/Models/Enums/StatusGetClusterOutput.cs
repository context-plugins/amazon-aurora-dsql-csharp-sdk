using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Enum;

namespace AmazonAuroraDsql.Models.Enums;

/// <summary>
/// The status of the retrieved cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetClusterOutput>))]
public sealed class StatusGetClusterOutput : OpenStringEnum<StatusGetClusterOutput>
{
    private StatusGetClusterOutput(string value) : base(value)
    {
    }

    public static readonly StatusGetClusterOutput Creating = new("CREATING");

    public static readonly StatusGetClusterOutput Active = new("ACTIVE");

    public static readonly StatusGetClusterOutput Idle = new("IDLE");

    public static readonly StatusGetClusterOutput Inactive = new("INACTIVE");

    public static readonly StatusGetClusterOutput Updating = new("UPDATING");

    public static readonly StatusGetClusterOutput Deleting = new("DELETING");

    public static readonly StatusGetClusterOutput Deleted = new("DELETED");

    public static readonly StatusGetClusterOutput Failed = new("FAILED");

    public static readonly StatusGetClusterOutput PendingSetup = new("PENDING_SETUP");

    public static readonly StatusGetClusterOutput PendingDelete = new("PENDING_DELETE");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onIdle,
        Func<TResult> onInactive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<TResult> onPendingSetup,
        Func<TResult> onPendingDelete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Idle => onIdle(),
            _ when this == Inactive => onInactive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ when this == PendingSetup => onPendingSetup(),
            _ when this == PendingDelete => onPendingDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onIdle,
        Action onInactive,
        Action onUpdating,
        Action onDeleting,
        Action onDeleted,
        Action onFailed,
        Action onPendingSetup,
        Action onPendingDelete,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Idle) onIdle();
        else if (this == Inactive) onInactive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else if (this == PendingSetup) onPendingSetup();
        else if (this == PendingDelete) onPendingDelete();
        else otherwise(Value);
    }
}
