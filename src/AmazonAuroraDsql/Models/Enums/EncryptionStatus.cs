using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Enum;

namespace AmazonAuroraDsql.Models.Enums;

/// <summary>
/// The status of encryption for the cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionStatus>))]
public sealed class EncryptionStatus : OpenStringEnum<EncryptionStatus>
{
    private EncryptionStatus(string value) : base(value)
    {
    }

    public static readonly EncryptionStatus Enabled = new("ENABLED");

    public static readonly EncryptionStatus Updating = new("UPDATING");

    public static readonly EncryptionStatus KmsKeyInaccessible = new("KMS_KEY_INACCESSIBLE");

    public static readonly EncryptionStatus Enabling = new("ENABLING");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onUpdating,
        Func<TResult> onKmsKeyInaccessible,
        Func<TResult> onEnabling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Updating => onUpdating(),
            _ when this == KmsKeyInaccessible => onKmsKeyInaccessible(),
            _ when this == Enabling => onEnabling(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onUpdating,
        Action onKmsKeyInaccessible,
        Action onEnabling,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Updating) onUpdating();
        else if (this == KmsKeyInaccessible) onKmsKeyInaccessible();
        else if (this == Enabling) onEnabling();
        else otherwise(Value);
    }
}
