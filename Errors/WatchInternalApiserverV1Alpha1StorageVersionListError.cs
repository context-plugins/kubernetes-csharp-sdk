using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchInternalApiserverV1Alpha1StorageVersionListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchInternalApiserverV1Alpha1StorageVersionListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchInternalApiserverV1Alpha1StorageVersionListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchInternalApiserverV1Alpha1StorageVersionListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchInternalApiserverV1Alpha1StorageVersionListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchInternalApiserverV1Alpha1StorageVersionListErrorResponse : IErrorResponse<WatchInternalApiserverV1Alpha1StorageVersionListError>
{
    public static WatchInternalApiserverV1Alpha1StorageVersionListErrorResponse Instance { get; } = new();

    private WatchInternalApiserverV1Alpha1StorageVersionListErrorResponse()
    {
    }

    public Task<WatchInternalApiserverV1Alpha1StorageVersionListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchInternalApiserverV1Alpha1StorageVersionListError.Create(response, ct);
}
