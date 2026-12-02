using System;
using System.Collections.Generic;
using Aembit.Core.Authentication;
using Aembit.Core.Configuration;
using Aembit.Core.Hooks;
using Aembit.Servers;

namespace Aembit;

public class AembitClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to null to wait indefinitely.
    /// </summary>
    public TimeSpan? StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// Authorization header using the Bearer scheme.
    /// </summary>
    public string? BearerAuth { get; set; }
    public CredentialProvider<string>? BearerAuthProvider { get; set; }
    /// <summary>
    /// Use Aembit Edge API access token obtained via the /edge/v1/auth endpoint
    /// </summary>
    public string? EdgeApiAuth { get; set; }
    public CredentialProvider<string>? EdgeApiAuthProvider { get; set; }
}
