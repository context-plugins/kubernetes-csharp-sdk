using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListSchedulingV1Alpha3PodGroupForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListSchedulingV1Alpha3PodGroupForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListSchedulingV1Alpha3PodGroupForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListSchedulingV1Alpha3PodGroupForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListSchedulingV1Alpha3PodGroupForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListSchedulingV1Alpha3PodGroupForAllNamespacesErrorResponse : IErrorResponse<ListSchedulingV1Alpha3PodGroupForAllNamespacesError>
{
    public static ListSchedulingV1Alpha3PodGroupForAllNamespacesErrorResponse Instance { get; } = new();

    private ListSchedulingV1Alpha3PodGroupForAllNamespacesErrorResponse()
    {
    }

    public Task<ListSchedulingV1Alpha3PodGroupForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListSchedulingV1Alpha3PodGroupForAllNamespacesError.Create(response, ct);
}
