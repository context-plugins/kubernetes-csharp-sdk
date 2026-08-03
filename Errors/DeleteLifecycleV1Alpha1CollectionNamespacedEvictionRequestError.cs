using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteLifecycleV1Alpha1CollectionNamespacedEvictionRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteLifecycleV1Alpha1CollectionNamespacedEvictionRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteLifecycleV1Alpha1CollectionNamespacedEvictionRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteLifecycleV1Alpha1CollectionNamespacedEvictionRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteLifecycleV1Alpha1CollectionNamespacedEvictionRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteLifecycleV1Alpha1CollectionNamespacedEvictionRequestErrorResponse : IErrorResponse<DeleteLifecycleV1Alpha1CollectionNamespacedEvictionRequestError>
{
    public static DeleteLifecycleV1Alpha1CollectionNamespacedEvictionRequestErrorResponse Instance { get; } = new();

    private DeleteLifecycleV1Alpha1CollectionNamespacedEvictionRequestErrorResponse()
    {
    }

    public Task<DeleteLifecycleV1Alpha1CollectionNamespacedEvictionRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteLifecycleV1Alpha1CollectionNamespacedEvictionRequestError.Create(response, ct);
}
