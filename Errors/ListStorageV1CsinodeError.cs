using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListStorageV1CsinodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListStorageV1CsinodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListStorageV1CsinodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListStorageV1CsinodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListStorageV1CsinodeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListStorageV1CsinodeErrorResponse : IErrorResponse<ListStorageV1CsinodeError>
{
    public static ListStorageV1CsinodeErrorResponse Instance { get; } = new();

    private ListStorageV1CsinodeErrorResponse()
    {
    }

    public Task<ListStorageV1CsinodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListStorageV1CsinodeError.Create(response, ct);
}
