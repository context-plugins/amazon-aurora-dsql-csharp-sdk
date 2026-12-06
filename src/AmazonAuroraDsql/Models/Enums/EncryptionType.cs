using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Enum;

namespace AmazonAuroraDsql.Models.Enums;

/// <summary>
/// The type of encryption that protects the data on your cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionType>))]
public sealed class EncryptionType : OpenStringEnum<EncryptionType>
{
    private EncryptionType(string value) : base(value)
    {
    }

    public static readonly EncryptionType AwsOwnedKmsKey = new("AWS_OWNED_KMS_KEY");

    public static readonly EncryptionType CustomerManagedKmsKey = new("CUSTOMER_MANAGED_KMS_KEY");

    public TResult Match<TResult>(Func<TResult> onAwsOwnedKmsKey,
        Func<TResult> onCustomerManagedKmsKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOwnedKmsKey => onAwsOwnedKmsKey(),
            _ when this == CustomerManagedKmsKey => onCustomerManagedKmsKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOwnedKmsKey, Action onCustomerManagedKmsKey, Action<string> otherwise)
    {
        if (this == AwsOwnedKmsKey) onAwsOwnedKmsKey();
        else if (this == CustomerManagedKmsKey) onCustomerManagedKmsKey();
        else otherwise(Value);
    }
}
