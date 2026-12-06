<!-- Generated file — do not edit; regenerated with the SDK. -->

# Clusters — operations

Accessor: `client.Clusters` · Source: `src/AmazonAuroraDsql/Api/Clusters.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCluster

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCluster(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateClusterOutput`
- **Error**: `ApiException<CreateClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateClusterRequest` | `src/AmazonAuroraDsql/Requests/Clusters/CreateClusterRequest.cs` |
| `ClusterRequest` | `src/AmazonAuroraDsql/Models/ClusterRequest.cs` |
| `CreateClusterOutput` | `src/AmazonAuroraDsql/Models/CreateClusterOutput.cs` |
| `CreateClusterError` | `src/AmazonAuroraDsql/Errors/CreateClusterError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAuroraDsql/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonAuroraDsql/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### DeleteCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCluster(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Query params (wire ← C#)**: `client-token` ← `ClientToken`
- **Returns**: `DeleteClusterOutput`
- **Error**: `ApiException<DeleteClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteClusterRequest` | `src/AmazonAuroraDsql/Requests/Clusters/DeleteClusterRequest.cs` |
| `DeleteClusterOutput` | `src/AmazonAuroraDsql/Models/DeleteClusterOutput.cs` |
| `DeleteClusterError` | `src/AmazonAuroraDsql/Errors/DeleteClusterError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAuroraDsql/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### GetCluster

- **Auth**: `options.Sigv4`
- **Signature**: `GetCluster(GetClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `GetClusterOutput`
- **Error**: `ApiException<GetClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetClusterRequest` | `src/AmazonAuroraDsql/Requests/Clusters/GetClusterRequest.cs` |
| `GetClusterOutput` | `src/AmazonAuroraDsql/Models/GetClusterOutput.cs` |
| `GetClusterError` | `src/AmazonAuroraDsql/Errors/GetClusterError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### ListClusters

- **Auth**: `options.Sigv4`
- **Signature**: `ListClusters(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `max-results` ← `MaxResults`, `next-token` ← `NextToken`
- **Returns**: `ListClustersOutput`
- **Error**: `ApiException<ListClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClustersRequest` | `src/AmazonAuroraDsql/Requests/Clusters/ListClustersRequest.cs` |
| `ListClustersOutput` | `src/AmazonAuroraDsql/Models/ListClustersOutput.cs` |
| `ListClustersError` | `src/AmazonAuroraDsql/Errors/ListClustersError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceOutput`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonAuroraDsql/Requests/Clusters/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceOutput` | `src/AmazonAuroraDsql/Models/ListTagsForResourceOutput.cs` |
| `ListTagsForResourceError` | `src/AmazonAuroraDsql/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `string`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonAuroraDsql/Requests/Clusters/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonAuroraDsql/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonAuroraDsql/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAuroraDsql/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `string`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonAuroraDsql/Requests/Clusters/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonAuroraDsql/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### UpdateCluster

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCluster(UpdateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `UpdateClusterOutput`
- **Error**: `ApiException<UpdateClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateClusterRequest` | `src/AmazonAuroraDsql/Requests/Clusters/UpdateClusterRequest.cs` |
| `ClusterRequestUpdateCluster` | `src/AmazonAuroraDsql/Models/ClusterRequestUpdateCluster.cs` |
| `UpdateClusterOutput` | `src/AmazonAuroraDsql/Models/UpdateClusterOutput.cs` |
| `UpdateClusterError` | `src/AmazonAuroraDsql/Errors/UpdateClusterError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAuroraDsql/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

