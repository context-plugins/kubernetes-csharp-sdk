using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadStorageV1CsidriverError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadStorageV1CsidriverError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadStorageV1CsidriverError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadStorageV1CsidriverError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadStorageV1CsidriverError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadStorageV1CsidriverErrorResponse : IErrorResponse<ReadStorageV1CsidriverError>
{
    public static ReadStorageV1CsidriverErrorResponse Instance { get; } = new();

    private ReadStorageV1CsidriverErrorResponse()
    {
    }

    public Task<ReadStorageV1CsidriverError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadStorageV1CsidriverError.Create(response, ct);
}
