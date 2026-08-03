using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListStorageV1CsidriverError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListStorageV1CsidriverError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListStorageV1CsidriverError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListStorageV1CsidriverError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListStorageV1CsidriverError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListStorageV1CsidriverErrorResponse : IErrorResponse<ListStorageV1CsidriverError>
{
    public static ListStorageV1CsidriverErrorResponse Instance { get; } = new();

    private ListStorageV1CsidriverErrorResponse()
    {
    }

    public Task<ListStorageV1CsidriverError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListStorageV1CsidriverError.Create(response, ct);
}
