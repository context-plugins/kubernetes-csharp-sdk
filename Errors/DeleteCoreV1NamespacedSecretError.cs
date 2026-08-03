using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1NamespacedSecretError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1NamespacedSecretError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1NamespacedSecretError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1NamespacedSecretError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1NamespacedSecretError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1NamespacedSecretErrorResponse : IErrorResponse<DeleteCoreV1NamespacedSecretError>
{
    public static DeleteCoreV1NamespacedSecretErrorResponse Instance { get; } = new();

    private DeleteCoreV1NamespacedSecretErrorResponse()
    {
    }

    public Task<DeleteCoreV1NamespacedSecretError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteCoreV1NamespacedSecretError.Create(response, ct);
}
