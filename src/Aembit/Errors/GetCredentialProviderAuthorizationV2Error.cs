using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Aembit.Core.ErrorResponse;
using Aembit.Core.Models;
using Aembit.Models;

namespace Aembit.Errors;

public sealed class GetCredentialProviderAuthorizationV2Error : ApiError
{
    private readonly Optional<GenericResponseDto> _genericResponseDtoValue;

    private readonly Optional<RawError> _noContentValue;

    private GetCredentialProviderAuthorizationV2Error(Optional<GenericResponseDto> genericResponseDtoValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericResponseDtoValue = genericResponseDtoValue;
        _noContentValue = noContentValue;
    }

    private static GetCredentialProviderAuthorizationV2Error AsGenericResponseDto(GenericResponseDto value) =>
        new(Optional<GenericResponseDto>.Some(value), default, default);

    private static GetCredentialProviderAuthorizationV2Error AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static GetCredentialProviderAuthorizationV2Error AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value) =>
        _genericResponseDtoValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericResponseDto, TResult> onGenericResponseDto,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericResponseDto(out var genericResponseDtoValue) => onGenericResponseDto(
                genericResponseDtoValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetCredentialProviderAuthorizationV2Error)} holds no value.")
        };

    public void Match(Action<GenericResponseDto> onGenericResponseDto,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetGenericResponseDto(out var genericResponseDtoValue)) onGenericResponseDto(genericResponseDtoValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GetCredentialProviderAuthorizationV2Error)} holds no value.");
    }

    private static Task<GetCredentialProviderAuthorizationV2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 => response.RawBody().As(AsNoContent),
            500 => response.Json<GenericResponseDto>().As(AsGenericResponseDto),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCredentialProviderAuthorizationV2Error> Response { get; } = new(Create);
}
