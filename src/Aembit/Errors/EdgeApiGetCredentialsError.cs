using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Aembit.Core.ErrorResponse;
using Aembit.Core.Models;
using Aembit.Models;

namespace Aembit.Errors;

public sealed class EdgeApiGetCredentialsError : ApiError
{
    private readonly Optional<CredentialsResponse> _credentialsResponseValue;

    private readonly Optional<GenericResponseDto> _genericResponseDtoValue;

    private EdgeApiGetCredentialsError(Optional<CredentialsResponse> credentialsResponseValue,
        Optional<GenericResponseDto> genericResponseDtoValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _credentialsResponseValue = credentialsResponseValue;
        _genericResponseDtoValue = genericResponseDtoValue;
    }

    private static EdgeApiGetCredentialsError AsCredentialsResponse(CredentialsResponse value) =>
        new(Optional<CredentialsResponse>.Some(value), default, default);

    private static EdgeApiGetCredentialsError AsGenericResponseDto(GenericResponseDto value) =>
        new(default, Optional<GenericResponseDto>.Some(value), default);

    private static EdgeApiGetCredentialsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetCredentialsResponse([NotNullWhen(true)] out CredentialsResponse? value) =>
        _credentialsResponseValue.TryGetValue(out value);

    public bool TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value) =>
        _genericResponseDtoValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CredentialsResponse, TResult> onCredentialsResponse,
        Func<GenericResponseDto, TResult> onGenericResponseDto,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCredentialsResponse(out var credentialsResponseValue) => onCredentialsResponse(
                credentialsResponseValue),
            _ when TryGetGenericResponseDto(out var genericResponseDtoValue) => onGenericResponseDto(
                genericResponseDtoValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(EdgeApiGetCredentialsError)} holds no value.")
        };

    public void Match(Action<CredentialsResponse> onCredentialsResponse,
        Action<GenericResponseDto> onGenericResponseDto,
        Action<RawError> otherwise)
    {
        if (TryGetCredentialsResponse(out var credentialsResponseValue)) onCredentialsResponse(
            credentialsResponseValue);
        else if (TryGetGenericResponseDto(out var genericResponseDtoValue)) onGenericResponseDto(
            genericResponseDtoValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(EdgeApiGetCredentialsError)} holds no value.");
    }

    private static Task<EdgeApiGetCredentialsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 403 or 429 or 500 => response.Json<GenericResponseDto>().As(AsGenericResponseDto),
            404 => response.Json<CredentialsResponse>().As(AsCredentialsResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<EdgeApiGetCredentialsError> Response { get; } = new(Create);
}
