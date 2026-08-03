using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceStorageV1CsidriverError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceStorageV1CsidriverError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceStorageV1CsidriverError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceStorageV1CsidriverError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceStorageV1CsidriverError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceStorageV1CsidriverErrorResponse : IErrorResponse<ReplaceStorageV1CsidriverError>
{
    public static ReplaceStorageV1CsidriverErrorResponse Instance { get; } = new();

    private ReplaceStorageV1CsidriverErrorResponse()
    {
    }

    public Task<ReplaceStorageV1CsidriverError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceStorageV1CsidriverError.Create(response, ct);
}
