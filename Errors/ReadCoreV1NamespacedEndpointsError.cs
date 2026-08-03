using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespacedEndpointsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespacedEndpointsError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespacedEndpointsError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespacedEndpointsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespacedEndpointsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespacedEndpointsErrorResponse : IErrorResponse<ReadCoreV1NamespacedEndpointsError>
{
    public static ReadCoreV1NamespacedEndpointsErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespacedEndpointsErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespacedEndpointsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1NamespacedEndpointsError.Create(response, ct);
}
