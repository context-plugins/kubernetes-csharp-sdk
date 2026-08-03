using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedPodError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedPodError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedPodError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedPodError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedPodError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedPodErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedPodError>
{
    public static ReplaceCoreV1NamespacedPodErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedPodErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedPodError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1NamespacedPodError.Create(response, ct);
}
