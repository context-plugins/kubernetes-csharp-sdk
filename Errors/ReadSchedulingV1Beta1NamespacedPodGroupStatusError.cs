using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadSchedulingV1Beta1NamespacedPodGroupStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadSchedulingV1Beta1NamespacedPodGroupStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadSchedulingV1Beta1NamespacedPodGroupStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadSchedulingV1Beta1NamespacedPodGroupStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadSchedulingV1Beta1NamespacedPodGroupStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadSchedulingV1Beta1NamespacedPodGroupStatusErrorResponse : IErrorResponse<ReadSchedulingV1Beta1NamespacedPodGroupStatusError>
{
    public static ReadSchedulingV1Beta1NamespacedPodGroupStatusErrorResponse Instance { get; } = new();

    private ReadSchedulingV1Beta1NamespacedPodGroupStatusErrorResponse()
    {
    }

    public Task<ReadSchedulingV1Beta1NamespacedPodGroupStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadSchedulingV1Beta1NamespacedPodGroupStatusError.Create(response, ct);
}
