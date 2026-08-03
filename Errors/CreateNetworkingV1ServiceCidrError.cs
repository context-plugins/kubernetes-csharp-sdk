using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateNetworkingV1ServiceCidrError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateNetworkingV1ServiceCidrError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateNetworkingV1ServiceCidrError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateNetworkingV1ServiceCidrError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateNetworkingV1ServiceCidrError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateNetworkingV1ServiceCidrErrorResponse : IErrorResponse<CreateNetworkingV1ServiceCidrError>
{
    public static CreateNetworkingV1ServiceCidrErrorResponse Instance { get; } = new();

    private CreateNetworkingV1ServiceCidrErrorResponse()
    {
    }

    public Task<CreateNetworkingV1ServiceCidrError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateNetworkingV1ServiceCidrError.Create(response, ct);
}
