using Kubernetes.Core.Authentication;
using Kubernetes.Core.Authentication.ApiKey;

namespace Kubernetes;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerToken { get; }

    public AuthSchemes(KubernetesClientOptions options)
    {
        BearerToken = ApiKeyHeaderScheme.Create("authorization", options.BearerToken);
    }
}
