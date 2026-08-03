using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchStorageV1CsidriverError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchStorageV1CsidriverError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchStorageV1CsidriverError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchStorageV1CsidriverError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchStorageV1CsidriverError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchStorageV1CsidriverErrorResponse : IErrorResponse<PatchStorageV1CsidriverError>
{
    public static PatchStorageV1CsidriverErrorResponse Instance { get; } = new();

    private PatchStorageV1CsidriverErrorResponse()
    {
    }

    public Task<PatchStorageV1CsidriverError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchStorageV1CsidriverError.Create(response, ct);
}
