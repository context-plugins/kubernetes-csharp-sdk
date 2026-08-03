using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchResourceV1ResourceSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchResourceV1ResourceSliceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchResourceV1ResourceSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchResourceV1ResourceSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchResourceV1ResourceSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchResourceV1ResourceSliceErrorResponse : IErrorResponse<PatchResourceV1ResourceSliceError>
{
    public static PatchResourceV1ResourceSliceErrorResponse Instance { get; } = new();

    private PatchResourceV1ResourceSliceErrorResponse()
    {
    }

    public Task<PatchResourceV1ResourceSliceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchResourceV1ResourceSliceError.Create(response, ct);
}
