using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1NamespaceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1NamespaceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1NamespaceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1NamespaceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1NamespaceError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1NamespaceErrorResponse : IErrorResponse<DeleteCoreV1NamespaceError>
{
    public static DeleteCoreV1NamespaceErrorResponse Instance { get; } = new();

    private DeleteCoreV1NamespaceErrorResponse()
    {
    }

    public Task<DeleteCoreV1NamespaceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteCoreV1NamespaceError.Create(response, ct);
}
