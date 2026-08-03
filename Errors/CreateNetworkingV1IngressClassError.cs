using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateNetworkingV1IngressClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateNetworkingV1IngressClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateNetworkingV1IngressClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateNetworkingV1IngressClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateNetworkingV1IngressClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateNetworkingV1IngressClassErrorResponse : IErrorResponse<CreateNetworkingV1IngressClassError>
{
    public static CreateNetworkingV1IngressClassErrorResponse Instance { get; } = new();

    private CreateNetworkingV1IngressClassErrorResponse()
    {
    }

    public Task<CreateNetworkingV1IngressClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateNetworkingV1IngressClassError.Create(response, ct);
}
