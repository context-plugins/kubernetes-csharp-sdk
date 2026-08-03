using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedEventError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedEventError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedEventError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedEventErrorResponse : IErrorResponse<PatchCoreV1NamespacedEventError>
{
    public static PatchCoreV1NamespacedEventErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedEventErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1NamespacedEventError.Create(response, ct);
}
