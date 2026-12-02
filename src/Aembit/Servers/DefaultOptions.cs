using Aembit.Core.Models;

namespace Aembit.Servers;

public class DefaultOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [TemplateParam.ForServer("tenant", Production.Tenant)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://{tenant}.aembit.io";
        public string Tenant { get; set; } = "tenant";
    }
}
