using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusErrorResponse : IErrorResponse<ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusError>
{
    public static ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusErrorResponse Instance { get; } = new();

    private ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusErrorResponse()
    {
    }

    public Task<ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceResourceV1Alpha3ResourcePoolStatusRequestStatusError.Create(response, ct);
}
