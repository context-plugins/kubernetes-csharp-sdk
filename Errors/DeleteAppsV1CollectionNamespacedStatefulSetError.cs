using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAppsV1CollectionNamespacedStatefulSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAppsV1CollectionNamespacedStatefulSetError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAppsV1CollectionNamespacedStatefulSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAppsV1CollectionNamespacedStatefulSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAppsV1CollectionNamespacedStatefulSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAppsV1CollectionNamespacedStatefulSetErrorResponse : IErrorResponse<DeleteAppsV1CollectionNamespacedStatefulSetError>
{
    public static DeleteAppsV1CollectionNamespacedStatefulSetErrorResponse Instance { get; } = new();

    private DeleteAppsV1CollectionNamespacedStatefulSetErrorResponse()
    {
    }

    public Task<DeleteAppsV1CollectionNamespacedStatefulSetError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteAppsV1CollectionNamespacedStatefulSetError.Create(response, ct);
}
