using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NodeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NodeErrorResponse : IErrorResponse<PatchCoreV1NodeError>
{
    public static PatchCoreV1NodeErrorResponse Instance { get; } = new();

    private PatchCoreV1NodeErrorResponse()
    {
    }

    public Task<PatchCoreV1NodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1NodeError.Create(response, ct);
}
