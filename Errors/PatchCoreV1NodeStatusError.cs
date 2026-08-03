using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NodeStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NodeStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NodeStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NodeStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NodeStatusError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NodeStatusErrorResponse : IErrorResponse<PatchCoreV1NodeStatusError>
{
    public static PatchCoreV1NodeStatusErrorResponse Instance { get; } = new();

    private PatchCoreV1NodeStatusErrorResponse()
    {
    }

    public Task<PatchCoreV1NodeStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1NodeStatusError.Create(response, ct);
}
