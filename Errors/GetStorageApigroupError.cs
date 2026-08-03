using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetStorageApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetStorageApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetStorageApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetStorageApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetStorageApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetStorageApigroupErrorResponse : IErrorResponse<GetStorageApigroupError>
{
    public static GetStorageApigroupErrorResponse Instance { get; } = new();

    private GetStorageApigroupErrorResponse()
    {
    }

    public Task<GetStorageApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetStorageApigroupError.Create(response, ct);
}
