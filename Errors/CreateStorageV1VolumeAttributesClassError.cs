using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateStorageV1VolumeAttributesClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateStorageV1VolumeAttributesClassError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateStorageV1VolumeAttributesClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateStorageV1VolumeAttributesClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateStorageV1VolumeAttributesClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateStorageV1VolumeAttributesClassErrorResponse : IErrorResponse<CreateStorageV1VolumeAttributesClassError>
{
    public static CreateStorageV1VolumeAttributesClassErrorResponse Instance { get; } = new();

    private CreateStorageV1VolumeAttributesClassErrorResponse()
    {
    }

    public Task<CreateStorageV1VolumeAttributesClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateStorageV1VolumeAttributesClassError.Create(response, ct);
}
