using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Enum;

namespace AmazonAuroraDsql.Models.Enums;

/// <summary>
/// The reason for the validation exception.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason UnknownOperation = new("unknownOperation");

    public static readonly Reason CannotParse = new("cannotParse");

    public static readonly Reason FieldValidationFailed = new("fieldValidationFailed");

    public static readonly Reason DeletionProtectionEnabled = new("deletionProtectionEnabled");

    public static readonly Reason Other = new("other");

    public TResult Match<TResult>(Func<TResult> onUnknownOperation,
        Func<TResult> onCannotParse,
        Func<TResult> onFieldValidationFailed,
        Func<TResult> onDeletionProtectionEnabled,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UnknownOperation => onUnknownOperation(),
            _ when this == CannotParse => onCannotParse(),
            _ when this == FieldValidationFailed => onFieldValidationFailed(),
            _ when this == DeletionProtectionEnabled => onDeletionProtectionEnabled(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknownOperation,
        Action onCannotParse,
        Action onFieldValidationFailed,
        Action onDeletionProtectionEnabled,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == UnknownOperation) onUnknownOperation();
        else if (this == CannotParse) onCannotParse();
        else if (this == FieldValidationFailed) onFieldValidationFailed();
        else if (this == DeletionProtectionEnabled) onDeletionProtectionEnabled();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
