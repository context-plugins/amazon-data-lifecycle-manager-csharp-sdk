<!-- Generated file — do not edit; regenerated with the SDK. -->

# LifecyclePolicies — operations

Accessor: `client.LifecyclePolicies` · Source: `src/AmazonDataLifecycleManager/Api/LifecyclePolicies.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLifecyclePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLifecyclePolicy(CreateLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateLifecyclePolicyResponse`
- **Result**: `Task<ApiResult<CreateLifecyclePolicyResponse, CreateLifecyclePolicyError>> CreateLifecyclePolicyAsResult(CreateLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLifecyclePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLifecyclePolicyRequest` | `src/AmazonDataLifecycleManager/Requests/LifecyclePolicies/CreateLifecyclePolicyRequest.cs` |
| `PoliciesRequest` | `src/AmazonDataLifecycleManager/Models/PoliciesRequest.cs` |
| `CreateLifecyclePolicyResponse` | `src/AmazonDataLifecycleManager/Models/CreateLifecyclePolicyResponse.cs` |
| `CreateLifecyclePolicyError` | `src/AmazonDataLifecycleManager/Errors/CreateLifecyclePolicyError.cs` |
| `InvalidRequestException` | `src/AmazonDataLifecycleManager/Models/InvalidRequestException.cs` |
| `LimitExceededException` | `src/AmazonDataLifecycleManager/Models/LimitExceededException.cs` |
| `InternalServerException` | `src/AmazonDataLifecycleManager/Models/InternalServerException.cs` |

### DeleteLifecyclePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLifecyclePolicy(DeleteLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLifecyclePolicyError>> DeleteLifecyclePolicyAsResult(DeleteLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLifecyclePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLifecyclePolicyRequest` | `src/AmazonDataLifecycleManager/Requests/LifecyclePolicies/DeleteLifecyclePolicyRequest.cs` |
| `DeleteLifecyclePolicyError` | `src/AmazonDataLifecycleManager/Errors/DeleteLifecyclePolicyError.cs` |
| `ResourceNotFoundException` | `src/AmazonDataLifecycleManager/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonDataLifecycleManager/Models/LimitExceededException.cs` |
| `InternalServerException` | `src/AmazonDataLifecycleManager/Models/InternalServerException.cs` |

### GetLifecyclePolicies

- **Auth**: `options.Sigv4`
- **Signature**: `GetLifecyclePolicies(GetLifecyclePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `policyIds` ← `PolicyIds`, `state` ← `State`, `resourceTypes` ← `ResourceTypes`, `targetTags` ← `TargetTags`, `tagsToAdd` ← `TagsToAdd`, `defaultPolicyType` ← `DefaultPolicyType`
- **Returns**: `GetLifecyclePoliciesResponse`
- **Result**: `Task<ApiResult<GetLifecyclePoliciesResponse, GetLifecyclePoliciesError>> GetLifecyclePoliciesAsResult(GetLifecyclePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLifecyclePoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLifecyclePoliciesRequest` | `src/AmazonDataLifecycleManager/Requests/LifecyclePolicies/GetLifecyclePoliciesRequest.cs` |
| `StateGetLifecyclePolicies` | `src/AmazonDataLifecycleManager/Models/Enums/StateGetLifecyclePolicies.cs` |
| `ResourceType` | `src/AmazonDataLifecycleManager/Models/Enums/ResourceType.cs` |
| `DefaultPolicyType` | `src/AmazonDataLifecycleManager/Models/Enums/DefaultPolicyType.cs` |
| `GetLifecyclePoliciesResponse` | `src/AmazonDataLifecycleManager/Models/GetLifecyclePoliciesResponse.cs` |
| `GetLifecyclePoliciesError` | `src/AmazonDataLifecycleManager/Errors/GetLifecyclePoliciesError.cs` |
| `InvalidRequestException` | `src/AmazonDataLifecycleManager/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataLifecycleManager/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonDataLifecycleManager/Models/LimitExceededException.cs` |
| `InternalServerException` | `src/AmazonDataLifecycleManager/Models/InternalServerException.cs` |

### GetLifecyclePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetLifecyclePolicy(GetLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyId`
- **Returns**: `GetLifecyclePolicyResponse`
- **Result**: `Task<ApiResult<GetLifecyclePolicyResponse, GetLifecyclePolicyError>> GetLifecyclePolicyAsResult(GetLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLifecyclePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLifecyclePolicyRequest` | `src/AmazonDataLifecycleManager/Requests/LifecyclePolicies/GetLifecyclePolicyRequest.cs` |
| `GetLifecyclePolicyResponse` | `src/AmazonDataLifecycleManager/Models/GetLifecyclePolicyResponse.cs` |
| `GetLifecyclePolicyError` | `src/AmazonDataLifecycleManager/Errors/GetLifecyclePolicyError.cs` |
| `ResourceNotFoundException` | `src/AmazonDataLifecycleManager/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonDataLifecycleManager/Models/LimitExceededException.cs` |
| `InternalServerException` | `src/AmazonDataLifecycleManager/Models/InternalServerException.cs` |

### UpdateLifecyclePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLifecyclePolicy(UpdateLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateLifecyclePolicyError>> UpdateLifecyclePolicyAsResult(UpdateLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLifecyclePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLifecyclePolicyRequest` | `src/AmazonDataLifecycleManager/Requests/LifecyclePolicies/UpdateLifecyclePolicyRequest.cs` |
| `PoliciesRequestUpdateLifecyclePolicy` | `src/AmazonDataLifecycleManager/Models/PoliciesRequestUpdateLifecyclePolicy.cs` |
| `UpdateLifecyclePolicyError` | `src/AmazonDataLifecycleManager/Errors/UpdateLifecyclePolicyError.cs` |
| `InvalidRequestException` | `src/AmazonDataLifecycleManager/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataLifecycleManager/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonDataLifecycleManager/Models/LimitExceededException.cs` |
| `InternalServerException` | `src/AmazonDataLifecycleManager/Models/InternalServerException.cs` |

