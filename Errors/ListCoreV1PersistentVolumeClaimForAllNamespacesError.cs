using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1PersistentVolumeClaimForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1PersistentVolumeClaimForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1PersistentVolumeClaimForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1PersistentVolumeClaimForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1PersistentVolumeClaimForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1PersistentVolumeClaimForAllNamespacesErrorResponse : IErrorResponse<ListCoreV1PersistentVolumeClaimForAllNamespacesError>
{
    public static ListCoreV1PersistentVolumeClaimForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCoreV1PersistentVolumeClaimForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCoreV1PersistentVolumeClaimForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListCoreV1PersistentVolumeClaimForAllNamespacesError.Create(response, ct);
}
