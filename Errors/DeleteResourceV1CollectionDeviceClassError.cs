using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1CollectionDeviceClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1CollectionDeviceClassError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1CollectionDeviceClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1CollectionDeviceClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1CollectionDeviceClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1CollectionDeviceClassErrorResponse : IErrorResponse<DeleteResourceV1CollectionDeviceClassError>
{
    public static DeleteResourceV1CollectionDeviceClassErrorResponse Instance { get; } = new();

    private DeleteResourceV1CollectionDeviceClassErrorResponse()
    {
    }

    public Task<DeleteResourceV1CollectionDeviceClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteResourceV1CollectionDeviceClassError.Create(response, ct);
}
