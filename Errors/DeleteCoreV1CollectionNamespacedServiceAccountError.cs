using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1CollectionNamespacedServiceAccountError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1CollectionNamespacedServiceAccountError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1CollectionNamespacedServiceAccountError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1CollectionNamespacedServiceAccountError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1CollectionNamespacedServiceAccountError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1CollectionNamespacedServiceAccountErrorResponse : IErrorResponse<DeleteCoreV1CollectionNamespacedServiceAccountError>
{
    public static DeleteCoreV1CollectionNamespacedServiceAccountErrorResponse Instance { get; } = new();

    private DeleteCoreV1CollectionNamespacedServiceAccountErrorResponse()
    {
    }

    public Task<DeleteCoreV1CollectionNamespacedServiceAccountError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteCoreV1CollectionNamespacedServiceAccountError.Create(response, ct);
}
