using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadResourceV1ResourceSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadResourceV1ResourceSliceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadResourceV1ResourceSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadResourceV1ResourceSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadResourceV1ResourceSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadResourceV1ResourceSliceErrorResponse : IErrorResponse<ReadResourceV1ResourceSliceError>
{
    public static ReadResourceV1ResourceSliceErrorResponse Instance { get; } = new();

    private ReadResourceV1ResourceSliceErrorResponse()
    {
    }

    public Task<ReadResourceV1ResourceSliceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadResourceV1ResourceSliceError.Create(response, ct);
}
