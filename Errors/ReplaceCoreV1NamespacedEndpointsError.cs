using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedEndpointsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedEndpointsError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedEndpointsError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedEndpointsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedEndpointsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedEndpointsErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedEndpointsError>
{
    public static ReplaceCoreV1NamespacedEndpointsErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedEndpointsErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedEndpointsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1NamespacedEndpointsError.Create(response, ct);
}
