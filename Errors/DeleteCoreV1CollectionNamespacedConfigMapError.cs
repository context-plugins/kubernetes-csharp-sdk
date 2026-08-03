using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1CollectionNamespacedConfigMapError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1CollectionNamespacedConfigMapError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1CollectionNamespacedConfigMapError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1CollectionNamespacedConfigMapError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1CollectionNamespacedConfigMapError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1CollectionNamespacedConfigMapErrorResponse : IErrorResponse<DeleteCoreV1CollectionNamespacedConfigMapError>
{
    public static DeleteCoreV1CollectionNamespacedConfigMapErrorResponse Instance { get; } = new();

    private DeleteCoreV1CollectionNamespacedConfigMapErrorResponse()
    {
    }

    public Task<DeleteCoreV1CollectionNamespacedConfigMapError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteCoreV1CollectionNamespacedConfigMapError.Create(response, ct);
}
