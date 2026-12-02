using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Aembit.Core.ErrorResponse;
using Aembit.Core.Models;
using Aembit.Models;

namespace Aembit.Errors;

public sealed class EdgeApiAuthError : ApiError
{
    private readonly Optional<GenericResponseDto> _genericResponseDtoValue;

    private EdgeApiAuthError(Optional<GenericResponseDto> genericResponseDtoValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericResponseDtoValue = genericResponseDtoValue;
    }

    private static EdgeApiAuthError AsGenericResponseDto(GenericResponseDto value) =>
        new(Optional<GenericResponseDto>.Some(value), default);

    private static EdgeApiAuthError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value) =>
        _genericResponseDtoValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericResponseDto, TResult> onGenericResponseDto,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericResponseDto(out var genericResponseDtoValue) => onGenericResponseDto(
                genericResponseDtoValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(EdgeApiAuthError)} holds no value.")
        };

    public void Match(Action<GenericResponseDto> onGenericResponseDto, Action<RawError> otherwise)
    {
        if (TryGetGenericResponseDto(out var genericResponseDtoValue)) onGenericResponseDto(genericResponseDtoValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(EdgeApiAuthError)} holds no value.");
    }

    private static Task<EdgeApiAuthError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 429 or 500 => response.Json<GenericResponseDto>().As(AsGenericResponseDto),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<EdgeApiAuthError> Response { get; } = new(Create);
}
