using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedEndpointsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedEndpointsError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedEndpointsError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedEndpointsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedEndpointsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedEndpointsErrorResponse : IErrorResponse<PatchCoreV1NamespacedEndpointsError>
{
    public static PatchCoreV1NamespacedEndpointsErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedEndpointsErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedEndpointsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1NamespacedEndpointsError.Create(response, ct);
}
