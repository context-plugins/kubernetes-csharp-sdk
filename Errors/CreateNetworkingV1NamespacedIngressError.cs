using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateNetworkingV1NamespacedIngressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateNetworkingV1NamespacedIngressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateNetworkingV1NamespacedIngressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateNetworkingV1NamespacedIngressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateNetworkingV1NamespacedIngressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateNetworkingV1NamespacedIngressErrorResponse : IErrorResponse<CreateNetworkingV1NamespacedIngressError>
{
    public static CreateNetworkingV1NamespacedIngressErrorResponse Instance { get; } = new();

    private CreateNetworkingV1NamespacedIngressErrorResponse()
    {
    }

    public Task<CreateNetworkingV1NamespacedIngressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateNetworkingV1NamespacedIngressError.Create(response, ct);
}
