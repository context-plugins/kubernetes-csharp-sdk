using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetSchedulingV1Alpha3ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetSchedulingV1Alpha3ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetSchedulingV1Alpha3ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetSchedulingV1Alpha3ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetSchedulingV1Alpha3ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetSchedulingV1Alpha3ApiresourcesErrorResponse : IErrorResponse<GetSchedulingV1Alpha3ApiresourcesError>
{
    public static GetSchedulingV1Alpha3ApiresourcesErrorResponse Instance { get; } = new();

    private GetSchedulingV1Alpha3ApiresourcesErrorResponse()
    {
    }

    public Task<GetSchedulingV1Alpha3ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetSchedulingV1Alpha3ApiresourcesError.Create(response, ct);
}
