using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Aembit.Core.Hooks;
using Aembit.Core.Models;

namespace Aembit.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<HeaderParam>? Headers { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }
}
