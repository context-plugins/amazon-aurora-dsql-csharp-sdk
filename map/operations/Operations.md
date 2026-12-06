<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonAuroraDsql/Api/Operations.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetVpcEndpointServiceName

- **Auth**: `options.Sigv4`
- **Signature**: `GetVpcEndpointServiceName(GetVpcEndpointServiceNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Returns**: `GetVpcEndpointServiceNameOutput`
- **Error**: `ApiException<GetVpcEndpointServiceNameError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVpcEndpointServiceNameRequest` | `src/AmazonAuroraDsql/Requests/Operations/GetVpcEndpointServiceNameRequest.cs` |
| `GetVpcEndpointServiceNameOutput` | `src/AmazonAuroraDsql/Models/GetVpcEndpointServiceNameOutput.cs` |
| `GetVpcEndpointServiceNameError` | `src/AmazonAuroraDsql/Errors/GetVpcEndpointServiceNameError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuroraDsql/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuroraDsql/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuroraDsql/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuroraDsql/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuroraDsql/Models/InternalServerException.cs` |

