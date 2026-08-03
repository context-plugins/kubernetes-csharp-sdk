using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1PodTemplateListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1PodTemplateListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1PodTemplateListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1PodTemplateListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1PodTemplateListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1PodTemplateListForAllNamespacesErrorResponse : IErrorResponse<WatchCoreV1PodTemplateListForAllNamespacesError>
{
    public static WatchCoreV1PodTemplateListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoreV1PodTemplateListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoreV1PodTemplateListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoreV1PodTemplateListForAllNamespacesError.Create(response, ct);
}
