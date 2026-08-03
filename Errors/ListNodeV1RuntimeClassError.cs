using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListNodeV1RuntimeClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListNodeV1RuntimeClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListNodeV1RuntimeClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListNodeV1RuntimeClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListNodeV1RuntimeClassError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListNodeV1RuntimeClassErrorResponse : IErrorResponse<ListNodeV1RuntimeClassError>
{
    public static ListNodeV1RuntimeClassErrorResponse Instance { get; } = new();

    private ListNodeV1RuntimeClassErrorResponse()
    {
    }

    public Task<ListNodeV1RuntimeClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListNodeV1RuntimeClassError.Create(response, ct);
}
