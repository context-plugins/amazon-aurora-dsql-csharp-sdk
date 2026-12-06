<!-- Generated file — do not edit; regenerated with the SDK. -->

# Policy — operations

Accessor: `client.Policy` · Source: `src/AmazonAuroraDsql/Api/Policy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteClusterPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteClusterPolicy(DeleteClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Query params (wire ← C#)**: `expected-policy-version` ← `ExpectedPolicyVersion`, `client-token` ← `ClientToken`
- **Returns**: `DeleteClusterPolicyOutput`
- **Error**: `ApiException<DeleteClusterPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteClusterPolicyRequest` | `src/AmazonAuroraDsql/Requests/Policy/DeleteClusterPolicyRequest.cs` |
| `DeleteClusterPolicyOutput` | `src/AmazonAuroraDsql/Models/DeleteClusterPolicyOutput.cs` |
| `DeleteClusterPolicyError` | `src/AmazonAuroraDsql/Errors/DeleteClusterPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAuroraDsql/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### GetClusterPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetClusterPolicy(GetClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `GetClusterPolicyOutput`
- **Error**: `ApiException<GetClusterPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetClusterPolicyRequest` | `src/AmazonAuroraDsql/Requests/Policy/GetClusterPolicyRequest.cs` |
| `GetClusterPolicyOutput` | `src/AmazonAuroraDsql/Models/GetClusterPolicyOutput.cs` |
| `GetClusterPolicyError` | `src/AmazonAuroraDsql/Errors/GetClusterPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### PutClusterPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutClusterPolicy(PutClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `PutClusterPolicyOutput`
- **Error**: `ApiException<PutClusterPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutClusterPolicyRequest` | `src/AmazonAuroraDsql/Requests/Policy/PutClusterPolicyRequest.cs` |
| `ClusterPolicyRequest` | `src/AmazonAuroraDsql/Models/ClusterPolicyRequest.cs` |
| `PutClusterPolicyOutput` | `src/AmazonAuroraDsql/Models/PutClusterPolicyOutput.cs` |
| `PutClusterPolicyError` | `src/AmazonAuroraDsql/Errors/PutClusterPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAuroraDsql/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

