using System.Net.Http;

namespace Kubernetes.Core.Request;

internal interface IRequest
{
    HttpContent Get();

    bool CanRetry { get; }
}