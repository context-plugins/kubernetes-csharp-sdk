using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1NamespacedServiceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1NamespacedServiceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1NamespacedServiceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1NamespacedServiceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1NamespacedServiceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1NamespacedServiceErrorResponse : IErrorResponse<DeleteCoreV1NamespacedServiceError>
{
    public static DeleteCoreV1NamespacedServiceErrorResponse Instance { get; } = new();

    private DeleteCoreV1NamespacedServiceErrorResponse()
    {
    }

    public Task<DeleteCoreV1NamespacedServiceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteCoreV1NamespacedServiceError.Create(response, ct);
}
