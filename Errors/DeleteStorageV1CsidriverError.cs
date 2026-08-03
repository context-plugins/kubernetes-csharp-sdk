using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStorageV1CsidriverError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStorageV1CsidriverError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStorageV1CsidriverError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStorageV1CsidriverError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStorageV1CsidriverError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStorageV1CsidriverErrorResponse : IErrorResponse<DeleteStorageV1CsidriverError>
{
    public static DeleteStorageV1CsidriverErrorResponse Instance { get; } = new();

    private DeleteStorageV1CsidriverErrorResponse()
    {
    }

    public Task<DeleteStorageV1CsidriverError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteStorageV1CsidriverError.Create(response, ct);
}
