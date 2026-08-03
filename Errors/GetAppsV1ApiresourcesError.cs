using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetAppsV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetAppsV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetAppsV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetAppsV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetAppsV1ApiresourcesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetAppsV1ApiresourcesErrorResponse : IErrorResponse<GetAppsV1ApiresourcesError>
{
    public static GetAppsV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetAppsV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetAppsV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetAppsV1ApiresourcesError.Create(response, ct);
}
