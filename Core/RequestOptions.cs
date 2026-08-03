using Microsoft.Extensions.Logging;

namespace Kubernetes.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }
}
