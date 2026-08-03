using Kubernetes.Core.Configuration;
using Kubernetes.Servers;

namespace Kubernetes;

public class KubernetesClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public ServerOptions Server { get; set; } = new();
    /// <summary>
    /// Bearer Token authentication
    /// </summary>
    public string? BearerToken { get; set; }
}
