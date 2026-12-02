using System.Net.Http;
using Aembit.Api;
using Aembit.Core;
using Aembit.Core.Configuration;
using Aembit.Core.Logging;
using Aembit.Core.Models;

namespace Aembit;

public sealed class AembitClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AembitClient(HttpClient httpClient, AembitClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AembitClient/v1 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "v1"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AEMBIT_LOG"),
            "AembitClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                httpStatusPolicy,
                headersFactory,
                resiliencePipelineFactory,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AccessAuthorizationEvent AccessAuthorizationEvent =>
        field ??= new AccessAuthorizationEvent(_rawClient, _server);

    public AccessConditionApi AccessConditionApi => field ??= new AccessConditionApi(_rawClient, _server);

    public AccessConditionV2 AccessConditionV2 => field ??= new AccessConditionV2(_rawClient, _server);

    public AccessPolicyDeprecated AccessPolicyDeprecated => field ??= new AccessPolicyDeprecated(_rawClient, _server);

    public AccessPolicyV2 AccessPolicyV2 => field ??= new AccessPolicyV2(_rawClient, _server);

    public AgentController AgentController => field ??= new AgentController(_rawClient, _server);

    public AuditLog AuditLog => field ??= new AuditLog(_rawClient, _server);

    public Auth Auth => field ??= new Auth(_rawClient, _server);

    public ClientWorkload ClientWorkload => field ??= new ClientWorkload(_rawClient, _server);

    public Compliance Compliance => field ??= new Compliance(_rawClient, _server);

    public ContentSecurityApi ContentSecurityApi => field ??= new ContentSecurityApi(_rawClient, _server);

    public CredentialProviderDeprecated CredentialProviderDeprecated =>
        field ??= new CredentialProviderDeprecated(_rawClient, _server);

    public CredentialProviderIntegration CredentialProviderIntegration =>
        field ??= new CredentialProviderIntegration(_rawClient, _server);

    public CredentialProviderV2 CredentialProviderV2 => field ??= new CredentialProviderV2(_rawClient, _server);

    public Credentials Credentials => field ??= new Credentials(_rawClient, _server, _auth);

    public DiscoveryIntegration DiscoveryIntegration => field ??= new DiscoveryIntegration(_rawClient, _server);

    public DiscoveryServerWorkloadDraft DiscoveryServerWorkloadDraft =>
        field ??= new DiscoveryServerWorkloadDraft(_rawClient, _server);

    public Health Health => field ??= new Health(_rawClient, _server);

    public IntegrationApi IntegrationApi => field ??= new IntegrationApi(_rawClient, _server);

    public IntegrationV2 IntegrationV2 => field ??= new IntegrationV2(_rawClient, _server);

    public LogStreamApi LogStreamApi => field ??= new LogStreamApi(_rawClient, _server);

    public MfaSignOnPolicy MfaSignOnPolicy => field ??= new MfaSignOnPolicy(_rawClient, _server);

    public Policy Policy => field ??= new Policy(_rawClient, _server);

    public ResourceSet ResourceSet => field ??= new ResourceSet(_rawClient, _server);

    public Role Role => field ??= new Role(_rawClient, _server);

    public Routing Routing => field ??= new Routing(_rawClient, _server);

    public SsoIdentityProvider SsoIdentityProvider => field ??= new SsoIdentityProvider(_rawClient, _server);

    public SsoSignOnPolicy SsoSignOnPolicy => field ??= new SsoSignOnPolicy(_rawClient, _server);

    public ServerWorkload ServerWorkload => field ??= new ServerWorkload(_rawClient, _server);

    public SignOnPolicy SignOnPolicy => field ??= new SignOnPolicy(_rawClient, _server);

    public StandaloneCertificateAuthority StandaloneCertificateAuthority =>
        field ??= new StandaloneCertificateAuthority(_rawClient, _server);

    public StandaloneTlsDecrypt StandaloneTlsDecrypt => field ??= new StandaloneTlsDecrypt(_rawClient, _server);

    public TlsDecrypt TlsDecrypt => field ??= new TlsDecrypt(_rawClient, _server);

    public TrustProvider TrustProvider => field ??= new TrustProvider(_rawClient, _server);

    public TrustProviderSecret TrustProviderSecret => field ??= new TrustProviderSecret(_rawClient, _server);

    public User User => field ??= new User(_rawClient, _server);

    public WorkloadEvent WorkloadEvent => field ??= new WorkloadEvent(_rawClient, _server);
}
