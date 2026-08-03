using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1Beta2DeviceClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1Beta2DeviceClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1Beta2DeviceClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1Beta2DeviceClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1Beta2DeviceClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1Beta2DeviceClassErrorResponse : IErrorResponse<DeleteResourceV1Beta2DeviceClassError>
{
    public static DeleteResourceV1Beta2DeviceClassErrorResponse Instance { get; } = new();

    private DeleteResourceV1Beta2DeviceClassErrorResponse()
    {
    }

    public Task<DeleteResourceV1Beta2DeviceClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteResourceV1Beta2DeviceClassError.Create(response, ct);
}
