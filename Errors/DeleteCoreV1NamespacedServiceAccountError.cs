using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1NamespacedServiceAccountError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1NamespacedServiceAccountError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1NamespacedServiceAccountError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1NamespacedServiceAccountError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1NamespacedServiceAccountError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1NamespacedServiceAccountErrorResponse : IErrorResponse<DeleteCoreV1NamespacedServiceAccountError>
{
    public static DeleteCoreV1NamespacedServiceAccountErrorResponse Instance { get; } = new();

    private DeleteCoreV1NamespacedServiceAccountErrorResponse()
    {
    }

    public Task<DeleteCoreV1NamespacedServiceAccountError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteCoreV1NamespacedServiceAccountError.Create(response, ct);
}
