using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadResourceV1Alpha3ResourcePoolStatusRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadResourceV1Alpha3ResourcePoolStatusRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadResourceV1Alpha3ResourcePoolStatusRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadResourceV1Alpha3ResourcePoolStatusRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadResourceV1Alpha3ResourcePoolStatusRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadResourceV1Alpha3ResourcePoolStatusRequestErrorResponse : IErrorResponse<ReadResourceV1Alpha3ResourcePoolStatusRequestError>
{
    public static ReadResourceV1Alpha3ResourcePoolStatusRequestErrorResponse Instance { get; } = new();

    private ReadResourceV1Alpha3ResourcePoolStatusRequestErrorResponse()
    {
    }

    public Task<ReadResourceV1Alpha3ResourcePoolStatusRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadResourceV1Alpha3ResourcePoolStatusRequestError.Create(response, ct);
}
