using System;
using System.Text.Json.Serialization;
using AmazonAuroraDsql.Core.Enum;

namespace AmazonAuroraDsql.Models.Enums;

/// <summary>
/// The error code for the stream failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Error>))]
public sealed class Error : OpenStringEnum<Error>
{
    private Error(string value) : base(value)
    {
    }

    public static readonly Error KinesisThroughputExceeded = new("KINESIS_THROUGHPUT_EXCEEDED");

    public static readonly Error KinesisStreamNotFound = new("KINESIS_STREAM_NOT_FOUND");

    public static readonly Error RoleAccessDenied = new("ROLE_ACCESS_DENIED");

    public static readonly Error KinesisAccessDenied = new("KINESIS_ACCESS_DENIED");

    public static readonly Error KinesisKmsAccessDenied = new("KINESIS_KMS_ACCESS_DENIED");

    public static readonly Error KinesisOversizeRecord = new("KINESIS_OVERSIZE_RECORD");

    public static readonly Error ClusterCmkInaccessible = new("CLUSTER_CMK_INACCESSIBLE");

    public static readonly Error InternalError = new("INTERNAL_ERROR");

    public TResult Match<TResult>(Func<TResult> onKinesisThroughputExceeded,
        Func<TResult> onKinesisStreamNotFound,
        Func<TResult> onRoleAccessDenied,
        Func<TResult> onKinesisAccessDenied,
        Func<TResult> onKinesisKmsAccessDenied,
        Func<TResult> onKinesisOversizeRecord,
        Func<TResult> onClusterCmkInaccessible,
        Func<TResult> onInternalError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisThroughputExceeded => onKinesisThroughputExceeded(),
            _ when this == KinesisStreamNotFound => onKinesisStreamNotFound(),
            _ when this == RoleAccessDenied => onRoleAccessDenied(),
            _ when this == KinesisAccessDenied => onKinesisAccessDenied(),
            _ when this == KinesisKmsAccessDenied => onKinesisKmsAccessDenied(),
            _ when this == KinesisOversizeRecord => onKinesisOversizeRecord(),
            _ when this == ClusterCmkInaccessible => onClusterCmkInaccessible(),
            _ when this == InternalError => onInternalError(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisThroughputExceeded,
        Action onKinesisStreamNotFound,
        Action onRoleAccessDenied,
        Action onKinesisAccessDenied,
        Action onKinesisKmsAccessDenied,
        Action onKinesisOversizeRecord,
        Action onClusterCmkInaccessible,
        Action onInternalError,
        Action<string> otherwise)
    {
        if (this == KinesisThroughputExceeded) onKinesisThroughputExceeded();
        else if (this == KinesisStreamNotFound) onKinesisStreamNotFound();
        else if (this == RoleAccessDenied) onRoleAccessDenied();
        else if (this == KinesisAccessDenied) onKinesisAccessDenied();
        else if (this == KinesisKmsAccessDenied) onKinesisKmsAccessDenied();
        else if (this == KinesisOversizeRecord) onKinesisOversizeRecord();
        else if (this == ClusterCmkInaccessible) onClusterCmkInaccessible();
        else if (this == InternalError) onInternalError();
        else otherwise(Value);
    }
}
