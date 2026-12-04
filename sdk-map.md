<!-- Generated file — do not edit; regenerated with the SDK. -->

# SDK map — Aembit (.NET)

> A generated table of contents for this SDK. Consult this map and its sub-pages to learn signatures, error types, and server/auth wiring **by lookup**. Model shapes and enum values are *not* duplicated here — the map names the file declaring each type; read the shape there. The compiler is the backstop: a wrong name fails to build.

|  |  |
| --- | --- |
| SDK display name | Aembit |
| Root namespace | `Aembit` |
| Target frameworks | `net10.0`, `netstandard2.0` (C# `LangVersion 14`, `Nullable enable`) |
| API spec version | `v1` |
| Generator | APIMatic |

Staleness check: the API spec version above changes when the SDK is regenerated from a new spec. If a lookup here fails to compile, trust the compiler and re-read the source file named in the row.

All `Source` paths on this map and its sub-pages are relative to the **SDK root** — the directory holding this file — never to the page that carries them; the project file is `src/Aembit/Aembit.csproj`. Open them as-is from the SDK root, from any page; if the SDK sits under a subdirectory of a larger repo, prefix that subdirectory.

---

## Getting a client

```csharp
var httpClient = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
// TODO: configure more client options here
var options = new AembitClientOptions
{
    BearerAuth = "YOUR_BEARER_TOKEN",
    EdgeApiAuth = "YOUR_BEARER_TOKEN",
    Environment = ServerEnvironment.Production,
};
var client = new AembitClient(httpClient, options);
```

DI alternative (`services.AddAembitClient`):

```csharp
services.AddAembitClient(options =>
{
    options.BearerAuth = "YOUR_BEARER_TOKEN";
    options.EdgeApiAuth = "YOUR_BEARER_TOKEN";
    options.Environment = ServerEnvironment.Production;
    // TODO: configure more client options here
});
```

Every API group is a property on the client (e.g. `client.AccessAuthorizationEvent`). Source: `src/Aembit/AembitClient.cs`. The only constructor is `AembitClient(HttpClient httpClient, AembitClientOptions options)`.

All `AembitClientOptions` properties (source: `src/Aembit/AembitClientOptions.cs`):

| Property | Type |
| --- | --- |
| `Environment` | `ServerEnvironment` |
| `Retry` | `RetryOptions` |
| `Logging` | `LoggingOptions` |
| `TimeProvider` | `TimeProvider` |
| `Server` | `ServerOptions` |
| `Timeout` | `TimeSpan` |
| `StreamReadTimeout` | `TimeSpan` |
| `Hooks` | `IReadOnlyList<SdkHook>` |
| `BearerAuth` | `string?` |
| `BearerAuthProvider` | `CredentialProvider<string>?` |
| `EdgeApiAuth` | `string?` |
| `EdgeApiAuthProvider` | `CredentialProvider<string>?` |

`ServerEnvironment` (source: `src/Aembit/Servers/ServerEnvironment.cs`, namespace `Aembit.Servers`)

`RetryOptions` members (namespace `Aembit.Core.Configuration` — add `using Aembit.Core.Configuration;`; source: `src/Aembit/Core/Configuration/RetryOptions.cs`; every member has a default, so set only what you change, and `RetryOptions.Disabled()` turns retries off):

| Member | Type | Default |
| --- | --- | --- |
| `StatusCodesToRetry` | `IReadOnlyList<HttpStatusCode>` | 408, 425, 429, 500, 502, 503, 504 |
| `IdempotentMethods` | `IReadOnlyList<HttpMethod>` | `GET`, `HEAD`, `PUT`, `DELETE`, `OPTIONS` |
| `MaxRetries` | `int` | 3 |
| `Delay` | `TimeSpan` | 1 s |
| `BackoffFactor` | `double` | 2 |
| `MaxJitter` | `TimeSpan` | 500 ms |

---

## Error-handling model (read once — applies to every operation)

Operations are **throw-based**. On an error status the SDK throws `ApiException<TError>` (`src/Aembit/Core/Exceptions/ApiException.cs`, namespace `Aembit.Core.Exceptions`) exposing `.Error` of type `TError` beside the `StatusCode`, `Headers` and `ContentType` of the response. There are two cases:

- **Case A — typed error.** `TError` is a generated `…Error : ApiError` class (namespace `Aembit.Errors`) with status-specific `TryGet…(out …)` accessors (each returns `true` when that shape is present) plus the inherited `TryGetRawError([NotNullWhen(true)] out RawError? error)` fallback, and an exhaustive `Match` pair — `Match<TResult>(Func<T, TResult> on{Arm}…, Func<RawError, TResult> otherwise)` and its `Action` twin — with one `on…` arm per accessor, in the ordinal order of their names, and a required `otherwise` that receives the `RawError` of a status the operation does not declare. The operation blocks name the exact `TryGet…` methods and the HTTP status each maps to.
- **Case B — raw error.** `TError` is `RawError` (`src/Aembit/Core/ErrorResponse/RawError.cs`, namespace `Aembit.Core.ErrorResponse`): `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?`.

⚠ Each of the three lives in its own namespace. `src/Aembit/Core/` holds several namespaces, so a catch block naming `ApiException<T>`, a typed `{Operation}Error` and `RawError` together needs a `using` for each.

`ApiException<TError>` is one leaf of the `SdkException` family (`src/Aembit/Core/Exceptions/SdkException.cs`): a request that produced no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match its declared type as `ResponseDeserializationException`, and a required credential that is not configured, or one that could not be applied, as `AuthSchemeException`. Every one of them names the failed call. The full table is in [README → Error Handling](README.md#error-handling).

Core error types (`src/Aembit/Core/ErrorResponse/`) — public members with their **declared types**, verbatim from source:

| Type | Public members | Source |
| --- | --- | --- |
| `ApiError` — abstract base of the 165 typed error classes in `src/Aembit/Errors/` | `TryGetRawError([NotNullWhen(true)] out RawError? error): bool` | `src/Aembit/Core/ErrorResponse/ApiError.cs` |
| `RawError` | `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | `src/Aembit/Core/ErrorResponse/RawError.cs` |

Every accessor over a reference-type payload, on a typed error and on a `OneOf`/`AnyOf` union alike, is `[NotNullWhen(true)] out T?`: read the value inside the `if`, where the compiler has narrowed it; a value-type payload (`long`, `JsonElement`) stays a bare `out`.

Typed-error payload shapes (the `out` types in each operation page's error-accessor cells) are ordinary records/unions — no special handling. The operation's **Type sources** table gives the file that declares each one; read field names, declared types, and JSON wire names there, as for any other model.

```csharp
try
{
    var response = await client.AccessAuthorizationEvent.GetAccessAuthorizationEvent(
        new GetAccessAuthorizationEventRequest { Id = Guid.Parse("00000000-0000-0000-0000-000000000000") });
}
catch (ApiException<GetAccessAuthorizationEventError> ex)
{
    // Case A — typed error
    if (ex.Error.TryGetNoContent(out var error))
    {
        // Handle 400, 401
    }
    else if (ex.Error.TryGetRawError(out var raw))
    {
        // Any other error status
    }
}
catch (ApiException<RawError> ex)
{
    // Case B — raw error
    // ex.Error.StatusCode, ex.Error.ReadAsString(), ex.Error.ReadAsJson<T>()
}
```

**No-throw (`…Result`) variants: absent across this SDK** — every operation is throw-only. Of **169 operations**, **165 are Case A (typed)** and **4 are Case B (raw)**.

---

## Operations — by controller (37 groups, 169 operations)

Each links to a sub-page with one row per operation: signature, the request record's required members, query-param wire names (with the serialization style where the spec declares one), return type, error Case A/B, and Case A's typed accessors with their statuses. Each operation also carries a **Type sources** table — every type it names, with the file that declares it — so resolving a body, return, or error payload to its source is a lookup, never a search. `RawError` is excluded there (its members and path are above); an operation with no table names nothing but primitives and `RawError`.

**Each row states what is specific to its operation. Everything below holds for EVERY operation unless that operation's row says otherwise, so a row silent on one of these points is telling you the default here applies — take it and move on rather than opening the source to confirm it.**

| Applies to every operation | Stated where | A row appears only when |
| --- | --- | --- |
| **Throw-only** — no `…Result`/no-throw variant exists anywhere in this SDK | this page, Error-handling model | a no-throw sibling exists (none do at this SDK version) |
| **No pagination** — the operation returns a single response, not a `Pageable` | here | pagination is offered — the block carries a **Pagination** bullet naming the posture (page-, offset-, cursor- or link-based, or the `page`-without-page-size case) |
| **Case B error accessors are always these four** — `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | the `RawError` row above | never — a `Case B` label always implies exactly these four; Case A rows list their own typed accessors |
| **Server group `Default`** — base URL per Servers & auth below | here | the operation is on another group — its block carries a **Server group** bullet |
| **Inputs are one request record** — an operation that takes input takes a single request record as its first parameter; build it with an object initializer, using the property names in the record's source (its file is in the operation's **Type sources**). A member the row does not list as required is optional or already carries the spec's default | here | never — it always holds |

**The HTTP verb and route live on the operation itself**, in the source file named at the top of its operations page. This map is method-first: the C# method is the interface you call. When something wire-level needs the route — reproducing a raw request, pointing the client at a mock, reading a provider-side log — read it from that file; do not reconstruct it from memory or infer it from the method name.

**The endpoint's behavioural prose lives there too**, as the XML `<remarks>` on the method. Rows here give you the contract — names, types, shapes, errors. Where an operation's *semantics* decide what you must pass — a parameter whose value changes server-side behaviour, an ordering or exclusivity rule between fields — that is what `<remarks>` settles; read it there rather than filling it in from memory.

| Controller (`client.X`) | Ops | Page |
| --- | --- | --- |
| `AccessAuthorizationEvent` | 2 | [map/operations/AccessAuthorizationEvent.md](map/operations/AccessAuthorizationEvent.md) |
| `AccessConditionApi` | 6 | [map/operations/AccessConditionApi.md](map/operations/AccessConditionApi.md) |
| `AccessConditionV2` | 6 | [map/operations/AccessConditionV2.md](map/operations/AccessConditionV2.md) |
| `AccessPolicyDeprecated` | 8 | [map/operations/AccessPolicyDeprecated.md](map/operations/AccessPolicyDeprecated.md) |
| `AccessPolicyV2` | 10 | [map/operations/AccessPolicyV2.md](map/operations/AccessPolicyV2.md) |
| `AgentController` | 7 | [map/operations/AgentController.md](map/operations/AgentController.md) |
| `AuditLog` | 2 | [map/operations/AuditLog.md](map/operations/AuditLog.md) |
| `Auth` | 1 | [map/operations/Auth.md](map/operations/Auth.md) |
| `ClientWorkload` | 7 | [map/operations/ClientWorkload.md](map/operations/ClientWorkload.md) |
| `Compliance` | 2 | [map/operations/Compliance.md](map/operations/Compliance.md) |
| `ContentSecurityApi` | 6 | [map/operations/ContentSecurityApi.md](map/operations/ContentSecurityApi.md) |
| `CredentialProviderDeprecated` | 8 | [map/operations/CredentialProviderDeprecated.md](map/operations/CredentialProviderDeprecated.md) |
| `CredentialProviderIntegration` | 7 | [map/operations/CredentialProviderIntegration.md](map/operations/CredentialProviderIntegration.md) |
| `CredentialProviderV2` | 8 | [map/operations/CredentialProviderV2.md](map/operations/CredentialProviderV2.md) |
| `Credentials` | 1 | [map/operations/Credentials.md](map/operations/Credentials.md) |
| `DiscoveryIntegration` | 6 | [map/operations/DiscoveryIntegration.md](map/operations/DiscoveryIntegration.md) |
| `DiscoveryServerWorkloadDraft` | 1 | [map/operations/DiscoveryServerWorkloadDraft.md](map/operations/DiscoveryServerWorkloadDraft.md) |
| `Health` | 1 | [map/operations/Health.md](map/operations/Health.md) |
| `IntegrationApi` | 6 | [map/operations/IntegrationApi.md](map/operations/IntegrationApi.md) |
| `IntegrationV2` | 6 | [map/operations/IntegrationV2.md](map/operations/IntegrationV2.md) |
| `LogStreamApi` | 6 | [map/operations/LogStreamApi.md](map/operations/LogStreamApi.md) |
| `MfaSignOnPolicy` | 1 | [map/operations/MfaSignOnPolicy.md](map/operations/MfaSignOnPolicy.md) |
| `Policy` | 2 | [map/operations/Policy.md](map/operations/Policy.md) |
| `ResourceSet` | 6 | [map/operations/ResourceSet.md](map/operations/ResourceSet.md) |
| `Role` | 6 | [map/operations/Role.md](map/operations/Role.md) |
| `Routing` | 5 | [map/operations/Routing.md](map/operations/Routing.md) |
| `SsoIdentityProvider` | 7 | [map/operations/SsoIdentityProvider.md](map/operations/SsoIdentityProvider.md) |
| `SsoSignOnPolicy` | 1 | [map/operations/SsoSignOnPolicy.md](map/operations/SsoSignOnPolicy.md) |
| `ServerWorkload` | 6 | [map/operations/ServerWorkload.md](map/operations/ServerWorkload.md) |
| `SignOnPolicy` | 1 | [map/operations/SignOnPolicy.md](map/operations/SignOnPolicy.md) |
| `StandaloneCertificateAuthority` | 6 | [map/operations/StandaloneCertificateAuthority.md](map/operations/StandaloneCertificateAuthority.md) |
| `StandaloneTlsDecrypt` | 1 | [map/operations/StandaloneTlsDecrypt.md](map/operations/StandaloneTlsDecrypt.md) |
| `TlsDecrypt` | 1 | [map/operations/TlsDecrypt.md](map/operations/TlsDecrypt.md) |
| `TrustProvider` | 6 | [map/operations/TrustProvider.md](map/operations/TrustProvider.md) |
| `TrustProviderSecret` | 4 | [map/operations/TrustProviderSecret.md](map/operations/TrustProviderSecret.md) |
| `User` | 7 | [map/operations/User.md](map/operations/User.md) |
| `WorkloadEvent` | 2 | [map/operations/WorkloadEvent.md](map/operations/WorkloadEvent.md) |

---

## Models — where they live, how to build them

**Shapes live only in the source.** Every file under `src/Aembit/Models/`, `src/Aembit/Errors/` and `src/Aembit/Requests/` declares exactly one public type, named after the file, and no two share a name — so a type name *is* its path. Take it from the operation's **Type sources** table, or build it from the kind's directory below. Never grep for a type.

| Group | Count | Directory (file = `<TypeName>.cs`) |
| --- | --- | --- |
| Records (plain `record` data models) | 233 | `src/Aembit/Models/` |
| Unions (`AnyOf`) — variant factories + `TryGet…` + `Match` | 21 | `src/Aembit/Models/AnyOf/` |
| Compositions (`AllOf`) — constituent types as `required` properties | 30 | `src/Aembit/Models/AllOf/` |
| Enums (`OpenStringEnum<T>` / `OpenIntEnum<T>`) — C# member names + wire values | 11 | `src/Aembit/Models/Enums/` |
| Typed error classes (`: ApiError`, one per Case A operation) | 165 | `src/Aembit/Errors/` |
| Request records (one per operation that takes input; never serialized) | 163 | `src/Aembit/Requests/` — a controller's records sit in a folder named after it (an operation with several tags is filed under the first tag it declares) |

Conventions: records are immutable, `init`-only; `required` properties must be set in the object initializer; `T?` is optional. A field's wire name is its `[JsonPropertyName]` and often differs from the C# name (`AmountInCents` ↔ `amount_in_cents`) — read it off the property, don't derive it. `OneOf`/`AnyOf` unions wrap `Optional<T>` variants — build via static factory or implicit conversion, read one variant via `TryGet…(out …)` or branch over all of them with the generated `Match`, which takes one `on{Variant}` handler per variant in declaration order and then `otherwise`, which receives the raw `JsonElement` of a value the SDK could not place: unions are open on read, so an unrecognised discriminator value or a body no variant accepts lands in `TryGetUnknown(out JsonElement)` and re-serializes verbatim; pass handlers by name, and treat an added or moved variant as a breaking change; `AllOf` compositions are not unions — every constituent is a `required` property, so set them all, and those constituent properties carry no `[JsonPropertyName]` and have no wire name of their own, because the generated converter flattens each constituent's own fields directly into the one parent JSON object. Enums are **not** C# enums — use the static members, whose names are PascalCase even when the wire value isn't (`CollectionMethod.Invoice`, not `.invoice`); there is no public factory, so resolve a raw value with `TryGetKnownValue` and branch with the generated `Match`, whose `otherwise` arm receives any value the SDK does not declare.

Namespaces by content type (add `using` accordingly):

| Contents | Namespace |
| --- | --- |
| Client & options (root) | `Aembit` |
| Operation controllers (`src/Aembit/Api/`) | `Aembit.Api` |
| Records (`src/Aembit/Models/`) | `Aembit.Models` |
| Enums (`src/Aembit/Models/Enums/`) | `Aembit.Models.Enums` |
| AnyOf unions (`src/Aembit/Models/AnyOf/`) | `Aembit.Models.AnyOf` |
| AllOf compositions (`src/Aembit/Models/AllOf/`) | `Aembit.Models.AllOf` |
| Error classes (`src/Aembit/Errors/`) | `Aembit.Errors` |
| Request records (`src/Aembit/Requests/`) | `Aembit.Requests` — plus `.<Controller>` for a controller's records (an operation with several tags is filed under the first tag it declares) |

---

## Servers & auth

**Bearer token.** Set `options.BearerAuth = "<token>"`, or `options.BearerAuthProvider` to a delegate asked on every request. Authorization header using the Bearer scheme.

**Bearer token.** Set `options.EdgeApiAuth = "<token>"`, or `options.EdgeApiAuthProvider` to a delegate asked on every request. Use Aembit Edge API access token obtained via the /edge/v1/auth endpoint

Operation blocks name their credential in an **Auth** bullet; an operation whose spec declares no scheme carries no such bullet.

- `AND` — every credential listed must be configured; the call fails before anything is sent, naming each one that is not.
- `OR` — the first configured credential that applies is sent, in the order listed; a configured one that fails falls through to the next; when none is configured the call fails before anything is sent, naming all of them.
- `OR anonymous` — the operation accepts anonymous callers: it is authenticated when a whole alternative listed before it is configured (every credential in an AND group), and sent without credentials otherwise.
- `(scopes: …)` — the OAuth2 scopes the operation's token is requested with; a client-credentials scheme mints one token per scope set.

A required credential you never configured fails the call with `AuthSchemeException` before anything is sent, so a `401` on an operation that requires a credential means the server rejected the one that was sent. A credential option left `null` is read from an environment variable when the client is constructed; the README's **Credentials from environment variables** table names them. A value set in code always wins, including the placeholder assignments in the **Getting a client** sample; delete the line for any credential you supply through an environment variable.

**Environments.** `options.Environment` selects the target environment (`src/Aembit/Servers/ServerEnvironment.cs`):

| Environment | Value | Hosting |
| --- | --- | --- |
| `ServerEnvironment.Production` *(default)* | `production` | — |

**1 server group.** Base-URL templates and override points (`options.Server.…`):

| Group | `Production` base URL | Override point |
| --- | --- | --- |
| `Default` | `https://{tenant}.aembit.io` | `options.Server.Default.Production.BaseUrl` |

`Default` · `Production` template variables: `{tenant}` defaults to `"tenant"` — override `options.Server.Default.Production.Tenant`.

Retry/resilience is configurable via `options.Retry` (`RetryOptions`) and `options.Timeout`, the per-attempt timeout.

