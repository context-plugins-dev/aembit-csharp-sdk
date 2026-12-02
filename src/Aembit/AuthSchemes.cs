using Aembit.Core;
using Aembit.Core.Authentication;
using Aembit.Core.Authentication.Bearer;

namespace Aembit;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }
    public IAuthScheme EdgeApiAuth { get; }

    public AuthSchemes(AembitClientOptions options)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("AEMBIT_BEARER_AUTH"));
        EdgeApiAuth =
            BearerAuthScheme.Create(
                "EdgeApiAuth",
                options.EdgeApiAuthProvider,
                options.EdgeApiAuth ?? EnvironmentVariables.Get("AEMBIT_EDGE_API_AUTH"));
    }
}
