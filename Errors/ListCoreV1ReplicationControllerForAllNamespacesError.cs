using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1ReplicationControllerForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1ReplicationControllerForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1ReplicationControllerForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1ReplicationControllerForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1ReplicationControllerForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1ReplicationControllerForAllNamespacesErrorResponse : IErrorResponse<ListCoreV1ReplicationControllerForAllNamespacesError>
{
    public static ListCoreV1ReplicationControllerForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCoreV1ReplicationControllerForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCoreV1ReplicationControllerForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListCoreV1ReplicationControllerForAllNamespacesError.Create(response, ct);
}
