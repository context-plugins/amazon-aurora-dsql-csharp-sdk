<!-- Generated file — do not edit; regenerated with the SDK. -->

# Stream — operations

Accessor: `client.Stream` · Source: `src/AmazonAuroraDsql/Api/Stream.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStream

- **Auth**: `options.Sigv4`
- **Signature**: `CreateStream(CreateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterIdentifier`
- **Returns**: `CreateStreamOutput`
- **Error**: `ApiException<CreateStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStreamRequest` | `src/AmazonAuroraDsql/Requests/Stream/CreateStreamRequest.cs` |
| `StreamRequest` | `src/AmazonAuroraDsql/Models/StreamRequest.cs` |
| `CreateStreamOutput` | `src/AmazonAuroraDsql/Models/CreateStreamOutput.cs` |
| `CreateStreamError` | `src/AmazonAuroraDsql/Errors/CreateStreamError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAuroraDsql/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAuroraDsql/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### DeleteStream

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStream(DeleteStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterIdentifier`, `StreamIdentifier`
- **Query params (wire ← C#)**: `client-token` ← `ClientToken`
- **Returns**: `DeleteStreamOutput`
- **Error**: `ApiException<DeleteStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStreamRequest` | `src/AmazonAuroraDsql/Requests/Stream/DeleteStreamRequest.cs` |
| `DeleteStreamOutput` | `src/AmazonAuroraDsql/Models/DeleteStreamOutput.cs` |
| `DeleteStreamError` | `src/AmazonAuroraDsql/Errors/DeleteStreamError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAuroraDsql/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### GetStream

- **Auth**: `options.Sigv4`
- **Signature**: `GetStream(GetStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterIdentifier`, `StreamIdentifier`
- **Returns**: `GetStreamOutput`
- **Error**: `ApiException<GetStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStreamRequest` | `src/AmazonAuroraDsql/Requests/Stream/GetStreamRequest.cs` |
| `GetStreamOutput` | `src/AmazonAuroraDsql/Models/GetStreamOutput.cs` |
| `GetStreamError` | `src/AmazonAuroraDsql/Errors/GetStreamError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

### ListStreams

- **Auth**: `options.Sigv4`
- **Signature**: `ListStreams(ListStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterIdentifier`
- **Query params (wire ← C#)**: `max-results` ← `MaxResults`, `next-token` ← `NextToken`
- **Returns**: `ListStreamsOutput`
- **Error**: `ApiException<ListStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamsRequest` | `src/AmazonAuroraDsql/Requests/Stream/ListStreamsRequest.cs` |
| `ListStreamsOutput` | `src/AmazonAuroraDsql/Models/ListStreamsOutput.cs` |
| `ListStreamsError` | `src/AmazonAuroraDsql/Errors/ListStreamsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

