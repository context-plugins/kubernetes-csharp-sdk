using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListSchedulingV1Alpha3CompositePodGroupForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListSchedulingV1Alpha3CompositePodGroupForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListSchedulingV1Alpha3CompositePodGroupForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListSchedulingV1Alpha3CompositePodGroupForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListSchedulingV1Alpha3CompositePodGroupForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListSchedulingV1Alpha3CompositePodGroupForAllNamespacesErrorResponse : IErrorResponse<ListSchedulingV1Alpha3CompositePodGroupForAllNamespacesError>
{
    public static ListSchedulingV1Alpha3CompositePodGroupForAllNamespacesErrorResponse Instance { get; } = new();

    private ListSchedulingV1Alpha3CompositePodGroupForAllNamespacesErrorResponse()
    {
    }

    public Task<ListSchedulingV1Alpha3CompositePodGroupForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ListSchedulingV1Alpha3CompositePodGroupForAllNamespacesError.Create(response, ct);
}
