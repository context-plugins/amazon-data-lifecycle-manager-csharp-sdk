# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDataLifecycleManagerClient](src/AmazonDataLifecycleManager/AmazonDataLifecycleManagerClient.cs)

## LifecyclePolicies

> Source: [LifecyclePolicies](src/AmazonDataLifecycleManager/Api/LifecyclePolicies.cs)

<details>
<summary><code>Task&lt;CreateLifecyclePolicyResponse&gt; CreateLifecyclePolicy(CreateLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon Data Lifecycle Manager lifecycle policy. Amazon Data Lifecycle Manager supports the following policy types: Custom EBS snapshot policy Custom EBS-backed AMI policy Cross-account copy event policy Default policy for EBS snapshots Default policy for EBS-backed AMIs For more information, see Default policies vs custom policies. If you create a default policy, you can specify the request parameters either in the request body, or in the PolicyDetails request structure, but not both.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LifecyclePolicies.CreateLifecyclePolicy(new CreateLifecyclePolicyRequest());
    // TODO: Handle 'response' of type CreateLifecyclePolicyResponse
}
catch (ApiException<CreateLifecyclePolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LifecyclePolicies.CreateLifecyclePolicyAsResult(new CreateLifecyclePolicyRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateLifecyclePolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLifecyclePolicyRequest](src/AmazonDataLifecycleManager/Requests/LifecyclePolicies/CreateLifecyclePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLifecyclePolicyResponse](src/AmazonDataLifecycleManager/Models/CreateLifecyclePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataLifecycleManager/Core/Exceptions/ApiException.cs)&lt;[CreateLifecyclePolicyError](src/AmazonDataLifecycleManager/Errors/CreateLifecyclePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateLifecyclePolicyResponse, CreateLifecyclePolicyError&gt;&gt; CreateLifecyclePolicyAsResult(CreateLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteLifecyclePolicy(DeleteLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified lifecycle policy and halts the automated operations that the policy specified. For more information about deleting a policy, see Delete lifecycle policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LifecyclePolicies.DeleteLifecyclePolicy(new DeleteLifecyclePolicyRequest
    {
        PolicyId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteLifecyclePolicyError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LifecyclePolicies.DeleteLifecyclePolicyAsResult(new DeleteLifecyclePolicyRequest
{
    PolicyId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLifecyclePolicyRequest](src/AmazonDataLifecycleManager/Requests/LifecyclePolicies/DeleteLifecyclePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDataLifecycleManager/Core/Exceptions/ApiException.cs)&lt;[DeleteLifecyclePolicyError](src/AmazonDataLifecycleManager/Errors/DeleteLifecyclePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteLifecyclePolicyError&gt;&gt; DeleteLifecyclePolicyAsResult(DeleteLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLifecyclePoliciesResponse&gt; GetLifecyclePolicies(GetLifecyclePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about all or the specified data lifecycle policies. To get complete information about a policy, use GetLifecyclePolicy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LifecyclePolicies.GetLifecyclePolicies(new GetLifecyclePoliciesRequest());
    // TODO: Handle 'response' of type GetLifecyclePoliciesResponse
}
catch (ApiException<GetLifecyclePoliciesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LifecyclePolicies.GetLifecyclePoliciesAsResult(new GetLifecyclePoliciesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLifecyclePoliciesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLifecyclePoliciesRequest](src/AmazonDataLifecycleManager/Requests/LifecyclePolicies/GetLifecyclePoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLifecyclePoliciesResponse](src/AmazonDataLifecycleManager/Models/GetLifecyclePoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataLifecycleManager/Core/Exceptions/ApiException.cs)&lt;[GetLifecyclePoliciesError](src/AmazonDataLifecycleManager/Errors/GetLifecyclePoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLifecyclePoliciesResponse, GetLifecyclePoliciesError&gt;&gt; GetLifecyclePoliciesAsResult(GetLifecyclePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLifecyclePolicyResponse&gt; GetLifecyclePolicy(GetLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets detailed information about the specified lifecycle policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LifecyclePolicies.GetLifecyclePolicy(new GetLifecyclePolicyRequest
    {
        PolicyId = "some example string",
    });
    // TODO: Handle 'response' of type GetLifecyclePolicyResponse
}
catch (ApiException<GetLifecyclePolicyError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LifecyclePolicies.GetLifecyclePolicyAsResult(new GetLifecyclePolicyRequest
{
    PolicyId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLifecyclePolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLifecyclePolicyRequest](src/AmazonDataLifecycleManager/Requests/LifecyclePolicies/GetLifecyclePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLifecyclePolicyResponse](src/AmazonDataLifecycleManager/Models/GetLifecyclePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataLifecycleManager/Core/Exceptions/ApiException.cs)&lt;[GetLifecyclePolicyError](src/AmazonDataLifecycleManager/Errors/GetLifecyclePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLifecyclePolicyResponse, GetLifecyclePolicyError&gt;&gt; GetLifecyclePolicyAsResult(GetLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateLifecyclePolicy(UpdateLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified lifecycle policy. For more information about updating a policy, see Modify lifecycle policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LifecyclePolicies.UpdateLifecyclePolicy(new UpdateLifecyclePolicyRequest
    {
        PolicyId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateLifecyclePolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LifecyclePolicies.UpdateLifecyclePolicyAsResult(new UpdateLifecyclePolicyRequest
{
    PolicyId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLifecyclePolicyRequest](src/AmazonDataLifecycleManager/Requests/LifecyclePolicies/UpdateLifecyclePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDataLifecycleManager/Core/Exceptions/ApiException.cs)&lt;[UpdateLifecyclePolicyError](src/AmazonDataLifecycleManager/Errors/UpdateLifecyclePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateLifecyclePolicyError&gt;&gt; UpdateLifecyclePolicyAsResult(UpdateLifecyclePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonDataLifecycleManager/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags for the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonDataLifecycleManager/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonDataLifecycleManager/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataLifecycleManager/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonDataLifecycleManager/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds the specified tags to the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonDataLifecycleManager/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDataLifecycleManager/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonDataLifecycleManager/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonDataLifecycleManager/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDataLifecycleManager/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonDataLifecycleManager/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

