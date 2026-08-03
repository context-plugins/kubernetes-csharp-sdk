using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetBatchApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetBatchApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetBatchApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetBatchApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetBatchApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetBatchApigroupErrorResponse : IErrorResponse<GetBatchApigroupError>
{
    public static GetBatchApigroupErrorResponse Instance { get; } = new();

    private GetBatchApigroupErrorResponse()
    {
    }

    public Task<GetBatchApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetBatchApigroupError.Create(response, ct);
}
