using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Aembit.Core.ErrorResponse;
using Aembit.Core.Models;

namespace Aembit.Errors;

public sealed class GetClientIdentifiersError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetClientIdentifiersError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetClientIdentifiersError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetClientIdentifiersError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetClientIdentifiersError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetClientIdentifiersError)} holds no value.");
    }

    private static Task<GetClientIdentifiersError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetClientIdentifiersError> Response { get; } = new(Create);
}
