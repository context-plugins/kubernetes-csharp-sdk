using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1Beta1CollectionDeviceClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1Beta1CollectionDeviceClassError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1Beta1CollectionDeviceClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1Beta1CollectionDeviceClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1Beta1CollectionDeviceClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1Beta1CollectionDeviceClassErrorResponse : IErrorResponse<DeleteResourceV1Beta1CollectionDeviceClassError>
{
    public static DeleteResourceV1Beta1CollectionDeviceClassErrorResponse Instance { get; } = new();

    private DeleteResourceV1Beta1CollectionDeviceClassErrorResponse()
    {
    }

    public Task<DeleteResourceV1Beta1CollectionDeviceClassError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteResourceV1Beta1CollectionDeviceClassError.Create(response, ct);
}
