using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1CollectionNamespacedServiceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1CollectionNamespacedServiceError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1CollectionNamespacedServiceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1CollectionNamespacedServiceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1CollectionNamespacedServiceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1CollectionNamespacedServiceErrorResponse : IErrorResponse<DeleteCoreV1CollectionNamespacedServiceError>
{
    public static DeleteCoreV1CollectionNamespacedServiceErrorResponse Instance { get; } = new();

    private DeleteCoreV1CollectionNamespacedServiceErrorResponse()
    {
    }

    public Task<DeleteCoreV1CollectionNamespacedServiceError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteCoreV1CollectionNamespacedServiceError.Create(response, ct);
}
