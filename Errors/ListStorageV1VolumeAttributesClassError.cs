using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListStorageV1VolumeAttributesClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListStorageV1VolumeAttributesClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListStorageV1VolumeAttributesClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListStorageV1VolumeAttributesClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListStorageV1VolumeAttributesClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListStorageV1VolumeAttributesClassErrorResponse : IErrorResponse<ListStorageV1VolumeAttributesClassError>
{
    public static ListStorageV1VolumeAttributesClassErrorResponse Instance { get; } = new();

    private ListStorageV1VolumeAttributesClassErrorResponse()
    {
    }

    public Task<ListStorageV1VolumeAttributesClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListStorageV1VolumeAttributesClassError.Create(response, ct);
}
