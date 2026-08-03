using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetStorageV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetStorageV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetStorageV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetStorageV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetStorageV1ApiresourcesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetStorageV1ApiresourcesErrorResponse : IErrorResponse<GetStorageV1ApiresourcesError>
{
    public static GetStorageV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetStorageV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetStorageV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetStorageV1ApiresourcesError.Create(response, ct);
}
