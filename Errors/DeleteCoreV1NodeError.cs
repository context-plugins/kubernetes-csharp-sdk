using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1NodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1NodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1NodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1NodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1NodeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1NodeErrorResponse : IErrorResponse<DeleteCoreV1NodeError>
{
    public static DeleteCoreV1NodeErrorResponse Instance { get; } = new();

    private DeleteCoreV1NodeErrorResponse()
    {
    }

    public Task<DeleteCoreV1NodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteCoreV1NodeError.Create(response, ct);
}
