using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1CollectionNamespacedEndpointsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1CollectionNamespacedEndpointsError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1CollectionNamespacedEndpointsError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1CollectionNamespacedEndpointsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1CollectionNamespacedEndpointsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1CollectionNamespacedEndpointsErrorResponse : IErrorResponse<DeleteCoreV1CollectionNamespacedEndpointsError>
{
    public static DeleteCoreV1CollectionNamespacedEndpointsErrorResponse Instance { get; } = new();

    private DeleteCoreV1CollectionNamespacedEndpointsErrorResponse()
    {
    }

    public Task<DeleteCoreV1CollectionNamespacedEndpointsError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteCoreV1CollectionNamespacedEndpointsError.Create(response, ct);
}
