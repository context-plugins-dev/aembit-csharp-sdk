# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AembitClient](src/Aembit/AembitClient.cs)

## AccessAuthorizationEvent

> Source: [AccessAuthorizationEvent](src/Aembit/Api/AccessAuthorizationEvent.cs)

<details>
<summary><code>Task&lt;AuthorizationEventDto&gt; GetAccessAuthorizationEvent(GetAccessAuthorizationEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get an Access Authorization Event identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessAuthorizationEvent.GetAccessAuthorizationEvent(
        new GetAccessAuthorizationEventRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
    // TODO: Handle 'response' of type AuthorizationEventDto
}
catch (ApiException<GetAccessAuthorizationEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessAuthorizationEventRequest](src/Aembit/Requests/AccessAuthorizationEvent/GetAccessAuthorizationEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthorizationEventDto](src/Aembit/Models/AuthorizationEventDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessAuthorizationEventError](src/Aembit/Errors/GetAccessAuthorizationEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AuthorizationEventListDto&gt; GetAccessAuthorizationEvents(GetAccessAuthorizationEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Access Authorization Events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessAuthorizationEvent.GetAccessAuthorizationEvents(
        new GetAccessAuthorizationEventsRequest());
    // TODO: Handle 'response' of type AuthorizationEventListDto
}
catch (ApiException<GetAccessAuthorizationEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessAuthorizationEventsRequest](src/Aembit/Requests/AccessAuthorizationEvent/GetAccessAuthorizationEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthorizationEventListDto](src/Aembit/Models/AuthorizationEventListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessAuthorizationEventsError](src/Aembit/Errors/GetAccessAuthorizationEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AccessConditionApi

> Source: [AccessConditionApi](src/Aembit/Api/AccessConditionApi.cs)

<details>
<summary><code>Task DeleteAccessCondition(DeleteAccessConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a specific Access Condition identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessConditionApi.DeleteAccessCondition(new DeleteAccessConditionRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteAccessConditionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessConditionRequest](src/Aembit/Requests/AccessConditionApi/DeleteAccessConditionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessConditionError](src/Aembit/Errors/DeleteAccessConditionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccessConditionDto&gt; GetAccessCondition(GetAccessConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the Access Condition identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessConditionApi.GetAccessCondition(new GetAccessConditionRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type AccessConditionDto
}
catch (ApiException<GetAccessConditionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessConditionRequest](src/Aembit/Requests/AccessConditionApi/GetAccessConditionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccessConditionDto](src/Aembit/Models/AccessConditionDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessConditionError](src/Aembit/Errors/GetAccessConditionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccessConditionDtoAccessConditionListDto&gt; GetAccessConditions(GetAccessConditionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a page of Aembit Access Conditions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessConditionApi.GetAccessConditions(new GetAccessConditionsRequest());
    // TODO: Handle 'response' of type AccessConditionDtoAccessConditionListDto
}
catch (ApiException<GetAccessConditionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessConditionsRequest](src/Aembit/Requests/AccessConditionApi/GetAccessConditionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccessConditionDtoAccessConditionListDto](src/Aembit/Models/AccessConditionDtoAccessConditionListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessConditionsError](src/Aembit/Errors/GetAccessConditionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccessConditionDto&gt; PatchAccessCondition(PatchAccessConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a specific Access Condition identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessConditionApi.PatchAccessCondition(new PatchAccessConditionRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type AccessConditionDto
}
catch (ApiException<PatchAccessConditionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchAccessConditionRequest](src/Aembit/Requests/AccessConditionApi/PatchAccessConditionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccessConditionDto](src/Aembit/Models/AccessConditionDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchAccessConditionError](src/Aembit/Errors/PatchAccessConditionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccessConditionDto&gt; PostAccessCondition(PostAccessConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an Aembit Access Condition which can then be associated with an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessConditionApi.PostAccessCondition(new PostAccessConditionRequest());
    // TODO: Handle 'response' of type AccessConditionDto
}
catch (ApiException<PostAccessConditionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAccessConditionRequest](src/Aembit/Requests/AccessConditionApi/PostAccessConditionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccessConditionDto](src/Aembit/Models/AccessConditionDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostAccessConditionError](src/Aembit/Errors/PostAccessConditionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccessConditionDto&gt; PutAccessCondition(PutAccessConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a specific Access Condition identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessConditionApi.PutAccessCondition(new PutAccessConditionRequest());
    // TODO: Handle 'response' of type AccessConditionDto
}
catch (ApiException<PutAccessConditionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAccessConditionRequest](src/Aembit/Requests/AccessConditionApi/PutAccessConditionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccessConditionDto](src/Aembit/Models/AccessConditionDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutAccessConditionError](src/Aembit/Errors/PutAccessConditionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AccessConditionV2

> Source: [AccessConditionV2](src/Aembit/Api/AccessConditionV2.cs)

<details>
<summary><code>Task DeleteAccessCondition2(DeleteAccessCondition2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a specific Access Condition identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessConditionV2.DeleteAccessCondition2(new DeleteAccessCondition2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteAccessCondition2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessCondition2Request](src/Aembit/Requests/AccessConditionV2/DeleteAccessCondition2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessCondition2Error](src/Aembit/Errors/DeleteAccessCondition2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2AccessConditionsResponse&gt; GetAccessCondition2(GetAccessCondition2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the Access Condition identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessConditionV2.GetAccessCondition2(new GetAccessCondition2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV2AccessConditionsResponse
}
catch (ApiException<GetAccessCondition2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessCondition2Request](src/Aembit/Requests/AccessConditionV2/GetAccessCondition2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2AccessConditionsResponse](src/Aembit/Models/AnyOf/ApiV2AccessConditionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessCondition2Error](src/Aembit/Errors/GetAccessCondition2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccessConditionV2DtoAccessConditionListDto&gt; GetAccessConditions2(GetAccessConditions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a page of Aembit Access Conditions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessConditionV2.GetAccessConditions2(new GetAccessConditions2Request());
    // TODO: Handle 'response' of type AccessConditionV2DtoAccessConditionListDto
}
catch (ApiException<GetAccessConditions2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessConditions2Request](src/Aembit/Requests/AccessConditionV2/GetAccessConditions2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccessConditionV2DtoAccessConditionListDto](src/Aembit/Models/AccessConditionV2DtoAccessConditionListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessConditions2Error](src/Aembit/Errors/GetAccessConditions2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2AccessConditionsResponse&gt; PatchAccessCondition2(PatchAccessCondition2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a specific Access Condition identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessConditionV2.PatchAccessCondition2(new PatchAccessCondition2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV2AccessConditionsResponse
}
catch (ApiException<PatchAccessCondition2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchAccessCondition2Request](src/Aembit/Requests/AccessConditionV2/PatchAccessCondition2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2AccessConditionsResponse](src/Aembit/Models/AnyOf/ApiV2AccessConditionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchAccessCondition2Error](src/Aembit/Errors/PatchAccessCondition2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2AccessConditionsResponse&gt; PostAccessCondition2(PostAccessCondition2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an Aembit Access Condition which can then be associated with an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessConditionV2.PostAccessCondition2(new PostAccessCondition2Request());
    // TODO: Handle 'response' of type ApiV2AccessConditionsResponse
}
catch (ApiException<PostAccessCondition2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAccessCondition2Request](src/Aembit/Requests/AccessConditionV2/PostAccessCondition2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2AccessConditionsResponse](src/Aembit/Models/AnyOf/ApiV2AccessConditionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostAccessCondition2Error](src/Aembit/Errors/PostAccessCondition2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2AccessConditionsResponse&gt; PutAccessCondition2(PutAccessCondition2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a specific Access Condition identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessConditionV2.PutAccessCondition2(new PutAccessCondition2Request());
    // TODO: Handle 'response' of type ApiV2AccessConditionsResponse
}
catch (ApiException<PutAccessCondition2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAccessCondition2Request](src/Aembit/Requests/AccessConditionV2/PutAccessCondition2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2AccessConditionsResponse](src/Aembit/Models/AnyOf/ApiV2AccessConditionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutAccessCondition2Error](src/Aembit/Errors/PutAccessCondition2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AccessPolicyDeprecated

> Source: [AccessPolicyDeprecated](src/Aembit/Api/AccessPolicyDeprecated.cs)

<details>
<summary><code>Task DeleteAccessPolicy(DeleteAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessPolicyDeprecated.DeleteAccessPolicy(new DeleteAccessPolicyRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteAccessPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessPolicyRequest](src/Aembit/Requests/AccessPolicyDeprecated/DeleteAccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessPolicyError](src/Aembit/Errors/DeleteAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolicyListDto&gt; GetAccessPolicies(GetAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a page of Access Policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyDeprecated.GetAccessPolicies(new GetAccessPoliciesRequest());
    // TODO: Handle 'response' of type PolicyListDto
}
catch (ApiException<GetAccessPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessPoliciesRequest](src/Aembit/Requests/AccessPolicyDeprecated/GetAccessPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolicyListDto](src/Aembit/Models/PolicyListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessPoliciesError](src/Aembit/Errors/GetAccessPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolicyExternalDto&gt; GetAccessPolicy(GetAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the Access Policy identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyDeprecated.GetAccessPolicy(new GetAccessPolicyRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PolicyExternalDto
}
catch (ApiException<GetAccessPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessPolicyRequest](src/Aembit/Requests/AccessPolicyDeprecated/GetAccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolicyExternalDto](src/Aembit/Models/PolicyExternalDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessPolicyError](src/Aembit/Errors/GetAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolicyExternalDto&gt; GetAccessPolicyByWorkloads(GetAccessPolicyByWorkloadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the Access Policy identified by a Client and Server Workload.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyDeprecated.GetAccessPolicyByWorkloads(new GetAccessPolicyByWorkloadsRequest
    {
        ClientWorkloadId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ServerWorkloadId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PolicyExternalDto
}
catch (ApiException<GetAccessPolicyByWorkloadsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessPolicyByWorkloadsRequest](src/Aembit/Requests/AccessPolicyDeprecated/GetAccessPolicyByWorkloadsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolicyExternalDto](src/Aembit/Models/PolicyExternalDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessPolicyByWorkloadsError](src/Aembit/Errors/GetAccessPolicyByWorkloadsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolicyDto&gt; PatchAccessPolicy(PatchAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyDeprecated.PatchAccessPolicy(new PatchAccessPolicyRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PolicyDto
}
catch (ApiException<PatchAccessPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchAccessPolicyRequest](src/Aembit/Requests/AccessPolicyDeprecated/PatchAccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolicyDto](src/Aembit/Models/PolicyDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchAccessPolicyError](src/Aembit/Errors/PatchAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolicyDto&gt; PostAccessPolicy(PostAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyDeprecated.PostAccessPolicy(new PostAccessPolicyRequest());
    // TODO: Handle 'response' of type PolicyDto
}
catch (ApiException<PostAccessPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAccessPolicyRequest](src/Aembit/Requests/AccessPolicyDeprecated/PostAccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolicyDto](src/Aembit/Models/PolicyDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostAccessPolicyError](src/Aembit/Errors/PostAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PostAccessPolicyNote(PostAccessPolicyNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a note to an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessPolicyDeprecated.PostAccessPolicyNote(new PostAccessPolicyNoteRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<PostAccessPolicyNoteError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAccessPolicyNoteRequest](src/Aembit/Requests/AccessPolicyDeprecated/PostAccessPolicyNoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostAccessPolicyNoteError](src/Aembit/Errors/PostAccessPolicyNoteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolicyDto&gt; PutAccessPolicy(PutAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyDeprecated.PutAccessPolicy(new PutAccessPolicyRequest());
    // TODO: Handle 'response' of type PolicyDto
}
catch (ApiException<PutAccessPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAccessPolicyRequest](src/Aembit/Requests/AccessPolicyDeprecated/PutAccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolicyDto](src/Aembit/Models/PolicyDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutAccessPolicyError](src/Aembit/Errors/PutAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AccessPolicyV2

> Source: [AccessPolicyV2](src/Aembit/Api/AccessPolicyV2.cs)

<details>
<summary><code>Task DeleteAccessPolicyV2(DeleteAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessPolicyV2.DeleteAccessPolicyV2(new DeleteAccessPolicyV2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteAccessPolicyV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessPolicyV2Request](src/Aembit/Requests/AccessPolicyV2/DeleteAccessPolicyV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessPolicyV2Error](src/Aembit/Errors/DeleteAccessPolicyV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyDtoListDto&gt; GetAccessPoliciesV2(GetAccessPoliciesV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a page of Access Policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyV2.GetAccessPoliciesV2(new GetAccessPoliciesV2Request());
    // TODO: Handle 'response' of type GetPolicyDtoListDto
}
catch (ApiException<GetAccessPoliciesV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessPoliciesV2Request](src/Aembit/Requests/AccessPolicyV2/GetAccessPoliciesV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyDtoListDto](src/Aembit/Models/GetPolicyDtoListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessPoliciesV2Error](src/Aembit/Errors/GetAccessPoliciesV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyDto&gt; GetAccessPolicyByWorkloadsV2(GetAccessPolicyByWorkloadsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the Access Policy identified by a Client and Server Workload.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyV2.GetAccessPolicyByWorkloadsV2(new GetAccessPolicyByWorkloadsV2Request
    {
        ClientWorkloadId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ServerWorkloadId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type GetPolicyDto
}
catch (ApiException<GetAccessPolicyByWorkloadsV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessPolicyByWorkloadsV2Request](src/Aembit/Requests/AccessPolicyV2/GetAccessPolicyByWorkloadsV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyDto](src/Aembit/Models/GetPolicyDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessPolicyByWorkloadsV2Error](src/Aembit/Errors/GetAccessPolicyByWorkloadsV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolicyNoteDtoListDto&gt; GetAccessPolicyCredentialMappingsV2(GetAccessPolicyCredentialMappingsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves credential mappings of Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyV2.GetAccessPolicyCredentialMappingsV2(
        new GetAccessPolicyCredentialMappingsV2Request { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
    // TODO: Handle 'response' of type PolicyNoteDtoListDto
}
catch (ApiException<GetAccessPolicyCredentialMappingsV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessPolicyCredentialMappingsV2Request](src/Aembit/Requests/AccessPolicyV2/GetAccessPolicyCredentialMappingsV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolicyNoteDtoListDto](src/Aembit/Models/PolicyNoteDtoListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessPolicyCredentialMappingsV2Error](src/Aembit/Errors/GetAccessPolicyCredentialMappingsV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolicyNoteDtoListDto&gt; GetAccessPolicyNotesV2(GetAccessPolicyNotesV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves note information for an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyV2.GetAccessPolicyNotesV2(new GetAccessPolicyNotesV2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type PolicyNoteDtoListDto
}
catch (ApiException<GetAccessPolicyNotesV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessPolicyNotesV2Request](src/Aembit/Requests/AccessPolicyV2/GetAccessPolicyNotesV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolicyNoteDtoListDto](src/Aembit/Models/PolicyNoteDtoListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessPolicyNotesV2Error](src/Aembit/Errors/GetAccessPolicyNotesV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyDto&gt; GetAccessPolicyV2(GetAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the Access Policy identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyV2.GetAccessPolicyV2(new GetAccessPolicyV2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type GetPolicyDto
}
catch (ApiException<GetAccessPolicyV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessPolicyV2Request](src/Aembit/Requests/AccessPolicyV2/GetAccessPolicyV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyDto](src/Aembit/Models/GetPolicyDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAccessPolicyV2Error](src/Aembit/Errors/GetAccessPolicyV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePolicyDto&gt; PatchAccessPolicyV2(PatchAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyV2.PatchAccessPolicyV2(new PatchAccessPolicyV2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type CreatePolicyDto
}
catch (ApiException<PatchAccessPolicyV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchAccessPolicyV2Request](src/Aembit/Requests/AccessPolicyV2/PatchAccessPolicyV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePolicyDto](src/Aembit/Models/CreatePolicyDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchAccessPolicyV2Error](src/Aembit/Errors/PatchAccessPolicyV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PostAccessPolicyNoteV2(PostAccessPolicyNoteV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a note to an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessPolicyV2.PostAccessPolicyNoteV2(new PostAccessPolicyNoteV2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<PostAccessPolicyNoteV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAccessPolicyNoteV2Request](src/Aembit/Requests/AccessPolicyV2/PostAccessPolicyNoteV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostAccessPolicyNoteV2Error](src/Aembit/Errors/PostAccessPolicyNoteV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePolicyDto&gt; PostAccessPolicyV2(PostAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyV2.PostAccessPolicyV2(new PostAccessPolicyV2Request());
    // TODO: Handle 'response' of type CreatePolicyDto
}
catch (ApiException<PostAccessPolicyV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAccessPolicyV2Request](src/Aembit/Requests/AccessPolicyV2/PostAccessPolicyV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePolicyDto](src/Aembit/Models/CreatePolicyDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostAccessPolicyV2Error](src/Aembit/Errors/PostAccessPolicyV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePolicyDto&gt; PutAccessPolicyV2(PutAccessPolicyV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an Access Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicyV2.PutAccessPolicyV2(new PutAccessPolicyV2Request());
    // TODO: Handle 'response' of type CreatePolicyDto
}
catch (ApiException<PutAccessPolicyV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAccessPolicyV2Request](src/Aembit/Requests/AccessPolicyV2/PutAccessPolicyV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePolicyDto](src/Aembit/Models/CreatePolicyDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutAccessPolicyV2Error](src/Aembit/Errors/PutAccessPolicyV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AgentController

> Source: [AgentController](src/Aembit/Api/AgentController.cs)

<details>
<summary><code>Task DeleteAgentController(DeleteAgentControllerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an Agent Controller identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AgentController.DeleteAgentController(new DeleteAgentControllerRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteAgentControllerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAgentControllerRequest](src/Aembit/Requests/AgentController/DeleteAgentControllerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteAgentControllerError](src/Aembit/Errors/DeleteAgentControllerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AgentControllerDto&gt; GetAgentController(GetAgentControllerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get an Agent Controller identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AgentController.GetAgentController(new GetAgentControllerRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type AgentControllerDto
}
catch (ApiException<GetAgentControllerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentControllerRequest](src/Aembit/Requests/AgentController/GetAgentControllerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentControllerDto](src/Aembit/Models/AgentControllerDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAgentControllerError](src/Aembit/Errors/GetAgentControllerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AgentControllerListDto&gt; GetAgentControllers(GetAgentControllersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Agent Controllers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AgentController.GetAgentControllers(new GetAgentControllersRequest());
    // TODO: Handle 'response' of type AgentControllerListDto
}
catch (ApiException<GetAgentControllersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentControllersRequest](src/Aembit/Requests/AgentController/GetAgentControllersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentControllerListDto](src/Aembit/Models/AgentControllerListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAgentControllersError](src/Aembit/Errors/GetAgentControllersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AgentControllerDto&gt; PatchAgentController(PatchAgentControllerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch an Agent Controller identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AgentController.PatchAgentController(new PatchAgentControllerRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type AgentControllerDto
}
catch (ApiException<PatchAgentControllerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchAgentControllerRequest](src/Aembit/Requests/AgentController/PatchAgentControllerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentControllerDto](src/Aembit/Models/AgentControllerDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchAgentControllerError](src/Aembit/Errors/PatchAgentControllerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AgentControllerDto&gt; PostAgentController(PostAgentControllerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an Agent Controller.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AgentController.PostAgentController(new PostAgentControllerRequest());
    // TODO: Handle 'response' of type AgentControllerDto
}
catch (ApiException<PostAgentControllerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAgentControllerRequest](src/Aembit/Requests/AgentController/PostAgentControllerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentControllerDto](src/Aembit/Models/AgentControllerDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostAgentControllerError](src/Aembit/Errors/PostAgentControllerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AgentControllerDeviceCodeDto&gt; PostAgentControllerDeviceCode(PostAgentControllerDeviceCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generate a Device Code for an Agent Controller.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AgentController.PostAgentControllerDeviceCode(new PostAgentControllerDeviceCodeRequest
    {
        AgentControllerExternalId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type AgentControllerDeviceCodeDto
}
catch (ApiException<PostAgentControllerDeviceCodeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAgentControllerDeviceCodeRequest](src/Aembit/Requests/AgentController/PostAgentControllerDeviceCodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentControllerDeviceCodeDto](src/Aembit/Models/AgentControllerDeviceCodeDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostAgentControllerDeviceCodeError](src/Aembit/Errors/PostAgentControllerDeviceCodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AgentControllerDto&gt; PutAgentController(PutAgentControllerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an Agent Controller.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AgentController.PutAgentController(new PutAgentControllerRequest());
    // TODO: Handle 'response' of type AgentControllerDto
}
catch (ApiException<PutAgentControllerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAgentControllerRequest](src/Aembit/Requests/AgentController/PutAgentControllerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentControllerDto](src/Aembit/Models/AgentControllerDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutAgentControllerError](src/Aembit/Errors/PutAgentControllerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AuditLog

> Source: [AuditLog](src/Aembit/Api/AuditLog.cs)

<details>
<summary><code>Task&lt;AuditLogDto&gt; GetAuditLog(GetAuditLogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get an Audit Log event identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AuditLog.GetAuditLog(new GetAuditLogRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type AuditLogDto
}
catch (ApiException<GetAuditLogError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAuditLogRequest](src/Aembit/Requests/AuditLog/GetAuditLogRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuditLogDto](src/Aembit/Models/AuditLogDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAuditLogError](src/Aembit/Errors/GetAuditLogError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AuditLogListDto&gt; GetAuditLogs(GetAuditLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Audit Log events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AuditLog.GetAuditLogs(new GetAuditLogsRequest());
    // TODO: Handle 'response' of type AuditLogListDto
}
catch (ApiException<GetAuditLogsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAuditLogsRequest](src/Aembit/Requests/AuditLog/GetAuditLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuditLogListDto](src/Aembit/Models/AuditLogListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetAuditLogsError](src/Aembit/Errors/GetAuditLogsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Auth

> Source: [Auth](src/Aembit/Api/Auth.cs)

<details>
<summary><code>Task&lt;TokenDto&gt; EdgeApiAuth(EdgeApiAuthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Bootstraps a session with the Aembit Edge API. This endpoint authenticates a Client Workload by
verifying its identity against a specific Aembit Trust Provider. The Trust Provider must be configured in the
Aembit Console to match the environment where the workload is running. Supported Trust Provider types include
AWS Metadata Service, AWS Role, GCP Identity Token, GitHub Action ID Token, GitLab Job ID Token, Kubernetes Service Account,
OIDC ID Token, and Terraform Cloud Identity Token.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Auth.EdgeApiAuth(new EdgeApiAuthRequest());
    // TODO: Handle 'response' of type TokenDto
}
catch (ApiException<EdgeApiAuthError> ex)
{
    if (ex.Error.TryGetGenericResponseDto(out var error))
    {
        // TODO: Handle 'error' of type GenericResponseDto
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EdgeApiAuthRequest](src/Aembit/Requests/Auth/EdgeApiAuthRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TokenDto](src/Aembit/Models/TokenDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[EdgeApiAuthError](src/Aembit/Errors/EdgeApiAuthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ClientWorkload

> Source: [ClientWorkload](src/Aembit/Api/ClientWorkload.cs)

<details>
<summary><code>Task DeleteClientWorkload(DeleteClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Client Workload identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClientWorkload.DeleteClientWorkload(new DeleteClientWorkloadRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteClientWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteClientWorkloadRequest](src/Aembit/Requests/ClientWorkload/DeleteClientWorkloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteClientWorkloadError](src/Aembit/Errors/DeleteClientWorkloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ClientIdentifierExternalDto&gt;&gt; GetClientIdentifiers(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get list of client identifier objects

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientWorkload.GetClientIdentifiers();
    // TODO: Handle 'response' of type IReadOnlyList<ClientIdentifierExternalDto>
}
catch (ApiException<GetClientIdentifiersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ClientIdentifierExternalDto](src/Aembit/Models/ClientIdentifierExternalDto.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetClientIdentifiersError](src/Aembit/Errors/GetClientIdentifiersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ClientWorkloadExternalDto&gt; GetClientWorkload(GetClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Client Workload identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientWorkload.GetClientWorkload(new GetClientWorkloadRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ClientWorkloadExternalDto
}
catch (ApiException<GetClientWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientWorkloadRequest](src/Aembit/Requests/ClientWorkload/GetClientWorkloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ClientWorkloadExternalDto](src/Aembit/Models/ClientWorkloadExternalDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetClientWorkloadError](src/Aembit/Errors/GetClientWorkloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ClientWorkloadListDto&gt; GetClientWorkloads(GetClientWorkloadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Client Workloads.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientWorkload.GetClientWorkloads(new GetClientWorkloadsRequest());
    // TODO: Handle 'response' of type ClientWorkloadListDto
}
catch (ApiException<GetClientWorkloadsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientWorkloadsRequest](src/Aembit/Requests/ClientWorkload/GetClientWorkloadsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ClientWorkloadListDto](src/Aembit/Models/ClientWorkloadListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetClientWorkloadsError](src/Aembit/Errors/GetClientWorkloadsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ClientWorkloadExternalDto&gt; PatchClientWorkload(PatchClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Client Workload.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientWorkload.PatchClientWorkload(new PatchClientWorkloadRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ClientWorkloadExternalDto
}
catch (ApiException<PatchClientWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchClientWorkloadRequest](src/Aembit/Requests/ClientWorkload/PatchClientWorkloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ClientWorkloadExternalDto](src/Aembit/Models/ClientWorkloadExternalDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchClientWorkloadError](src/Aembit/Errors/PatchClientWorkloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ClientWorkloadExternalDto&gt; PostClientWorkload(PostClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Client Workload.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientWorkload.PostClientWorkload(new PostClientWorkloadRequest());
    // TODO: Handle 'response' of type ClientWorkloadExternalDto
}
catch (ApiException<PostClientWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostClientWorkloadRequest](src/Aembit/Requests/ClientWorkload/PostClientWorkloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ClientWorkloadExternalDto](src/Aembit/Models/ClientWorkloadExternalDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostClientWorkloadError](src/Aembit/Errors/PostClientWorkloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ClientWorkloadExternalDto&gt; PutClientWorkload(PutClientWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Client Workload.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientWorkload.PutClientWorkload(new PutClientWorkloadRequest());
    // TODO: Handle 'response' of type ClientWorkloadExternalDto
}
catch (ApiException<PutClientWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutClientWorkloadRequest](src/Aembit/Requests/ClientWorkload/PutClientWorkloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ClientWorkloadExternalDto](src/Aembit/Models/ClientWorkloadExternalDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutClientWorkloadError](src/Aembit/Errors/PutClientWorkloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Compliance

> Source: [Compliance](src/Aembit/Api/Compliance.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;SettingDto&gt;&gt; GetComplianceSettings(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets global compliance settings which control the rules for creating access policy and other entities

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Compliance.GetComplianceSettings();
    // TODO: Handle 'response' of type IReadOnlyList<SettingDto>
}
catch (ApiException<GetComplianceSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[SettingDto](src/Aembit/Models/SettingDto.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetComplianceSettingsError](src/Aembit/Errors/GetComplianceSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SettingDto&gt; UpdateComplianceSetting(UpdateComplianceSettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Compliance.UpdateComplianceSetting(new UpdateComplianceSettingRequest());
    // TODO: Handle 'response' of type SettingDto
}
catch (ApiException<UpdateComplianceSettingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateComplianceSettingRequest](src/Aembit/Requests/Compliance/UpdateComplianceSettingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SettingDto](src/Aembit/Models/SettingDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[UpdateComplianceSettingError](src/Aembit/Errors/UpdateComplianceSettingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ContentSecurityApi

> Source: [ContentSecurityApi](src/Aembit/Api/ContentSecurityApi.cs)

<details>
<summary><code>Task DeleteContentSecurity(DeleteContentSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Content Security identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContentSecurityApi.DeleteContentSecurity(new DeleteContentSecurityRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteContentSecurityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContentSecurityRequest](src/Aembit/Requests/ContentSecurityApi/DeleteContentSecurityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteContentSecurityError](src/Aembit/Errors/DeleteContentSecurityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1ContentSecurityResponse&gt; GetContentSecurity(GetContentSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Content Security identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ContentSecurityApi.GetContentSecurity(new GetContentSecurityRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV1ContentSecurityResponse
}
catch (ApiException<GetContentSecurityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContentSecurityRequest](src/Aembit/Requests/ContentSecurityApi/GetContentSecurityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1ContentSecurityResponse](src/Aembit/Models/AnyOf/ApiV1ContentSecurityResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetContentSecurityError](src/Aembit/Errors/GetContentSecurityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContentSecurityDtoListDto&gt; GetContentSecurityList(GetContentSecurityListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Content Security.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ContentSecurityApi.GetContentSecurityList(new GetContentSecurityListRequest());
    // TODO: Handle 'response' of type ContentSecurityDtoListDto
}
catch (ApiException<GetContentSecurityListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContentSecurityListRequest](src/Aembit/Requests/ContentSecurityApi/GetContentSecurityListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContentSecurityDtoListDto](src/Aembit/Models/ContentSecurityDtoListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetContentSecurityListError](src/Aembit/Errors/GetContentSecurityListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1ContentSecurityResponse&gt; PatchContentSecurity(PatchContentSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Content Security identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ContentSecurityApi.PatchContentSecurity(new PatchContentSecurityRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV1ContentSecurityResponse
}
catch (ApiException<PatchContentSecurityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchContentSecurityRequest](src/Aembit/Requests/ContentSecurityApi/PatchContentSecurityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1ContentSecurityResponse](src/Aembit/Models/AnyOf/ApiV1ContentSecurityResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchContentSecurityError](src/Aembit/Errors/PatchContentSecurityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1ContentSecurityResponse&gt; PostContentSecurity(PostContentSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Content Security.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ContentSecurityApi.PostContentSecurity(new PostContentSecurityRequest());
    // TODO: Handle 'response' of type ApiV1ContentSecurityResponse
}
catch (ApiException<PostContentSecurityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostContentSecurityRequest](src/Aembit/Requests/ContentSecurityApi/PostContentSecurityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1ContentSecurityResponse](src/Aembit/Models/AnyOf/ApiV1ContentSecurityResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostContentSecurityError](src/Aembit/Errors/PostContentSecurityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1ContentSecurityResponse&gt; PutContentSecurity(PutContentSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Content Security.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ContentSecurityApi.PutContentSecurity(new PutContentSecurityRequest());
    // TODO: Handle 'response' of type ApiV1ContentSecurityResponse
}
catch (ApiException<PutContentSecurityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutContentSecurityRequest](src/Aembit/Requests/ContentSecurityApi/PutContentSecurityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1ContentSecurityResponse](src/Aembit/Models/AnyOf/ApiV1ContentSecurityResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutContentSecurityError](src/Aembit/Errors/PutContentSecurityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CredentialProviderDeprecated

> Source: [CredentialProviderDeprecated](src/Aembit/Api/CredentialProviderDeprecated.cs)

<details>
<summary><code>Task DeleteCredentialProvider(DeleteCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Credential Provider identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CredentialProviderDeprecated.DeleteCredentialProvider(new DeleteCredentialProviderRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteCredentialProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCredentialProviderRequest](src/Aembit/Requests/CredentialProviderDeprecated/DeleteCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteCredentialProviderError](src/Aembit/Errors/DeleteCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CredentialProviderUidto&gt; GetCredentialProvider(GetCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Credential Provider identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderDeprecated.GetCredentialProvider(new GetCredentialProviderRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type CredentialProviderUidto
}
catch (ApiException<GetCredentialProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialProviderRequest](src/Aembit/Requests/CredentialProviderDeprecated/GetCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CredentialProviderUidto](src/Aembit/Models/CredentialProviderUidto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetCredentialProviderError](src/Aembit/Errors/GetCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCredentialProviderAuthorization(GetCredentialProviderAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Credential Provider Authorization URL identified by the Credential Provider ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CredentialProviderDeprecated.GetCredentialProviderAuthorization(
        new GetCredentialProviderAuthorizationRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
}
catch (ApiException<GetCredentialProviderAuthorizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialProviderAuthorizationRequest](src/Aembit/Requests/CredentialProviderDeprecated/GetCredentialProviderAuthorizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetCredentialProviderAuthorizationError](src/Aembit/Errors/GetCredentialProviderAuthorizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GenericResponseDto&gt; GetCredentialProviderVerification(GetCredentialProviderVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Verify the Credential Provider will successfully return a credential.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderDeprecated.GetCredentialProviderVerification(
        new GetCredentialProviderVerificationRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
    // TODO: Handle 'response' of type GenericResponseDto
}
catch (ApiException<GetCredentialProviderVerificationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialProviderVerificationRequest](src/Aembit/Requests/CredentialProviderDeprecated/GetCredentialProviderVerificationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GenericResponseDto](src/Aembit/Models/GenericResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetCredentialProviderVerificationError](src/Aembit/Errors/GetCredentialProviderVerificationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CredentialProviderUidtoCredentialProviderListDto&gt; GetCredentialProviders(GetCredentialProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Credential Providers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderDeprecated.GetCredentialProviders(
        new GetCredentialProvidersRequest());
    // TODO: Handle 'response' of type CredentialProviderUidtoCredentialProviderListDto
}
catch (ApiException<GetCredentialProvidersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialProvidersRequest](src/Aembit/Requests/CredentialProviderDeprecated/GetCredentialProvidersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CredentialProviderUidtoCredentialProviderListDto](src/Aembit/Models/CredentialProviderUidtoCredentialProviderListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetCredentialProvidersError](src/Aembit/Errors/GetCredentialProvidersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CredentialProviderUidto&gt; PatchCredentialProvider(PatchCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Credential Provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderDeprecated.PatchCredentialProvider(new PatchCredentialProviderRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type CredentialProviderUidto
}
catch (ApiException<PatchCredentialProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchCredentialProviderRequest](src/Aembit/Requests/CredentialProviderDeprecated/PatchCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CredentialProviderUidto](src/Aembit/Models/CredentialProviderUidto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchCredentialProviderError](src/Aembit/Errors/PatchCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CredentialProviderUidto&gt; PostCredentialProvider(PostCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Credential Provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderDeprecated.PostCredentialProvider(
        new PostCredentialProviderRequest());
    // TODO: Handle 'response' of type CredentialProviderUidto
}
catch (ApiException<PostCredentialProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostCredentialProviderRequest](src/Aembit/Requests/CredentialProviderDeprecated/PostCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CredentialProviderUidto](src/Aembit/Models/CredentialProviderUidto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostCredentialProviderError](src/Aembit/Errors/PostCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CredentialProviderUidto&gt; PutCredentialProvider(PutCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Credential Provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderDeprecated.PutCredentialProvider(new PutCredentialProviderRequest());
    // TODO: Handle 'response' of type CredentialProviderUidto
}
catch (ApiException<PutCredentialProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutCredentialProviderRequest](src/Aembit/Requests/CredentialProviderDeprecated/PutCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CredentialProviderUidto](src/Aembit/Models/CredentialProviderUidto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutCredentialProviderError](src/Aembit/Errors/PutCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CredentialProviderIntegration

> Source: [CredentialProviderIntegration](src/Aembit/Api/CredentialProviderIntegration.cs)

<details>
<summary><code>Task DeleteCredentialProviderIntegration(DeleteCredentialProviderIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Credential Provider Integration identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CredentialProviderIntegration.DeleteCredentialProviderIntegration(
        new DeleteCredentialProviderIntegrationRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
}
catch (ApiException<DeleteCredentialProviderIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCredentialProviderIntegrationRequest](src/Aembit/Requests/CredentialProviderIntegration/DeleteCredentialProviderIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteCredentialProviderIntegrationError](src/Aembit/Errors/DeleteCredentialProviderIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1CredentialIntegrationsResponse&gt; GetCredentialProviderIntegration(GetCredentialProviderIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Credential Provider Integration identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderIntegration.GetCredentialProviderIntegration(
        new GetCredentialProviderIntegrationRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
    // TODO: Handle 'response' of type ApiV1CredentialIntegrationsResponse
}
catch (ApiException<GetCredentialProviderIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialProviderIntegrationRequest](src/Aembit/Requests/CredentialProviderIntegration/GetCredentialProviderIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1CredentialIntegrationsResponse](src/Aembit/Models/AnyOf/ApiV1CredentialIntegrationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetCredentialProviderIntegrationError](src/Aembit/Errors/GetCredentialProviderIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;GuidStringKeyValuePairDto&gt;&gt; GetCredentialProviderIntegrationList(GetCredentialProviderIntegrationListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of Credential Provider Integrations by type. The most common usage is to populate a dropdown or selection list in the UI.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderIntegration.GetCredentialProviderIntegrationList(
        new GetCredentialProviderIntegrationListRequest { Type = CredentialProviderIntegrationType.GitLab });
    // TODO: Handle 'response' of type IReadOnlyList<GuidStringKeyValuePairDto>
}
catch (ApiException<GetCredentialProviderIntegrationListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialProviderIntegrationListRequest](src/Aembit/Requests/CredentialProviderIntegration/GetCredentialProviderIntegrationListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[GuidStringKeyValuePairDto](src/Aembit/Models/GuidStringKeyValuePairDto.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetCredentialProviderIntegrationListError](src/Aembit/Errors/GetCredentialProviderIntegrationListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCredentialProviderIntegrationDtoListDto&gt; GetCredentialProviderIntegrations(GetCredentialProviderIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Credential Provider Integrations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderIntegration.GetCredentialProviderIntegrations(
        new GetCredentialProviderIntegrationsRequest());
    // TODO: Handle 'response' of type ListCredentialProviderIntegrationDtoListDto
}
catch (ApiException<GetCredentialProviderIntegrationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialProviderIntegrationsRequest](src/Aembit/Requests/CredentialProviderIntegration/GetCredentialProviderIntegrationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCredentialProviderIntegrationDtoListDto](src/Aembit/Models/ListCredentialProviderIntegrationDtoListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetCredentialProviderIntegrationsError](src/Aembit/Errors/GetCredentialProviderIntegrationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1CredentialIntegrationsResponse&gt; PatchCredentialProviderIntegration(PatchCredentialProviderIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Credential Provider Integration identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderIntegration.PatchCredentialProviderIntegration(
        new PatchCredentialProviderIntegrationRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
    // TODO: Handle 'response' of type ApiV1CredentialIntegrationsResponse
}
catch (ApiException<PatchCredentialProviderIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchCredentialProviderIntegrationRequest](src/Aembit/Requests/CredentialProviderIntegration/PatchCredentialProviderIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1CredentialIntegrationsResponse](src/Aembit/Models/AnyOf/ApiV1CredentialIntegrationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchCredentialProviderIntegrationError](src/Aembit/Errors/PatchCredentialProviderIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1CredentialIntegrationsResponse&gt; PostCredentialProviderIntegration(PostCredentialProviderIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Credential Provider Integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderIntegration.PostCredentialProviderIntegration(
        new PostCredentialProviderIntegrationRequest());
    // TODO: Handle 'response' of type ApiV1CredentialIntegrationsResponse
}
catch (ApiException<PostCredentialProviderIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostCredentialProviderIntegrationRequest](src/Aembit/Requests/CredentialProviderIntegration/PostCredentialProviderIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1CredentialIntegrationsResponse](src/Aembit/Models/AnyOf/ApiV1CredentialIntegrationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostCredentialProviderIntegrationError](src/Aembit/Errors/PostCredentialProviderIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1CredentialIntegrationsResponse&gt; PutCredentialProviderIntegration(PutCredentialProviderIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Credential Provider Integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderIntegration.PutCredentialProviderIntegration(
        new PutCredentialProviderIntegrationRequest());
    // TODO: Handle 'response' of type ApiV1CredentialIntegrationsResponse
}
catch (ApiException<PutCredentialProviderIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutCredentialProviderIntegrationRequest](src/Aembit/Requests/CredentialProviderIntegration/PutCredentialProviderIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1CredentialIntegrationsResponse](src/Aembit/Models/AnyOf/ApiV1CredentialIntegrationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutCredentialProviderIntegrationError](src/Aembit/Errors/PutCredentialProviderIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CredentialProviderV2

> Source: [CredentialProviderV2](src/Aembit/Api/CredentialProviderV2.cs)

<details>
<summary><code>Task DeleteCredentialProvider2(DeleteCredentialProvider2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Credential Provider identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CredentialProviderV2.DeleteCredentialProvider2(new DeleteCredentialProvider2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteCredentialProvider2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCredentialProvider2Request](src/Aembit/Requests/CredentialProviderV2/DeleteCredentialProvider2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteCredentialProvider2Error](src/Aembit/Errors/DeleteCredentialProvider2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCredentialProviderAuthorizationV2(GetCredentialProviderAuthorizationV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Credential Provider Authorization URL identified by the Credential Provider ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CredentialProviderV2.GetCredentialProviderAuthorizationV2(
        new GetCredentialProviderAuthorizationV2Request { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
}
catch (ApiException<GetCredentialProviderAuthorizationV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialProviderAuthorizationV2Request](src/Aembit/Requests/CredentialProviderV2/GetCredentialProviderAuthorizationV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetCredentialProviderAuthorizationV2Error](src/Aembit/Errors/GetCredentialProviderAuthorizationV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GenericResponseDto&gt; GetCredentialProviderVerificationV2(GetCredentialProviderVerificationV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Verify the Credential Provider will successfully return a credential.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderV2.GetCredentialProviderVerificationV2(
        new GetCredentialProviderVerificationV2Request { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
    // TODO: Handle 'response' of type GenericResponseDto
}
catch (ApiException<GetCredentialProviderVerificationV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialProviderVerificationV2Request](src/Aembit/Requests/CredentialProviderV2/GetCredentialProviderVerificationV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GenericResponseDto](src/Aembit/Models/GenericResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetCredentialProviderVerificationV2Error](src/Aembit/Errors/GetCredentialProviderVerificationV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2CredentialProvidersResponse&gt; GetCredentialProvider2(GetCredentialProvider2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Credential Provider identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderV2.GetCredentialProvider2(new GetCredentialProvider2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV2CredentialProvidersResponse
}
catch (ApiException<GetCredentialProvider2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialProvider2Request](src/Aembit/Requests/CredentialProviderV2/GetCredentialProvider2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2CredentialProvidersResponse](src/Aembit/Models/AnyOf/ApiV2CredentialProvidersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetCredentialProvider2Error](src/Aembit/Errors/GetCredentialProvider2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CredentialProviderV2DtoCredentialProviderListDto&gt; GetCredentialProvidersV2(GetCredentialProvidersV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Credential Providers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderV2.GetCredentialProvidersV2(new GetCredentialProvidersV2Request());
    // TODO: Handle 'response' of type CredentialProviderV2DtoCredentialProviderListDto
}
catch (ApiException<GetCredentialProvidersV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialProvidersV2Request](src/Aembit/Requests/CredentialProviderV2/GetCredentialProvidersV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CredentialProviderV2DtoCredentialProviderListDto](src/Aembit/Models/CredentialProviderV2DtoCredentialProviderListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetCredentialProvidersV2Error](src/Aembit/Errors/GetCredentialProvidersV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2CredentialProvidersResponse&gt; PatchCredentialProviderV2(PatchCredentialProviderV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Credential Provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderV2.PatchCredentialProviderV2(new PatchCredentialProviderV2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV2CredentialProvidersResponse
}
catch (ApiException<PatchCredentialProviderV2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchCredentialProviderV2Request](src/Aembit/Requests/CredentialProviderV2/PatchCredentialProviderV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2CredentialProvidersResponse](src/Aembit/Models/AnyOf/ApiV2CredentialProvidersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchCredentialProviderV2Error](src/Aembit/Errors/PatchCredentialProviderV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2CredentialProvidersResponse&gt; PostCredentialProvider2(PostCredentialProvider2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Credential Provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderV2.PostCredentialProvider2(new PostCredentialProvider2Request());
    // TODO: Handle 'response' of type ApiV2CredentialProvidersResponse
}
catch (ApiException<PostCredentialProvider2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostCredentialProvider2Request](src/Aembit/Requests/CredentialProviderV2/PostCredentialProvider2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2CredentialProvidersResponse](src/Aembit/Models/AnyOf/ApiV2CredentialProvidersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostCredentialProvider2Error](src/Aembit/Errors/PostCredentialProvider2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2CredentialProvidersResponse&gt; PutCredentialProvider2(PutCredentialProvider2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Credential Provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CredentialProviderV2.PutCredentialProvider2(new PutCredentialProvider2Request());
    // TODO: Handle 'response' of type ApiV2CredentialProvidersResponse
}
catch (ApiException<PutCredentialProvider2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutCredentialProvider2Request](src/Aembit/Requests/CredentialProviderV2/PutCredentialProvider2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2CredentialProvidersResponse](src/Aembit/Models/AnyOf/ApiV2CredentialProvidersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutCredentialProvider2Error](src/Aembit/Errors/PutCredentialProvider2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Credentials

> Source: [Credentials](src/Aembit/Api/Credentials.cs)

<details>
<summary><code>Task&lt;CredentialsResponse&gt; EdgeApiGetCredentials(EdgeApiGetCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves credentials for a Client Workload based on configured Access Policies

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Credentials.EdgeApiGetCredentials(new EdgeApiGetCredentialsRequest());
    // TODO: Handle 'response' of type CredentialsResponse
}
catch (ApiException<EdgeApiGetCredentialsError> ex)
{
    if (ex.Error.TryGetGenericResponseDto(out var error))
    {
        // TODO: Handle 'error' of type GenericResponseDto
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EdgeApiGetCredentialsRequest](src/Aembit/Requests/Credentials/EdgeApiGetCredentialsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CredentialsResponse](src/Aembit/Models/CredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[EdgeApiGetCredentialsError](src/Aembit/Errors/EdgeApiGetCredentialsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DiscoveryIntegration

> Source: [DiscoveryIntegration](src/Aembit/Api/DiscoveryIntegration.cs)

<details>
<summary><code>Task DeleteDiscoveryIntegration(DeleteDiscoveryIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an Integration as identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DiscoveryIntegration.DeleteDiscoveryIntegration(new DeleteDiscoveryIntegrationRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteDiscoveryIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDiscoveryIntegrationRequest](src/Aembit/Requests/DiscoveryIntegration/DeleteDiscoveryIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteDiscoveryIntegrationError](src/Aembit/Errors/DeleteDiscoveryIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DiscoveryIntegrationDto&gt; GetDiscoveryIntegration(GetDiscoveryIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get an Integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DiscoveryIntegration.GetDiscoveryIntegration(new GetDiscoveryIntegrationRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type DiscoveryIntegrationDto
}
catch (ApiException<GetDiscoveryIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDiscoveryIntegrationRequest](src/Aembit/Requests/DiscoveryIntegration/GetDiscoveryIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DiscoveryIntegrationDto](src/Aembit/Models/DiscoveryIntegrationDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetDiscoveryIntegrationError](src/Aembit/Errors/GetDiscoveryIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DiscoveryIntegrationListDto&gt; GetDiscoveryIntegrations(GetDiscoveryIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Integrations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DiscoveryIntegration.GetDiscoveryIntegrations(new GetDiscoveryIntegrationsRequest());
    // TODO: Handle 'response' of type DiscoveryIntegrationListDto
}
catch (ApiException<GetDiscoveryIntegrationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDiscoveryIntegrationsRequest](src/Aembit/Requests/DiscoveryIntegration/GetDiscoveryIntegrationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DiscoveryIntegrationListDto](src/Aembit/Models/DiscoveryIntegrationListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetDiscoveryIntegrationsError](src/Aembit/Errors/GetDiscoveryIntegrationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DiscoveryIntegrationDto&gt; PatchDiscoveryIntegration(PatchDiscoveryIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch an Integration as identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DiscoveryIntegration.PatchDiscoveryIntegration(new PatchDiscoveryIntegrationRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type DiscoveryIntegrationDto
}
catch (ApiException<PatchDiscoveryIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchDiscoveryIntegrationRequest](src/Aembit/Requests/DiscoveryIntegration/PatchDiscoveryIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DiscoveryIntegrationDto](src/Aembit/Models/DiscoveryIntegrationDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchDiscoveryIntegrationError](src/Aembit/Errors/PatchDiscoveryIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DiscoveryIntegrationDto&gt; PostDiscoveryIntegration(PostDiscoveryIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an Integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DiscoveryIntegration.PostDiscoveryIntegration(new PostDiscoveryIntegrationRequest());
    // TODO: Handle 'response' of type DiscoveryIntegrationDto
}
catch (ApiException<PostDiscoveryIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostDiscoveryIntegrationRequest](src/Aembit/Requests/DiscoveryIntegration/PostDiscoveryIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DiscoveryIntegrationDto](src/Aembit/Models/DiscoveryIntegrationDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostDiscoveryIntegrationError](src/Aembit/Errors/PostDiscoveryIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DiscoveryIntegrationDto&gt; PutDiscoveryIntegration(PutDiscoveryIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an Integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DiscoveryIntegration.PutDiscoveryIntegration(new PutDiscoveryIntegrationRequest());
    // TODO: Handle 'response' of type DiscoveryIntegrationDto
}
catch (ApiException<PutDiscoveryIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDiscoveryIntegrationRequest](src/Aembit/Requests/DiscoveryIntegration/PutDiscoveryIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DiscoveryIntegrationDto](src/Aembit/Models/DiscoveryIntegrationDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutDiscoveryIntegrationError](src/Aembit/Errors/PutDiscoveryIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DiscoveryServerWorkloadDraft

> Source: [DiscoveryServerWorkloadDraft](src/Aembit/Api/DiscoveryServerWorkloadDraft.cs)

<details>
<summary><code>Task GetApiAlphaServerWorkloadDraftsById(GetApiAlphaServerWorkloadDraftsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DiscoveryServerWorkloadDraft.GetApiAlphaServerWorkloadDraftsById(
        new GetApiAlphaServerWorkloadDraftsByIdRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiAlphaServerWorkloadDraftsByIdRequest](src/Aembit/Requests/DiscoveryServerWorkloadDraft/GetApiAlphaServerWorkloadDraftsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Aembit/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Health

> Source: [Health](src/Aembit/Api/Health.cs)

<details>
<summary><code>Task&lt;HealthDto&gt; GetHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the health of the Aembit Cloud API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Health.GetHealth();
    // TODO: Handle 'response' of type HealthDto
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[HealthDto](src/Aembit/Models/HealthDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Aembit/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## IntegrationApi

> Source: [IntegrationApi](src/Aembit/Api/IntegrationApi.cs)

<details>
<summary><code>Task DeleteIntegration(DeleteIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an Integration as identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IntegrationApi.DeleteIntegration(new DeleteIntegrationRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIntegrationRequest](src/Aembit/Requests/IntegrationApi/DeleteIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteIntegrationError](src/Aembit/Errors/DeleteIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IntegrationDto&gt; GetIntegration(GetIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get an Integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IntegrationApi.GetIntegration(new GetIntegrationRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type IntegrationDto
}
catch (ApiException<GetIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIntegrationRequest](src/Aembit/Requests/IntegrationApi/GetIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[IntegrationDto](src/Aembit/Models/IntegrationDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetIntegrationError](src/Aembit/Errors/GetIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IntegrationDtoIntegrationListDto&gt; GetIntegrations(GetIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Integrations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IntegrationApi.GetIntegrations(new GetIntegrationsRequest());
    // TODO: Handle 'response' of type IntegrationDtoIntegrationListDto
}
catch (ApiException<GetIntegrationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIntegrationsRequest](src/Aembit/Requests/IntegrationApi/GetIntegrationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[IntegrationDtoIntegrationListDto](src/Aembit/Models/IntegrationDtoIntegrationListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetIntegrationsError](src/Aembit/Errors/GetIntegrationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IntegrationDto&gt; PatchIntegration(PatchIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch an Integration as identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IntegrationApi.PatchIntegration(new PatchIntegrationRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type IntegrationDto
}
catch (ApiException<PatchIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchIntegrationRequest](src/Aembit/Requests/IntegrationApi/PatchIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[IntegrationDto](src/Aembit/Models/IntegrationDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchIntegrationError](src/Aembit/Errors/PatchIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IntegrationDto&gt; PostIntegration(PostIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an Integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IntegrationApi.PostIntegration(new PostIntegrationRequest());
    // TODO: Handle 'response' of type IntegrationDto
}
catch (ApiException<PostIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostIntegrationRequest](src/Aembit/Requests/IntegrationApi/PostIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[IntegrationDto](src/Aembit/Models/IntegrationDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostIntegrationError](src/Aembit/Errors/PostIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IntegrationDto&gt; PutIntegration(PutIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an Integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IntegrationApi.PutIntegration(new PutIntegrationRequest());
    // TODO: Handle 'response' of type IntegrationDto
}
catch (ApiException<PutIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutIntegrationRequest](src/Aembit/Requests/IntegrationApi/PutIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[IntegrationDto](src/Aembit/Models/IntegrationDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutIntegrationError](src/Aembit/Errors/PutIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## IntegrationV2

> Source: [IntegrationV2](src/Aembit/Api/IntegrationV2.cs)

<details>
<summary><code>Task DeleteIntegration2(DeleteIntegration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an Integration as identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IntegrationV2.DeleteIntegration2(new DeleteIntegration2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteIntegration2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIntegration2Request](src/Aembit/Requests/IntegrationV2/DeleteIntegration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteIntegration2Error](src/Aembit/Errors/DeleteIntegration2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2IntegrationsResponse&gt; GetIntegration2(GetIntegration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get an Integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IntegrationV2.GetIntegration2(new GetIntegration2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV2IntegrationsResponse
}
catch (ApiException<GetIntegration2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIntegration2Request](src/Aembit/Requests/IntegrationV2/GetIntegration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2IntegrationsResponse](src/Aembit/Models/AnyOf/ApiV2IntegrationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetIntegration2Error](src/Aembit/Errors/GetIntegration2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IntegrationV2DtoIntegrationListDto&gt; GetIntegrations2(GetIntegrations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Integrations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IntegrationV2.GetIntegrations2(new GetIntegrations2Request());
    // TODO: Handle 'response' of type IntegrationV2DtoIntegrationListDto
}
catch (ApiException<GetIntegrations2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIntegrations2Request](src/Aembit/Requests/IntegrationV2/GetIntegrations2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[IntegrationV2DtoIntegrationListDto](src/Aembit/Models/IntegrationV2DtoIntegrationListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetIntegrations2Error](src/Aembit/Errors/GetIntegrations2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2IntegrationsResponse&gt; PatchIntegration2(PatchIntegration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch an Integration as identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IntegrationV2.PatchIntegration2(new PatchIntegration2Request
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV2IntegrationsResponse
}
catch (ApiException<PatchIntegration2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchIntegration2Request](src/Aembit/Requests/IntegrationV2/PatchIntegration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2IntegrationsResponse](src/Aembit/Models/AnyOf/ApiV2IntegrationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchIntegration2Error](src/Aembit/Errors/PatchIntegration2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2IntegrationsResponse&gt; PostIntegration2(PostIntegration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an Integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IntegrationV2.PostIntegration2(new PostIntegration2Request());
    // TODO: Handle 'response' of type ApiV2IntegrationsResponse
}
catch (ApiException<PostIntegration2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostIntegration2Request](src/Aembit/Requests/IntegrationV2/PostIntegration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2IntegrationsResponse](src/Aembit/Models/AnyOf/ApiV2IntegrationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostIntegration2Error](src/Aembit/Errors/PostIntegration2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV2IntegrationsResponse&gt; PutIntegration2(PutIntegration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an Integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IntegrationV2.PutIntegration2(new PutIntegration2Request());
    // TODO: Handle 'response' of type ApiV2IntegrationsResponse
}
catch (ApiException<PutIntegration2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutIntegration2Request](src/Aembit/Requests/IntegrationV2/PutIntegration2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV2IntegrationsResponse](src/Aembit/Models/AnyOf/ApiV2IntegrationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutIntegration2Error](src/Aembit/Errors/PutIntegration2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LogStreamApi

> Source: [LogStreamApi](src/Aembit/Api/LogStreamApi.cs)

<details>
<summary><code>Task DeleteLogStream(DeleteLogStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Log Stream identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogStreamApi.DeleteLogStream(new DeleteLogStreamRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteLogStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLogStreamRequest](src/Aembit/Requests/LogStreamApi/DeleteLogStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteLogStreamError](src/Aembit/Errors/DeleteLogStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1LogStreamsResponse&gt; GetLogStream(GetLogStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Log Stream identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LogStreamApi.GetLogStream(new GetLogStreamRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV1LogStreamsResponse
}
catch (ApiException<GetLogStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLogStreamRequest](src/Aembit/Requests/LogStreamApi/GetLogStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LogStreamsResponse](src/Aembit/Models/AnyOf/ApiV1LogStreamsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetLogStreamError](src/Aembit/Errors/GetLogStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;LogStreamListDto&gt; GetLogStreams(GetLogStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Log Streams.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LogStreamApi.GetLogStreams(new GetLogStreamsRequest());
    // TODO: Handle 'response' of type LogStreamListDto
}
catch (ApiException<GetLogStreamsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLogStreamsRequest](src/Aembit/Requests/LogStreamApi/GetLogStreamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LogStreamListDto](src/Aembit/Models/LogStreamListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetLogStreamsError](src/Aembit/Errors/GetLogStreamsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1LogStreamsResponse&gt; PatchLogStream(PatchLogStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Log Stream identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LogStreamApi.PatchLogStream(new PatchLogStreamRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV1LogStreamsResponse
}
catch (ApiException<PatchLogStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchLogStreamRequest](src/Aembit/Requests/LogStreamApi/PatchLogStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LogStreamsResponse](src/Aembit/Models/AnyOf/ApiV1LogStreamsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchLogStreamError](src/Aembit/Errors/PatchLogStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1LogStreamsResponse&gt; PostLogStream(PostLogStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Log Stream.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LogStreamApi.PostLogStream(new PostLogStreamRequest());
    // TODO: Handle 'response' of type ApiV1LogStreamsResponse
}
catch (ApiException<PostLogStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostLogStreamRequest](src/Aembit/Requests/LogStreamApi/PostLogStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LogStreamsResponse](src/Aembit/Models/AnyOf/ApiV1LogStreamsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostLogStreamError](src/Aembit/Errors/PostLogStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1LogStreamsResponse&gt; PutLogStream(PutLogStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Log Stream.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LogStreamApi.PutLogStream(new PutLogStreamRequest());
    // TODO: Handle 'response' of type ApiV1LogStreamsResponse
}
catch (ApiException<PutLogStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutLogStreamRequest](src/Aembit/Requests/LogStreamApi/PutLogStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LogStreamsResponse](src/Aembit/Models/AnyOf/ApiV1LogStreamsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutLogStreamError](src/Aembit/Errors/PutLogStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MfaSignOnPolicy

> Source: [MfaSignOnPolicy](src/Aembit/Api/MfaSignOnPolicy.cs)

<details>
<summary><code>Task&lt;MfaSignInPolicyDto&gt; PutMfaSignonPolicy(PutMfaSignonPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a MFA SignOn Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MfaSignOnPolicy.PutMfaSignonPolicy(new PutMfaSignonPolicyRequest());
    // TODO: Handle 'response' of type MfaSignInPolicyDto
}
catch (ApiException<PutMfaSignonPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutMfaSignonPolicyRequest](src/Aembit/Requests/MfaSignOnPolicy/PutMfaSignonPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MfaSignInPolicyDto](src/Aembit/Models/MfaSignInPolicyDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutMfaSignonPolicyError](src/Aembit/Errors/PutMfaSignonPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policy

> Source: [Policy](src/Aembit/Api/Policy.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;SettingDto&gt;&gt; GetComplianceSettings2(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets global compliance settings which control the rules for creating access policy and other entities

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.GetComplianceSettings2();
    // TODO: Handle 'response' of type IReadOnlyList<SettingDto>
}
catch (ApiException<GetComplianceSettings2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[SettingDto](src/Aembit/Models/SettingDto.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetComplianceSettings2Error](src/Aembit/Errors/GetComplianceSettings2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SettingDto&gt; UpdateComplianceSetting2(UpdateComplianceSetting2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.UpdateComplianceSetting2(new UpdateComplianceSetting2Request());
    // TODO: Handle 'response' of type SettingDto
}
catch (ApiException<UpdateComplianceSetting2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateComplianceSetting2Request](src/Aembit/Requests/Policy/UpdateComplianceSetting2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SettingDto](src/Aembit/Models/SettingDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[UpdateComplianceSetting2Error](src/Aembit/Errors/UpdateComplianceSetting2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResourceSet

> Source: [ResourceSet](src/Aembit/Api/ResourceSet.cs)

<details>
<summary><code>Task DeleteResourceSetIntegration(DeleteResourceSetIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Resource Set identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourceSet.DeleteResourceSetIntegration(new DeleteResourceSetIntegrationRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteResourceSetIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourceSetIntegrationRequest](src/Aembit/Requests/ResourceSet/DeleteResourceSetIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteResourceSetIntegrationError](src/Aembit/Errors/DeleteResourceSetIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResourceSetDto&gt; GetResourceSet(GetResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Resource Set identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourceSet.GetResourceSet(new GetResourceSetRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ResourceSetDto
}
catch (ApiException<GetResourceSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceSetRequest](src/Aembit/Requests/ResourceSet/GetResourceSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResourceSetDto](src/Aembit/Models/ResourceSetDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetResourceSetError](src/Aembit/Errors/GetResourceSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResourceSetDtoListDto&gt; GetResourceSets(GetResourceSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Resource Sets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourceSet.GetResourceSets(new GetResourceSetsRequest());
    // TODO: Handle 'response' of type ResourceSetDtoListDto
}
catch (ApiException<GetResourceSetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceSetsRequest](src/Aembit/Requests/ResourceSet/GetResourceSetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResourceSetDtoListDto](src/Aembit/Models/ResourceSetDtoListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetResourceSetsError](src/Aembit/Errors/GetResourceSetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResourceSetDto&gt; PatchResourceSet(PatchResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Resource Set identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourceSet.PatchResourceSet(new PatchResourceSetRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ResourceSetDto
}
catch (ApiException<PatchResourceSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchResourceSetRequest](src/Aembit/Requests/ResourceSet/PatchResourceSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResourceSetDto](src/Aembit/Models/ResourceSetDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchResourceSetError](src/Aembit/Errors/PatchResourceSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResourceSetDto&gt; PostResourceSet(PostResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Resource Set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourceSet.PostResourceSet(new PostResourceSetRequest());
    // TODO: Handle 'response' of type ResourceSetDto
}
catch (ApiException<PostResourceSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostResourceSetRequest](src/Aembit/Requests/ResourceSet/PostResourceSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResourceSetDto](src/Aembit/Models/ResourceSetDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostResourceSetError](src/Aembit/Errors/PostResourceSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResourceSetDto&gt; PutResourceSet(PutResourceSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Resource Set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourceSet.PutResourceSet(new PutResourceSetRequest());
    // TODO: Handle 'response' of type ResourceSetDto
}
catch (ApiException<PutResourceSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourceSetRequest](src/Aembit/Requests/ResourceSet/PutResourceSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResourceSetDto](src/Aembit/Models/ResourceSetDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutResourceSetError](src/Aembit/Errors/PutResourceSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Role

> Source: [Role](src/Aembit/Api/Role.cs)

<details>
<summary><code>Task DeleteRole(DeleteRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Role identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Role.DeleteRole(new DeleteRoleRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
}
catch (ApiException<DeleteRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRoleRequest](src/Aembit/Requests/Role/DeleteRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteRoleError](src/Aembit/Errors/DeleteRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RoleDto&gt; GetRole(GetRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Role identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Role.GetRole(new GetRoleRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type RoleDto
}
catch (ApiException<GetRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRoleRequest](src/Aembit/Requests/Role/GetRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RoleDto](src/Aembit/Models/RoleDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetRoleError](src/Aembit/Errors/GetRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RoleListDto&gt; GetRoles(GetRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Roles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Role.GetRoles(new GetRolesRequest());
    // TODO: Handle 'response' of type RoleListDto
}
catch (ApiException<GetRolesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRolesRequest](src/Aembit/Requests/Role/GetRolesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RoleListDto](src/Aembit/Models/RoleListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetRolesError](src/Aembit/Errors/GetRolesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PatchRole(PatchRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Role identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Role.PatchRole(new PatchRoleRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
}
catch (ApiException<PatchRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchRoleRequest](src/Aembit/Requests/Role/PatchRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchRoleError](src/Aembit/Errors/PatchRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RoleDto&gt; PostRole(PostRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new Role.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Role.PostRole(new PostRoleRequest());
    // TODO: Handle 'response' of type RoleDto
}
catch (ApiException<PostRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostRoleRequest](src/Aembit/Requests/Role/PostRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RoleDto](src/Aembit/Models/RoleDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostRoleError](src/Aembit/Errors/PostRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RoleDto&gt; PutRole(PutRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Role.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Role.PutRole(new PutRoleRequest());
    // TODO: Handle 'response' of type RoleDto
}
catch (ApiException<PutRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRoleRequest](src/Aembit/Requests/Role/PutRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RoleDto](src/Aembit/Models/RoleDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutRoleError](src/Aembit/Errors/PutRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Routing

> Source: [Routing](src/Aembit/Api/Routing.cs)

<details>
<summary><code>Task&lt;RoutingDto&gt; GetRouting(GetRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Routing identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Routing.GetRouting(new GetRoutingRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type RoutingDto
}
catch (ApiException<GetRoutingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRoutingRequest](src/Aembit/Requests/Routing/GetRoutingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RoutingDto](src/Aembit/Models/RoutingDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetRoutingError](src/Aembit/Errors/GetRoutingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RoutingDtoListDto&gt; GetRoutings(GetRoutingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Routings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Routing.GetRoutings(new GetRoutingsRequest());
    // TODO: Handle 'response' of type RoutingDtoListDto
}
catch (ApiException<GetRoutingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRoutingsRequest](src/Aembit/Requests/Routing/GetRoutingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RoutingDtoListDto](src/Aembit/Models/RoutingDtoListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetRoutingsError](src/Aembit/Errors/GetRoutingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RoutingDto&gt; PatchRouting(PatchRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Routing identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Routing.PatchRouting(new PatchRoutingRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type RoutingDto
}
catch (ApiException<PatchRoutingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchRoutingRequest](src/Aembit/Requests/Routing/PatchRoutingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RoutingDto](src/Aembit/Models/RoutingDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchRoutingError](src/Aembit/Errors/PatchRoutingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RoutingDto&gt; PostRouting(PostRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Routing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Routing.PostRouting(new PostRoutingRequest());
    // TODO: Handle 'response' of type RoutingDto
}
catch (ApiException<PostRoutingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostRoutingRequest](src/Aembit/Requests/Routing/PostRoutingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RoutingDto](src/Aembit/Models/RoutingDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostRoutingError](src/Aembit/Errors/PostRoutingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RoutingDto&gt; PutRouting(PutRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Routing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Routing.PutRouting(new PutRoutingRequest());
    // TODO: Handle 'response' of type RoutingDto
}
catch (ApiException<PutRoutingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRoutingRequest](src/Aembit/Requests/Routing/PutRoutingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RoutingDto](src/Aembit/Models/RoutingDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutRoutingError](src/Aembit/Errors/PutRoutingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SsoIdentityProvider

> Source: [SsoIdentityProvider](src/Aembit/Api/SsoIdentityProvider.cs)

<details>
<summary><code>Task DeleteIdentityProvider(DeleteIdentityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a SSO Identity Provider identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SsoIdentityProvider.DeleteIdentityProvider(new DeleteIdentityProviderRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteIdentityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIdentityProviderRequest](src/Aembit/Requests/SsoIdentityProvider/DeleteIdentityProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteIdentityProviderError](src/Aembit/Errors/DeleteIdentityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1SsoIdpsResponse&gt; GetIdentityProvider(GetIdentityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a SSO Identity Provider identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SsoIdentityProvider.GetIdentityProvider(new GetIdentityProviderRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV1SsoIdpsResponse
}
catch (ApiException<GetIdentityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdentityProviderRequest](src/Aembit/Requests/SsoIdentityProvider/GetIdentityProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1SsoIdpsResponse](src/Aembit/Models/AnyOf/ApiV1SsoIdpsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetIdentityProviderError](src/Aembit/Errors/GetIdentityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GenericResponseDto&gt; GetIdentityProviderVerification(GetIdentityProviderVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Verify the SSO Identity Provider has all necessary configuration data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SsoIdentityProvider.GetIdentityProviderVerification(
        new GetIdentityProviderVerificationRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
    // TODO: Handle 'response' of type GenericResponseDto
}
catch (ApiException<GetIdentityProviderVerificationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdentityProviderVerificationRequest](src/Aembit/Requests/SsoIdentityProvider/GetIdentityProviderVerificationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GenericResponseDto](src/Aembit/Models/GenericResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetIdentityProviderVerificationError](src/Aembit/Errors/GetIdentityProviderVerificationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SsoIdentityProviderDtoListDto&gt; GetIdentityProviders(GetIdentityProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of SSO Identity Providers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SsoIdentityProvider.GetIdentityProviders(new GetIdentityProvidersRequest());
    // TODO: Handle 'response' of type SsoIdentityProviderDtoListDto
}
catch (ApiException<GetIdentityProvidersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdentityProvidersRequest](src/Aembit/Requests/SsoIdentityProvider/GetIdentityProvidersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SsoIdentityProviderDtoListDto](src/Aembit/Models/SsoIdentityProviderDtoListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetIdentityProvidersError](src/Aembit/Errors/GetIdentityProvidersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1SsoIdpsResponse&gt; PatchIdentityProvider(PatchIdentityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a SSO Identity Provider identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SsoIdentityProvider.PatchIdentityProvider(new PatchIdentityProviderRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV1SsoIdpsResponse
}
catch (ApiException<PatchIdentityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchIdentityProviderRequest](src/Aembit/Requests/SsoIdentityProvider/PatchIdentityProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1SsoIdpsResponse](src/Aembit/Models/AnyOf/ApiV1SsoIdpsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchIdentityProviderError](src/Aembit/Errors/PatchIdentityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1SsoIdpsResponse&gt; PostIdentityProvider(PostIdentityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a SSO Identity Provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SsoIdentityProvider.PostIdentityProvider(new PostIdentityProviderRequest());
    // TODO: Handle 'response' of type ApiV1SsoIdpsResponse
}
catch (ApiException<PostIdentityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostIdentityProviderRequest](src/Aembit/Requests/SsoIdentityProvider/PostIdentityProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1SsoIdpsResponse](src/Aembit/Models/AnyOf/ApiV1SsoIdpsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostIdentityProviderError](src/Aembit/Errors/PostIdentityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1SsoIdpsResponse&gt; PutIdentityProvider(PutIdentityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a SSO Identity Provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SsoIdentityProvider.PutIdentityProvider(new PutIdentityProviderRequest());
    // TODO: Handle 'response' of type ApiV1SsoIdpsResponse
}
catch (ApiException<PutIdentityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutIdentityProviderRequest](src/Aembit/Requests/SsoIdentityProvider/PutIdentityProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1SsoIdpsResponse](src/Aembit/Models/AnyOf/ApiV1SsoIdpsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutIdentityProviderError](src/Aembit/Errors/PutIdentityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SsoSignOnPolicy

> Source: [SsoSignOnPolicy](src/Aembit/Api/SsoSignOnPolicy.cs)

<details>
<summary><code>Task&lt;SsoSignInPolicyDto&gt; PutSsoSignonPolicy(PutSsoSignonPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a SSO SignOn Policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SsoSignOnPolicy.PutSsoSignonPolicy(new PutSsoSignonPolicyRequest());
    // TODO: Handle 'response' of type SsoSignInPolicyDto
}
catch (ApiException<PutSsoSignonPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutSsoSignonPolicyRequest](src/Aembit/Requests/SsoSignOnPolicy/PutSsoSignonPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SsoSignInPolicyDto](src/Aembit/Models/SsoSignInPolicyDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutSsoSignonPolicyError](src/Aembit/Errors/PutSsoSignonPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ServerWorkload

> Source: [ServerWorkload](src/Aembit/Api/ServerWorkload.cs)

<details>
<summary><code>Task DeleteServerWorkload(DeleteServerWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Server Workload identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerWorkload.DeleteServerWorkload(new DeleteServerWorkloadRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteServerWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServerWorkloadRequest](src/Aembit/Requests/ServerWorkload/DeleteServerWorkloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteServerWorkloadError](src/Aembit/Errors/DeleteServerWorkloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ServerWorkloadExternalDto&gt; GetServerWorkload(GetServerWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Server Workload identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ServerWorkload.GetServerWorkload(new GetServerWorkloadRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ServerWorkloadExternalDto
}
catch (ApiException<GetServerWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServerWorkloadRequest](src/Aembit/Requests/ServerWorkload/GetServerWorkloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ServerWorkloadExternalDto](src/Aembit/Models/ServerWorkloadExternalDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetServerWorkloadError](src/Aembit/Errors/GetServerWorkloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ServerWorkloadListDto&gt; GetServerWorkloads(GetServerWorkloadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Server Workloads.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ServerWorkload.GetServerWorkloads(new GetServerWorkloadsRequest());
    // TODO: Handle 'response' of type ServerWorkloadListDto
}
catch (ApiException<GetServerWorkloadsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServerWorkloadsRequest](src/Aembit/Requests/ServerWorkload/GetServerWorkloadsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ServerWorkloadListDto](src/Aembit/Models/ServerWorkloadListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetServerWorkloadsError](src/Aembit/Errors/GetServerWorkloadsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ServerWorkloadExternalDto&gt; PatchServerWorkload(PatchServerWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Server Workload.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ServerWorkload.PatchServerWorkload(new PatchServerWorkloadRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ServerWorkloadExternalDto
}
catch (ApiException<PatchServerWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchServerWorkloadRequest](src/Aembit/Requests/ServerWorkload/PatchServerWorkloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ServerWorkloadExternalDto](src/Aembit/Models/ServerWorkloadExternalDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchServerWorkloadError](src/Aembit/Errors/PatchServerWorkloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ServerWorkloadExternalDto&gt; PostServerWorkload(PostServerWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Server Workload.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ServerWorkload.PostServerWorkload(new PostServerWorkloadRequest());
    // TODO: Handle 'response' of type ServerWorkloadExternalDto
}
catch (ApiException<PostServerWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostServerWorkloadRequest](src/Aembit/Requests/ServerWorkload/PostServerWorkloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ServerWorkloadExternalDto](src/Aembit/Models/ServerWorkloadExternalDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostServerWorkloadError](src/Aembit/Errors/PostServerWorkloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ServerWorkloadExternalDto&gt; PutServerWorkload(PutServerWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Server Workload.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ServerWorkload.PutServerWorkload(new PutServerWorkloadRequest());
    // TODO: Handle 'response' of type ServerWorkloadExternalDto
}
catch (ApiException<PutServerWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutServerWorkloadRequest](src/Aembit/Requests/ServerWorkload/PutServerWorkloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ServerWorkloadExternalDto](src/Aembit/Models/ServerWorkloadExternalDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutServerWorkloadError](src/Aembit/Errors/PutServerWorkloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SignOnPolicy

> Source: [SignOnPolicy](src/Aembit/Api/SignOnPolicy.cs)

<details>
<summary><code>Task&lt;GetSignInPolicyDto&gt; GetSignonPolicy(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a SignOn Policy by its name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SignOnPolicy.GetSignonPolicy();
    // TODO: Handle 'response' of type GetSignInPolicyDto
}
catch (ApiException<GetSignonPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSignInPolicyDto](src/Aembit/Models/GetSignInPolicyDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetSignonPolicyError](src/Aembit/Errors/GetSignonPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StandaloneCertificateAuthority

> Source: [StandaloneCertificateAuthority](src/Aembit/Api/StandaloneCertificateAuthority.cs)

<details>
<summary><code>Task DeleteStandaloneCertificateAuthority(DeleteStandaloneCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Standalone Certificate Authority identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StandaloneCertificateAuthority.DeleteStandaloneCertificateAuthority(
        new DeleteStandaloneCertificateAuthorityRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
}
catch (ApiException<DeleteStandaloneCertificateAuthorityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStandaloneCertificateAuthorityRequest](src/Aembit/Requests/StandaloneCertificateAuthority/DeleteStandaloneCertificateAuthorityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteStandaloneCertificateAuthorityError](src/Aembit/Errors/DeleteStandaloneCertificateAuthorityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StandaloneCertificateResponseDtoListDto&gt; GetStandaloneCertificateAuthorities(GetStandaloneCertificateAuthoritiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Standalone Certificate Authorities.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StandaloneCertificateAuthority.GetStandaloneCertificateAuthorities(
        new GetStandaloneCertificateAuthoritiesRequest());
    // TODO: Handle 'response' of type StandaloneCertificateResponseDtoListDto
}
catch (ApiException<GetStandaloneCertificateAuthoritiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStandaloneCertificateAuthoritiesRequest](src/Aembit/Requests/StandaloneCertificateAuthority/GetStandaloneCertificateAuthoritiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StandaloneCertificateResponseDtoListDto](src/Aembit/Models/StandaloneCertificateResponseDtoListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetStandaloneCertificateAuthoritiesError](src/Aembit/Errors/GetStandaloneCertificateAuthoritiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StandaloneCertificateResponseDto&gt; GetStandaloneCertificateAuthority(GetStandaloneCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Standalone Certificate Authority identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StandaloneCertificateAuthority.GetStandaloneCertificateAuthority(
        new GetStandaloneCertificateAuthorityRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
    // TODO: Handle 'response' of type StandaloneCertificateResponseDto
}
catch (ApiException<GetStandaloneCertificateAuthorityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStandaloneCertificateAuthorityRequest](src/Aembit/Requests/StandaloneCertificateAuthority/GetStandaloneCertificateAuthorityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StandaloneCertificateResponseDto](src/Aembit/Models/StandaloneCertificateResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetStandaloneCertificateAuthorityError](src/Aembit/Errors/GetStandaloneCertificateAuthorityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StandaloneCertificateResponseDto&gt; PatchStandaloneCertificateAuthority(PatchStandaloneCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Standalone Certificate Authority identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StandaloneCertificateAuthority.PatchStandaloneCertificateAuthority(
        new PatchStandaloneCertificateAuthorityRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
    // TODO: Handle 'response' of type StandaloneCertificateResponseDto
}
catch (ApiException<PatchStandaloneCertificateAuthorityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchStandaloneCertificateAuthorityRequest](src/Aembit/Requests/StandaloneCertificateAuthority/PatchStandaloneCertificateAuthorityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StandaloneCertificateResponseDto](src/Aembit/Models/StandaloneCertificateResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchStandaloneCertificateAuthorityError](src/Aembit/Errors/PatchStandaloneCertificateAuthorityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StandaloneCertificateResponseDto&gt; PostStandaloneCertificateAuthority(PostStandaloneCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Standalone Certificate Authority.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StandaloneCertificateAuthority.PostStandaloneCertificateAuthority(
        new PostStandaloneCertificateAuthorityRequest());
    // TODO: Handle 'response' of type StandaloneCertificateResponseDto
}
catch (ApiException<PostStandaloneCertificateAuthorityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostStandaloneCertificateAuthorityRequest](src/Aembit/Requests/StandaloneCertificateAuthority/PostStandaloneCertificateAuthorityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StandaloneCertificateResponseDto](src/Aembit/Models/StandaloneCertificateResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostStandaloneCertificateAuthorityError](src/Aembit/Errors/PostStandaloneCertificateAuthorityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StandaloneCertificateResponseDto&gt; PutStandaloneCertificateAuthority(PutStandaloneCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Standalone Certificate Authority.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StandaloneCertificateAuthority.PutStandaloneCertificateAuthority(
        new PutStandaloneCertificateAuthorityRequest());
    // TODO: Handle 'response' of type StandaloneCertificateResponseDto
}
catch (ApiException<PutStandaloneCertificateAuthorityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutStandaloneCertificateAuthorityRequest](src/Aembit/Requests/StandaloneCertificateAuthority/PutStandaloneCertificateAuthorityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StandaloneCertificateResponseDto](src/Aembit/Models/StandaloneCertificateResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutStandaloneCertificateAuthorityError](src/Aembit/Errors/PutStandaloneCertificateAuthorityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StandaloneTlsDecrypt

> Source: [StandaloneTlsDecrypt](src/Aembit/Api/StandaloneTlsDecrypt.cs)

<details>
<summary><code>Task StandaloneRootCa(StandaloneRootCaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Download the Standalone Root CA Certificate. This CA Certificate can be used for TLS verification when utilizing the Aembit TLS Decrypt feature.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StandaloneTlsDecrypt.StandaloneRootCa(new StandaloneRootCaRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StandaloneRootCaRequest](src/Aembit/Requests/StandaloneTlsDecrypt/StandaloneRootCaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Aembit/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TlsDecrypt

> Source: [TlsDecrypt](src/Aembit/Api/TlsDecrypt.cs)

<details>
<summary><code>Task RootCa(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Download the Tenant Root CA Certificate. This CA Certificate can be used for TLS verification when utilizing the Aembit TLS Decrypt feature.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TlsDecrypt.RootCa();
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Aembit/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TrustProvider

> Source: [TrustProvider](src/Aembit/Api/TrustProvider.cs)

<details>
<summary><code>Task DeleteTrustProvider(DeleteTrustProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Trust Provider identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TrustProvider.DeleteTrustProvider(new DeleteTrustProviderRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteTrustProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTrustProviderRequest](src/Aembit/Requests/TrustProvider/DeleteTrustProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteTrustProviderError](src/Aembit/Errors/DeleteTrustProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustProviderDto&gt; GetTrustProvider(GetTrustProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Trust Provider identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TrustProvider.GetTrustProvider(new GetTrustProviderRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type TrustProviderDto
}
catch (ApiException<GetTrustProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTrustProviderRequest](src/Aembit/Requests/TrustProvider/GetTrustProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustProviderDto](src/Aembit/Models/TrustProviderDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetTrustProviderError](src/Aembit/Errors/GetTrustProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustProviderListDto&gt; GetTrustProviders(GetTrustProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Trust Providers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TrustProvider.GetTrustProviders(new GetTrustProvidersRequest());
    // TODO: Handle 'response' of type TrustProviderListDto
}
catch (ApiException<GetTrustProvidersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTrustProvidersRequest](src/Aembit/Requests/TrustProvider/GetTrustProvidersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustProviderListDto](src/Aembit/Models/TrustProviderListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetTrustProvidersError](src/Aembit/Errors/GetTrustProvidersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustProviderDto&gt; PatchTrustProvider(PatchTrustProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a Trust Provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TrustProvider.PatchTrustProvider(new PatchTrustProviderRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type TrustProviderDto
}
catch (ApiException<PatchTrustProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchTrustProviderRequest](src/Aembit/Requests/TrustProvider/PatchTrustProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustProviderDto](src/Aembit/Models/TrustProviderDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchTrustProviderError](src/Aembit/Errors/PatchTrustProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustProviderDto&gt; PostTrustProvider(PostTrustProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Trust Provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TrustProvider.PostTrustProvider(new PostTrustProviderRequest());
    // TODO: Handle 'response' of type TrustProviderDto
}
catch (ApiException<PostTrustProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostTrustProviderRequest](src/Aembit/Requests/TrustProvider/PostTrustProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustProviderDto](src/Aembit/Models/TrustProviderDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostTrustProviderError](src/Aembit/Errors/PostTrustProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustProviderDto&gt; PutTrustProvider(PutTrustProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Trust Provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TrustProvider.PutTrustProvider(new PutTrustProviderRequest());
    // TODO: Handle 'response' of type TrustProviderDto
}
catch (ApiException<PutTrustProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutTrustProviderRequest](src/Aembit/Requests/TrustProvider/PutTrustProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustProviderDto](src/Aembit/Models/TrustProviderDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutTrustProviderError](src/Aembit/Errors/PutTrustProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TrustProviderSecret

> Source: [TrustProviderSecret](src/Aembit/Api/TrustProviderSecret.cs)

<details>
<summary><code>Task DeleteTrustProviderSecret(DeleteTrustProviderSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Trust Provider Secret identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TrustProviderSecret.DeleteTrustProviderSecret(new DeleteTrustProviderSecretRequest
    {
        TpId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SecretId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteTrustProviderSecretError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTrustProviderSecretRequest](src/Aembit/Requests/TrustProviderSecret/DeleteTrustProviderSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteTrustProviderSecretError](src/Aembit/Errors/DeleteTrustProviderSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustProviderDto&gt; GetTrustProviderSecret(GetTrustProviderSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Trust Provider Secret identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TrustProviderSecret.GetTrustProviderSecret(new GetTrustProviderSecretRequest
    {
        TpId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        SecretId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type TrustProviderDto
}
catch (ApiException<GetTrustProviderSecretError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTrustProviderSecretRequest](src/Aembit/Requests/TrustProviderSecret/GetTrustProviderSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustProviderDto](src/Aembit/Models/TrustProviderDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetTrustProviderSecretError](src/Aembit/Errors/GetTrustProviderSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustProviderSecretDtoListDto&gt; GetTrustProvidersSecrets(GetTrustProvidersSecretsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Trust Provider Secrets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TrustProviderSecret.GetTrustProvidersSecrets(new GetTrustProvidersSecretsRequest
    {
        TpId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type TrustProviderSecretDtoListDto
}
catch (ApiException<GetTrustProvidersSecretsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTrustProvidersSecretsRequest](src/Aembit/Requests/TrustProviderSecret/GetTrustProvidersSecretsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustProviderSecretDtoListDto](src/Aembit/Models/TrustProviderSecretDtoListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetTrustProvidersSecretsError](src/Aembit/Errors/GetTrustProvidersSecretsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustProviderSecretDto&gt; PostTrustProviderSecret(PostTrustProviderSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Trust Provider Secret.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TrustProviderSecret.PostTrustProviderSecret(new PostTrustProviderSecretRequest
    {
        TpId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type TrustProviderSecretDto
}
catch (ApiException<PostTrustProviderSecretError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostTrustProviderSecretRequest](src/Aembit/Requests/TrustProviderSecret/PostTrustProviderSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustProviderSecretDto](src/Aembit/Models/TrustProviderSecretDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostTrustProviderSecretError](src/Aembit/Errors/PostTrustProviderSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## User

> Source: [User](src/Aembit/Api/User.cs)

<details>
<summary><code>Task DeleteUser(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a User identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.User.DeleteUser(new DeleteUserRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
}
catch (ApiException<DeleteUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserRequest](src/Aembit/Requests/User/DeleteUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[DeleteUserError](src/Aembit/Errors/DeleteUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UserDto&gt; GetUser(GetUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a User identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.User.GetUser(new GetUserRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type UserDto
}
catch (ApiException<GetUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserRequest](src/Aembit/Requests/User/GetUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UserDto](src/Aembit/Models/UserDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetUserError](src/Aembit/Errors/GetUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UserListDto&gt; GetUsers(GetUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Users.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.User.GetUsers(new GetUsersRequest());
    // TODO: Handle 'response' of type UserListDto
}
catch (ApiException<GetUsersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUsersRequest](src/Aembit/Requests/User/GetUsersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UserListDto](src/Aembit/Models/UserListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetUsersError](src/Aembit/Errors/GetUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UserDto&gt; PatchUser(PatchUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Patch a User identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.User.PatchUser(new PatchUserRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type UserDto
}
catch (ApiException<PatchUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchUserRequest](src/Aembit/Requests/User/PatchUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UserDto](src/Aembit/Models/UserDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PatchUserError](src/Aembit/Errors/PatchUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UserDto&gt; PostUser(PostUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a User.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.User.PostUser(new PostUserRequest());
    // TODO: Handle 'response' of type UserDto
}
catch (ApiException<PostUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostUserRequest](src/Aembit/Requests/User/PostUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UserDto](src/Aembit/Models/UserDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostUserError](src/Aembit/Errors/PostUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GenericResponseDto&gt; PostUserUnlock(PostUserUnlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unlock a User identified by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.User.PostUserUnlock(new PostUserUnlockRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type GenericResponseDto
}
catch (ApiException<PostUserUnlockError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostUserUnlockRequest](src/Aembit/Requests/User/PostUserUnlockRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GenericResponseDto](src/Aembit/Models/GenericResponseDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PostUserUnlockError](src/Aembit/Errors/PostUserUnlockError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UserDto&gt; PutUser(PutUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a User.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.User.PutUser(new PutUserRequest { Id = "some example string" });
    // TODO: Handle 'response' of type UserDto
}
catch (ApiException<PutUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutUserRequest](src/Aembit/Requests/User/PutUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UserDto](src/Aembit/Models/UserDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[PutUserError](src/Aembit/Errors/PutUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WorkloadEvent

> Source: [WorkloadEvent](src/Aembit/Api/WorkloadEvent.cs)

<details>
<summary><code>Task&lt;EventDto&gt; GetWorkloadEvent(GetWorkloadEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Workload Event.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WorkloadEvent.GetWorkloadEvent(new GetWorkloadEventRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type EventDto
}
catch (ApiException<GetWorkloadEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkloadEventRequest](src/Aembit/Requests/WorkloadEvent/GetWorkloadEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EventDto](src/Aembit/Models/EventDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetWorkloadEventError](src/Aembit/Errors/GetWorkloadEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EventListDto&gt; GetWorkloadEvents(GetWorkloadEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a page of Workload Events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WorkloadEvent.GetWorkloadEvents(new GetWorkloadEventsRequest());
    // TODO: Handle 'response' of type EventListDto
}
catch (ApiException<GetWorkloadEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkloadEventsRequest](src/Aembit/Requests/WorkloadEvent/GetWorkloadEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EventListDto](src/Aembit/Models/EventListDto.cs)</code>

**OnError**: <code>[ApiException](src/Aembit/Core/Exceptions/ApiException.cs)&lt;[GetWorkloadEventsError](src/Aembit/Errors/GetWorkloadEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

